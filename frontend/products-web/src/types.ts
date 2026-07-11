export type Product = {
  id: string;
  name: string;
  colour: string;
  price: number;
  description: string | null;
  sku: string | null;
  createdAt: string;
};

export type CreateProductPayload = {
  name: string;
  colour: string;
  price: number;
  description?: string | null;
  sku?: string | null;
};

export type HealthResponse = {
  status: string;
  service: string;
  checkedAt: string;
};

export type ApiSettings = {
  baseUrl: string;
  apiKey: string;
};
