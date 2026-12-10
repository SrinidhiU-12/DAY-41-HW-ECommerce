
// import { Component, OnInit, inject } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { RouterLink } from '@angular/router';
// import { CartService } from '../../services/cart';
// import { Cart as CartModel } from '../../models/cart.model';

// @Component({
//   selector: 'app-cart',
// imports: [CommonModule, RouterLink],
//   templateUrl: './cart.html',
//   styleUrl: './cart.css'
// })
// export class Cart implements OnInit {

//   private readonly cartService = inject(CartService);

//   cart: CartModel | null = null;
//   isLoading = true;
//   errorMessage = '';

//   ngOnInit(): void {
//     this.loadCart();
//   }

//   loadCart(): void {
//     this.isLoading = true;
//     this.errorMessage = '';

//     this.cartService.getCart().subscribe({
//       next: (cart) => {
//         this.cart = cart;
//         this.isLoading = false;
//       },
//       error: (error: unknown) => {
//         console.error('LOAD CART ERROR:', error);
//         this.errorMessage = 'Unable to load your cart. Please try again.';
//         this.isLoading = false;
//       }
//     });
//   }

//   updateQuantity(productId: number, quantity: number): void {
//     if (quantity < 1) return;

//     this.cartService.updateItem(productId, quantity).subscribe({
//       next: (cart) => {
//         this.cart = cart;
//       },
//       error: (error: unknown) => {
//         console.error('UPDATE CART ERROR:', error);
//         this.errorMessage = 'Unable to update product quantity.';
//       }
//     });
//   }

//   removeItem(productId: number): void {
//     this.cartService.removeItem(productId).subscribe({
//       next: (cart) => {
//         this.cart = cart;
//       },
//       error: (error: unknown) => {
//         console.error('REMOVE CART ITEM ERROR:', error);
//         this.errorMessage = 'Unable to remove product from cart.';
//       }
//     });
//   }
// }




import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { CartService } from '../../services/cart';
import { Cart as CartModel } from '../../models/cart.model';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {

  private readonly cartService = inject(CartService);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly cart$ = this.cartService.cart$;

  cart: CartModel | null = null;
  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (cart) => {
        this.cart = cart;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        console.error('LOAD CART ERROR:', error);
        this.errorMessage = 'Unable to load your cart. Please try again.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity < 1) return;

    this.cartService.updateItem(productId, quantity).subscribe({
      next: (cart) => {
        this.cart = cart;
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        console.error('UPDATE CART ERROR:', error);
        this.errorMessage = 'Unable to update product quantity.';
        this.cdr.markForCheck();
      }
    });
  }

  removeItem(productId: number): void {
    this.cartService.removeItem(productId).subscribe({
      next: (cart) => {
        this.cart = cart;
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        console.error('REMOVE CART ITEM ERROR:', error);
        this.errorMessage = 'Unable to remove product from cart.';
        this.cdr.markForCheck();
      }
    });
  }
}
