
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import type { Product } from '../models/product.model';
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
