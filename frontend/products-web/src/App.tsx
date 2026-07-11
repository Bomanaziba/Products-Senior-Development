import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import {
  Activity,
  AlertTriangle,
  CheckCircle2,
  LoaderCircle,
  Package,
  Plus,
  RefreshCw,
  Search,
  Settings,
  ShieldCheck
} from "lucide-react";
import { createProduct, getHealth, listProducts, ProductsApiError } from "./api";
import type { ApiSettings, CreateProductPayload, HealthResponse, Product } from "./types";

const defaultSettings: ApiSettings = {
  baseUrl: import.meta.env.VITE_PRODUCTS_API_URL ?? "http://localhost:5080",
  apiKey: import.meta.env.VITE_PRODUCTS_API_KEY ?? "local-dev-api-key"
};

type ProductForm = {
  name: string;
  colour: string;
  price: string;
  description: string;
  sku: string;
};

const emptyForm: ProductForm = {
  name: "",
  colour: "",
  price: "",
  description: "",
  sku: ""
};

export function App() {
  const [settings, setSettings] = useState<ApiSettings>(() => readSettings());
  const [draftSettings, setDraftSettings] = useState<ApiSettings>(settings);
  const [products, setProducts] = useState<Product[]>([]);
  const [health, setHealth] = useState<HealthResponse | null>(null);
  const [colourFilter, setColourFilter] = useState("");
  const [form, setForm] = useState<ProductForm>(emptyForm);
  const [isLoadingProducts, setIsLoadingProducts] = useState(false);
  const [isCheckingHealth, setIsCheckingHealth] = useState(false);
  const [isCreating, setIsCreating] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const loadProducts = useCallback(async () => {
    setIsLoadingProducts(true);
    setError(null);

    try {
      setProducts(await listProducts(settings, colourFilter));
    } catch (requestError) {
      setProducts([]);
      setError(toMessage(requestError));
    } finally {
      setIsLoadingProducts(false);
    }
  }, [colourFilter, settings]);

  const checkHealth = useCallback(async () => {
    setIsCheckingHealth(true);

    try {
      setHealth(await getHealth(settings.baseUrl));
    } catch {
      setHealth(null);
    } finally {
      setIsCheckingHealth(false);
    }
  }, [settings.baseUrl]);

  useEffect(() => {
    void checkHealth();
    void loadProducts();
  }, [checkHealth, loadProducts]);

  const colours = useMemo(
    () => Array.from(new Set(products.map((product) => product.colour))).sort(),
    [products]
  );

  function applySettings(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const nextSettings = {
      baseUrl: draftSettings.baseUrl.trim(),
      apiKey: draftSettings.apiKey.trim()
    };

    localStorage.setItem("products-api-settings", JSON.stringify(nextSettings));
    setSettings(nextSettings);
    setNotice("API settings saved.");
  }

  async function submitProduct(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsCreating(true);
    setError(null);
    setNotice(null);

    const payload: CreateProductPayload = {
      name: form.name,
      colour: form.colour,
      price: Number(form.price),
      description: form.description.trim() || null,
      sku: form.sku.trim() || null
    };

    try {
      const created = await createProduct(settings, payload);
      setNotice(`${created.name} created.`);
      setForm(emptyForm);
      await loadProducts();
    } catch (requestError) {
      setError(toMessage(requestError));
    } finally {
      setIsCreating(false);
    }
  }

  return (
    <main className="app-shell">
      <header className="topbar">
        <div>
          <div className="eyebrow">
            <Package size={16} aria-hidden="true" />
            Products Service
          </div>
          <h1>Products</h1>
        </div>

        <div className={`health-pill ${health ? "ok" : "down"}`}>
          {isCheckingHealth ? (
            <LoaderCircle className="spin" size={16} aria-hidden="true" />
          ) : health ? (
            <CheckCircle2 size={16} aria-hidden="true" />
          ) : (
            <AlertTriangle size={16} aria-hidden="true" />
          )}
          <span>{health?.status ?? "Unavailable"}</span>
        </div>
      </header>

      <section className="layout-grid">
        <aside className="sidebar" aria-label="API configuration">
          <form className="panel" onSubmit={applySettings}>
            <div className="panel-heading">
              <Settings size={18} aria-hidden="true" />
              <h2>API</h2>
            </div>

            <label>
              Base URL
              <input
                value={draftSettings.baseUrl}
                onChange={(event) =>
                  setDraftSettings((current) => ({ ...current, baseUrl: event.target.value }))
                }
                spellCheck={false}
              />
            </label>

            <label>
              API Key
              <input
                value={draftSettings.apiKey}
                onChange={(event) =>
                  setDraftSettings((current) => ({ ...current, apiKey: event.target.value }))
                }
                spellCheck={false}
              />
            </label>

            <button type="submit" className="primary-action">
              <ShieldCheck size={16} aria-hidden="true" />
              Apply
            </button>
          </form>

          <form className="panel" onSubmit={submitProduct}>
            <div className="panel-heading">
              <Plus size={18} aria-hidden="true" />
              <h2>Create</h2>
            </div>

            <label>
              Name
              <input
                required
                minLength={2}
                maxLength={120}
                value={form.name}
                onChange={(event) => setForm((current) => ({ ...current, name: event.target.value }))}
              />
            </label>

            <label>
              Colour
              <input
                required
                minLength={2}
                maxLength={40}
                value={form.colour}
                onChange={(event) => setForm((current) => ({ ...current, colour: event.target.value }))}
              />
            </label>

            <label>
              Price
              <input
                required
                min="0.01"
                max="999999.99"
                step="0.01"
                type="number"
                value={form.price}
                onChange={(event) => setForm((current) => ({ ...current, price: event.target.value }))}
              />
            </label>

            <label>
              SKU
              <input
                maxLength={64}
                value={form.sku}
                onChange={(event) => setForm((current) => ({ ...current, sku: event.target.value }))}
              />
            </label>

            <label>
              Description
              <textarea
                maxLength={1000}
                rows={4}
                value={form.description}
                onChange={(event) =>
                  setForm((current) => ({ ...current, description: event.target.value }))
                }
              />
            </label>

            <button type="submit" className="primary-action" disabled={isCreating}>
              {isCreating ? (
                <LoaderCircle className="spin" size={16} aria-hidden="true" />
              ) : (
                <Plus size={16} aria-hidden="true" />
              )}
              Create Product
            </button>
          </form>
        </aside>

        <section className="content-area" aria-label="Products">
          <div className="toolbar">
            <label className="filter-field">
              <Search size={16} aria-hidden="true" />
              <input
                list="product-colours"
                placeholder="Filter by colour"
                value={colourFilter}
                onChange={(event) => setColourFilter(event.target.value)}
              />
              <datalist id="product-colours">
                {colours.map((colour) => (
                  <option key={colour} value={colour} />
                ))}
              </datalist>
            </label>

            <button type="button" className="secondary-action" onClick={() => void loadProducts()}>
              <RefreshCw size={16} aria-hidden="true" />
              Refresh
            </button>

            <button type="button" className="secondary-action" onClick={() => void checkHealth()}>
              <Activity size={16} aria-hidden="true" />
              Health
            </button>
          </div>

          {notice && <div className="notice success">{notice}</div>}
          {error && <div className="notice error">{error}</div>}

          <div className="table-shell">
            <table>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Colour</th>
                  <th>Price</th>
                  <th>SKU</th>
                  <th>Created</th>
                </tr>
              </thead>
              <tbody>
                {products.map((product) => (
                  <tr key={product.id}>
                    <td>
                      <strong>{product.name}</strong>
                      {product.description && <span>{product.description}</span>}
                    </td>
                    <td>
                      <span className="colour-chip">{product.colour}</span>
                    </td>
                    <td>{formatCurrency(product.price)}</td>
                    <td>{product.sku ?? "-"}</td>
                    <td>{formatDate(product.createdAt)}</td>
                  </tr>
                ))}
              </tbody>
            </table>

            {!isLoadingProducts && products.length === 0 && (
              <div className="empty-state">No products found.</div>
            )}

            {isLoadingProducts && (
              <div className="loading-state">
                <LoaderCircle className="spin" size={18} aria-hidden="true" />
                Loading products
              </div>
            )}
          </div>
        </section>
      </section>
    </main>
  );
}

function readSettings(): ApiSettings {
  const stored = localStorage.getItem("products-api-settings");

  if (!stored) {
    return defaultSettings;
  }

  try {
    return { ...defaultSettings, ...(JSON.parse(stored) as Partial<ApiSettings>) };
  } catch {
    return defaultSettings;
  }
}

function toMessage(error: unknown): string {
  if (error instanceof ProductsApiError) {
    return error.message;
  }

  if (error instanceof TypeError) {
    return "The API is not reachable.";
  }

  return "The request could not be completed.";
}

function formatCurrency(value: number): string {
  return new Intl.NumberFormat(undefined, {
    style: "currency",
    currency: "USD"
  }).format(value);
}

function formatDate(value: string): string {
  return new Intl.DateTimeFormat(undefined, {
    dateStyle: "medium",
    timeStyle: "short"
  }).format(new Date(value));
}
