import { HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import type { Product, ProductCatalog } from '../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5271/api/products';

  // GET all products
  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  // GET paginated product catalogue
getCatalog(
  search?: string,
  categoryId?: number,
  minPrice?: number,
  maxPrice?: number,
  sortBy?: string,
  pageNumber: number = 1,
  pageSize: number = 10
): Observable<ProductCatalog> {

  let params = new HttpParams()
    .set('pageNumber', pageNumber)
    .set('pageSize', pageSize);

  if (search) params = params.set('search', search);
  if (categoryId !== undefined) params = params.set('categoryId', categoryId);
  if (minPrice !== undefined) params = params.set('minPrice', minPrice);
  if (maxPrice !== undefined) params = params.set('maxPrice', maxPrice);
  if (sortBy) params = params.set('sortBy', sortBy);

  return this.http.get<ProductCatalog>(
    `${this.apiUrl}/catalog`,
    { params }
  );
}

  // GET product by ID
  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  // CREATE product
  createProduct(product: {
    productName: string;
    description: string;
    price: number;
    categoryId: number;
  }): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product);
  }

  // UPDATE product
  updateProduct(
    id: number,
    product: {
      productName: string;
      description: string;
      price: number;
      categoryId: number;
      isActive: boolean;
    }
  ): Observable<Product> {
    return this.http.put<Product>(`${this.apiUrl}/${id}`, product);
  }

  // DELETE product
  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
