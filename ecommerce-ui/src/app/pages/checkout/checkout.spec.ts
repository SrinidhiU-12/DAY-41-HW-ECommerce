
// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { Checkout } from './checkout';

// describe('Checkout', () => {
//   let component: Checkout;
//   let fixture: ComponentFixture<Checkout>;

//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [Checkout]
//     }).compileComponents();

//     fixture = TestBed.createComponent(Checkout);
//     component = fixture.componentInstance;
//     fixture.detectChanges();
//   });

//   it('should create the component', () => {
//     expect(component).toBeTruthy();
//   });

//   it('should display checkout works message', () => {
//     const compiled = fixture.nativeElement as HTMLElement;

//     expect(compiled.querySelector('p')?.textContent)
//       .toContain('checkout works!');
//   });
// });



import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { Checkout } from './checkout';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';

describe('Checkout', () => {
  let component: Checkout;
  let fixture: ComponentFixture<Checkout>;

  const mockCart = {
    cartId: 1,
    items: [
      {
        cartItemId: 1,
        productId: 1,
        productName: 'Wireless Headphones',
        description: 'Wireless headphones',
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

  const mockOrder = {
    orderId: 1,
    userId: 1,
    orderDate: '2026-12-11T07:00:00Z',
    totalAmount: 4998,
    orderStatus: 'Pending',
    deliveryAddress: 'Dindigul',
    paymentMethod: 'Cash',
    paymentStatus: 'Pending',
    orderItems: []
  };

  const cartServiceMock = {
    getCart: vi.fn().mockReturnValue(of(mockCart))
  };

  const orderServiceMock = {
    createOrder: vi.fn().mockReturnValue(of(mockOrder))
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        { provide: CartService, useValue: cartServiceMock },
        { provide: OrderService, useValue: orderServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load the cart successfully', () => {
    expect(component.cart).toEqual(mockCart);
    expect(component.isLoading).toBe(false);
    expect(cartServiceMock.getCart).toHaveBeenCalled();
  });

  it('should mark the delivery address as required', () => {
    const addressControl = component.checkoutForm.get('deliveryAddress');

    expect(addressControl?.hasError('required')).toBe(true);
  });

  it('should create an order when the form is valid', () => {
    component.checkoutForm.setValue({
      deliveryAddress: 'Dindigul',
      paymentMethod: 'Cash'
    });

    component.placeOrder();

    expect(orderServiceMock.createOrder).toHaveBeenCalledWith({
      deliveryAddress: 'Dindigul',
      paymentMethod: 'Cash'
    });

    expect(component.createdOrder).toEqual(mockOrder);
    expect(component.isSubmitting).toBe(false);
  });
});
