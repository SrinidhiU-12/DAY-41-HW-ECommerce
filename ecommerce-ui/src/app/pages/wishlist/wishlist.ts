
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WishlistService } from '../../services/wishlist';
import type { WishlistItem } from '../../models/wishlist';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './wishlist.html',
  styleUrl: './wishlist.css'
})
export class Wishlist implements OnInit {

  private wishlistService = inject(WishlistService);

  wishlistItems = signal<WishlistItem[]>([]);
  isLoading = signal<boolean>(true);
  errorMessage = signal<string>('');

  ngOnInit(): void {
    this.loadWishlist();
  }

  // Fetch wishlist items
  loadWishlist(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.wishlistService.getWishlist().subscribe({
      next: (items) => {
        this.wishlistItems.set(items);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load your wishlist. Please try again.');
        this.isLoading.set(false);
      }
    });
  }

  // Remove product from wishlist
  removeFromWishlist(productId: number): void {
    this.wishlistService.removeFromWishlist(productId).subscribe({
      next: () => {
        this.wishlistItems.update(items =>
          items.filter(item => item.productId !== productId)
        );
      },
      error: () => {
        this.errorMessage.set('Unable to remove this product. Please try again.');
      }
    });
  }
}
