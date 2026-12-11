
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';

import { Cart } from '../../models/cart.model';
import { Order } from '../../models/order';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly cartService = inject(CartService);
  private readonly orderService = inject(OrderService);
  private readonly cdr = inject(ChangeDetectorRef);

  cart: Cart | null = null;
  createdOrder: Order | null = null;

  isLoading = true;
  isSubmitting = false;

  errorMessage = '';

  checkoutForm = this.fb.group({
    deliveryAddress: ['', [
      Validators.required,
      Validators.maxLength(500)
    ]],
    paymentMethod: ['Cash', Validators.required]
  });

  ngOnInit(): void {
    this.loadCart();
  }

  // loadCart(): void {
  //   this.isLoading = true;

  //   this.cartService.getCart().subscribe({
  //     next: (cart) => {
  //       this.cart = cart;
  //       this.isLoading = false;
  //     },
  //     error: () => {
  //       this.errorMessage = 'Unable to load your cart.';
  //       this.isLoading = false;
  //     }
  //   });
  // } 

  loadCart(): void {
  this.isLoading = true;
  this.cdr.markForCheck();

  this.cartService.getCart().subscribe({
    next: (cart) => {
      this.cart = cart;
      this.isLoading = false;
      this.cdr.markForCheck();
    },
    error: () => {
      this.errorMessage = 'Unable to load your cart.';
      this.isLoading = false;
      this.cdr.markForCheck();
    }
  });
}

  placeOrder(): void {
    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    if (!this.cart || this.cart.items.length === 0) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    // const request = this.checkoutForm.getRawValue();
const request = {
  deliveryAddress: this.checkoutForm.value.deliveryAddress!,
  paymentMethod: this.checkoutForm.value.paymentMethod!
};

    this.orderService.createOrder(request).subscribe({
      next: (order) => {
  this.createdOrder = order;
  this.isSubmitting = false;
  this.cdr.markForCheck();

  this.cartService.getCart().subscribe();
},
  error: (error: HttpErrorResponse) => {
  this.errorMessage =
    error.error?.message ?? 'Unable to place your order. Please try again.';

  this.isSubmitting = false;
  this.cdr.markForCheck();
}
    });
  }
}
