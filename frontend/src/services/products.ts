import { apiFetch } from './api';
import type { Product, CreateProductRequest } from '../types/product';

export async function getProducts(): Promise<Product[]> {
  return apiFetch<Product[]>('/api/products');
}

export async function searchProducts(term: string): Promise<Product[]> {
  const trimmed = term.trim();
  if (!trimmed) return getProducts();

  // Busca primero por nombre; si no hay resultados intenta por SKU exacto
  const byName = await apiFetch<Product[]>(`/api/products/search?name=${encodeURIComponent(trimmed)}`);
  if (byName.length > 0) return byName;

  const bySku = await apiFetch<Product | null>(`/api/products/sku/${encodeURIComponent(trimmed)}`).catch(() => null);
  return bySku ? [bySku] : [];
}

export async function createProduct(data: CreateProductRequest): Promise<Product> {
  return apiFetch<Product>('/api/products', {
    method: 'POST',
    body: JSON.stringify(data),
  });
}
