
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { OrderService } from './order';
import { CreateOrderRequest, Order } from '../models/order';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5271/api/Orders';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        OrderService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should create an order', () => {
    const request: CreateOrderRequest = {
      deliveryAddress: 'Dindigul',
      paymentMethod: 'Cash'
    };

    service.createOrder(request).subscribe();

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);

    req.flush({ orderId: 1 });
  });

  it('should get the logged-in user orders', () => {
    service.getMyOrders().subscribe();

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('GET');

    req.flush([]);
  });

  it('should get an order by ID', () => {
    service.getOrderById(1).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);

    expect(req.request.method).toBe('GET');

    req.flush({ orderId: 1 });
  });

  it('should cancel an order', () => {
    service.cancelOrder(1).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);

    expect(req.request.method).toBe('DELETE');

    req.flush({ message: 'Order cancelled successfully.' });
  }); 


  it('should get all orders for admin', () => {
    service.getAllOrders().subscribe();

    const req = httpMock.expectOne(`${apiUrl}/all`);

    expect(req.request.method).toBe('GET');

    req.flush([]);
  });

  it('should update order status for admin', () => {
    service.updateOrderStatus(1, 'Confirmed').subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1/status`);

    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({
      orderStatus: 'Confirmed'
    });

    req.flush({ message: 'Order status updated successfully.' });
  });

  it('should handle HTTP errors when creating an order', () => {
    let errorStatus = 0;

    service.createOrder({
      deliveryAddress: 'Dindigul',
      paymentMethod: 'Cash'
    }).subscribe({
      error: (error) => {
        errorStatus = error.status;
      }
    });

    const req = httpMock.expectOne(apiUrl);

    req.flush(
      { message: 'Insufficient stock.' },
      { status: 400, statusText: 'Bad Request' }
    );

    expect(errorStatus).toBe(400);
  });

});
