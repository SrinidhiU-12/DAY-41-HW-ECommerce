
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  FormArray,
  FormControl
} from '@angular/forms';import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';

import { Cart } from '../../models/cart.model';
import { Order } from '../../models/order';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
   templateUrl: './checkout.html',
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
  cartLoadError = '';

  checkoutForm = this.fb.group({
    deliveryAddress: this.fb.array([
      new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.maxLength(500),
          this.noWhitespaceValidator
        ]
      }),
      new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.maxLength(500)
        ]
      })
    ]),

    paymentMethod: ['Cash', Validators.required]
  });

    get deliveryAddressLines(): FormArray<FormControl<string>> {
    return this.checkoutForm.controls.deliveryAddress;
  }

  addAddressLine(): void {
    this.deliveryAddressLines.push(
      new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(500)]
      })
    );
  }

  removeAddressLine(index: number): void {
    if (index > 1) {
      this.deliveryAddressLines.removeAt(index);
    }
  }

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
  this.cartLoadError = '';

  this.cartService.getCart().subscribe({
    next: (cart) => {
      this.cart = cart;
      this.isLoading = false;
      this.cdr.markForCheck();
    },
    error: () => {
this.cartLoadError = 'Unable to load your cart. Please try again.';
this.isLoading = false;
      this.cdr.markForCheck();
    }
  });
}
private noWhitespaceValidator(control: import('@angular/forms').AbstractControl) {
  return control.value?.trim() ? null : { whitespace: true };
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
  deliveryAddress: this.deliveryAddressLines.value
    .map(line => line.trim())
    .filter(line => line.length > 0)
    .join(', '),
  paymentMethod: this.checkoutForm.value.paymentMethod!
};

    this.orderService.createOrder(request).subscribe({
      next: (order) => {

         console.log('ORDER RESPONSE:', order);
  console.log('DELIVERY ADDRESS:', order.deliveryAddress);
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
