
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, switchMap, tap } from 'rxjs';

import { Cart } from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5271/api/Carts';

  // Shared cart state
  private readonly cartSubject = new BehaviorSubject<Cart | null>(null);

  readonly cart$ = this.cartSubject.asObservable();

  // Get current user's cart
  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Add product to cart
  addItem(productId: number, quantity: number): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/items`,
      { productId, quantity }
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Update product quantity
  updateItem(productId: number, quantity: number): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${productId}`,
      { productId, quantity }
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Remove product from cart
  removeItem(productId: number): Observable<Cart> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${productId}`
    ).pipe(
      switchMap(() => this.getCart())
    );
  }
}
