
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  CreateOrderRequest,
  Order
} from '../models/order';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5271/api/Orders';

  // Create a new order from the customer's cart
  createOrder(request: CreateOrderRequest): Observable<Order> {
    return this.http.post<Order>(this.apiUrl, request);
  }

  // Get all orders belonging to the logged-in customer
  getMyOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }  

  // Get all orders (Admin only)
getAllOrders(): Observable<Order[]> {
  return this.http.get<Order[]>(`${this.apiUrl}/all`);
}

  // Get a specific order by ID
  getOrderById(orderId: number): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${orderId}`);
  }

  // Cancel an order
  cancelOrder(orderId: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.apiUrl}/${orderId}`
    );
  } 

  // Update order status (Admin only)
updateOrderStatus(
  orderId: number,
  orderStatus: string
): Observable<{ message: string }> {
  return this.http.put<{ message: string }>(
    `${this.apiUrl}/${orderId}/status`,
    { orderStatus }
  );
}
}
