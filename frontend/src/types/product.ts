export type Product = {
  id: number;
  name: string;
  sku: string;
  price: number;
  stock: number;
  category: string;
};

export type CreateProductRequest = {
  name: string;
  sku: string;
  price: number;
  stock: number;
  category: string;
};
