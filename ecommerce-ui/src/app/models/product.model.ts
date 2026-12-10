

// export interface Product {
//   productId: number;
//   productName: string;
//   description: string;
//   imageUrl: string | null;
//   price: number;
//   categoryId: number;
//   categoryName: string;
//   isActive: boolean;
// }   

export interface Product {
  productId: number;
  productName: string;
  description: string;
  imageUrl: string | null;
  price: number;
  categoryId: number;
  categoryName: string;
  isActive: boolean;
  createdAt: string;
}

export interface ProductCatalog {
  items: Product[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}