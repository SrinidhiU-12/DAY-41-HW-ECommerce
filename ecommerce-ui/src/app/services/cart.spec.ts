
import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { CartService } from './cart';
import { Cart as CartModel } from '../models/cart.model';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5271/api/Carts';

  const mockCart: CartModel = {
    cartId: 1,
    items: [
      {
        cartItemId: 1,
        productId: 1,
        productName: 'Wireless Headphones',
        description: 'Bluetooth headphones',
        imageUrl: null,
        unitPrice: 2499,
        quantity: 2,
        subtotal: 4998,
        stockQuantity: 50
      }
    ],
    totalItems: 2,
    cartTotal: 4998
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CartService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch the cart', () => {
    service.getCart().subscribe(cart => {
      expect(cart).toEqual(mockCart);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCart);
  });

  it('should add an item to the cart', () => {
    service.addItem(1, 2).subscribe(cart => {
      expect(cart).toEqual(mockCart);
    });

    const request = httpMock.expectOne(`${apiUrl}/items`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      productId: 1,
      quantity: 2
    });

    request.flush(mockCart);
  });

  it('should update cart item quantity', () => {
    service.updateItem(1, 3).subscribe(cart => {
      expect(cart).toEqual(mockCart);
    });

    const request = httpMock.expectOne(`${apiUrl}/items/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({
      productId: 1,
      quantity: 3
    });

    request.flush(mockCart);
  });

  it('should remove an item and reload the cart', () => {
    service.removeItem(1).subscribe(cart => {
      expect(cart).toEqual(mockCart);
    });

    const deleteRequest = httpMock.expectOne(`${apiUrl}/items/1`);

    expect(deleteRequest.request.method).toBe('DELETE');

    deleteRequest.flush(null);

    const getRequest = httpMock.expectOne(apiUrl);

    expect(getRequest.request.method).toBe('GET');

    getRequest.flush(mockCart);
  });
});
