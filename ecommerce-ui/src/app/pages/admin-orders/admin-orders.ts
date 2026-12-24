
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { OrderService } from '../../services/order';
import { Order } from '../../models/order';
import { DatePipe } from '@angular/common';
@Component({
  selector: 'app-admin-orders',
  standalone: true,
imports: [DatePipe],
  templateUrl: './admin-orders.html',
  styleUrl: './admin-orders.css'
})
export class AdminOrders implements OnInit {
  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  orders: Order[] = [];
  isLoading = true;
  errorMessage = '';
  successMessage = '';
  orderLoadError = '';

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.orderLoadError = '';

    this.orderService.getAllOrders().subscribe({
      next: (orders) => {
        this.orders = orders;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Failed to load orders.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  updateStatus(order: Order, status: string): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.orderService.updateOrderStatus(order.orderId, status).subscribe({
      next: (response) => {
        this.successMessage =
          response.message || 'Order status updated successfully.';

        this.loadOrders();
      },
      error: (error) => {
        // this.errorMessage =
        //   error.error?.message || 'Failed to update order status.';
        this.orderLoadError =
  error.error?.message || 'Failed to load orders.';
        this.cdr.detectChanges();
      }
    });
  }
}
