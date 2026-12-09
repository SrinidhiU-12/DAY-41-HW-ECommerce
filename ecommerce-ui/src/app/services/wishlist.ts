
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import type { WishlistItem } from '../models/wishlist';

@Injectable({
  providedIn: 'root'
})
export class WishlistService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5271/api/wishlists';

  // GET logged-in user's wishlist
  getWishlist(): Observable<WishlistItem[]> {
    return this.http.get<WishlistItem[]>(this.apiUrl);
  }

  // ADD product to wishlist
  addToWishlist(productId: number): Observable<WishlistItem> {
    return this.http.post<WishlistItem>(
      `${this.apiUrl}/${productId}`,
      null
    );
  }

  // REMOVE product from wishlist
  removeFromWishlist(productId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${productId}`
    );
  }

  // CHECK whether product exists in wishlist
  checkWishlist(productId: number): Observable<{
    productId: number;
    exists: boolean;
  }> {
    return this.http.get<{
      productId: number;
      exists: boolean;
    }>(`${this.apiUrl}/${productId}/exists`);
  }
}
