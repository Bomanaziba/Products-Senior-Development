import type { ApiSettings, CreateProductPayload, HealthResponse, Product } from "./types";

type ProblemDetails = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

export class ProductsApiError extends Error {
  public readonly status: number;
  public readonly errors: Record<string, string[]>;

  public constructor(status: number, problem: ProblemDetails | null) {
    const validationErrors = problem?.errors ?? {};
    const firstValidationError = Object.values(validationErrors).flat()[0];
    super(problem?.detail ?? firstValidationError ?? problem?.title ?? `Request failed with status ${status}.`);
    this.name = "ProductsApiError";
    this.status = status;
    this.errors = validationErrors;
  }
}

export async function getHealth(baseUrl: string): Promise<HealthResponse> {
  return requestJson<HealthResponse>(`${cleanBaseUrl(baseUrl)}/health`);
}

export async function listProducts(settings: ApiSettings, colour: string): Promise<Product[]> {
  const baseUrl = cleanBaseUrl(settings.baseUrl);
  const path = colour.trim()
    ? `/api/products/colour/${encodeURIComponent(colour.trim())}`
    : "/api/products";

  return requestJson<Product[]>(`${baseUrl}${path}`, {
    headers: secureHeaders(settings.apiKey)
  });
}

export async function createProduct(
  settings: ApiSettings,
  payload: CreateProductPayload
): Promise<Product> {
  return requestJson<Product>(`${cleanBaseUrl(settings.baseUrl)}/api/products`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      ...secureHeaders(settings.apiKey)
    },
    body: JSON.stringify(payload)
  });
}

async function requestJson<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, init);

  if (!response.ok) {
    throw new ProductsApiError(response.status, await readProblemDetails(response));
  }

  return (await response.json()) as T;
}

async function readProblemDetails(response: Response): Promise<ProblemDetails | null> {
  const contentType = response.headers.get("content-type") ?? "";

  if (!contentType.includes("json")) {
    return null;
  }

  try {
    return (await response.json()) as ProblemDetails;
  } catch {
    return null;
  }
}

function secureHeaders(apiKey: string): HeadersInit {
  return {
    "X-Api-Key": apiKey
  };
}

function cleanBaseUrl(baseUrl: string): string {
  return baseUrl.replace(/\/+$/, "");
}
