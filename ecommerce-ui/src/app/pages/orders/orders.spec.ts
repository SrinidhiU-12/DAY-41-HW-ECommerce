// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { Orders } from './orders';

// describe('Orders', () => {
//   let component: Orders;
//   let fixture: ComponentFixture<Orders>;

//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [Orders],
//     }).compileComponents();

//     fixture = TestBed.createComponent(Orders);
//     component = fixture.componentInstance;
//     await fixture.whenStable();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });
// });    



import { provideRouter } from '@angular/router';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { Orders } from './orders';
import { OrderService } from '../../services/order';

describe('Orders', () => {
  let component: Orders;
  let fixture: ComponentFixture<Orders>;

  const mockOrders = [
    {
      orderId: 1,
      userId: 1,
      orderDate: '2026-12-11T07:00:00Z',
      totalAmount: 4998,
      orderStatus: 'Pending',
      deliveryAddress: 'Dindigul',
      paymentMethod: 'Cash',
      paymentStatus: 'Pending',
      orderItems: [
        {
          orderItemId: 1,
          productId: 1,
          productName: 'Wireless Headphones',
          imageUrl: null,
          quantity: 2,
          unitPrice: 2499,
          subtotal: 4998
        }
      ]
    }
  ];

  const orderServiceMock = {
    getMyOrders: vi.fn().mockReturnValue(of(mockOrders)),
    cancelOrder: vi.fn().mockReturnValue(
      of({ message: 'Order cancelled successfully.' })
    )
  };

beforeEach(async () => {
  vi.restoreAllMocks();
  vi.clearAllMocks();

  orderServiceMock.getMyOrders.mockReturnValue(of(mockOrders));
  orderServiceMock.cancelOrder.mockReturnValue(
    of({ message: 'Order cancelled successfully.' })
  );

  await TestBed.configureTestingModule({
    imports: [Orders],
    providers: [
      { provide: OrderService, useValue: orderServiceMock },
      provideRouter([])
    ]
  }).compileComponents();

  fixture = TestBed.createComponent(Orders);
  component = fixture.componentInstance;
  fixture.detectChanges();
});

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load orders successfully', () => {
    expect(component.orders).toEqual(mockOrders);
    expect(component.isLoading).toBe(false);
    expect(orderServiceMock.getMyOrders).toHaveBeenCalled();
  });

  it('should display the order details', () => {
    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.textContent).toContain('Order #1');
    expect(compiled.textContent).toContain('Wireless Headphones');
    expect(compiled.textContent).toContain('Pending');
  });

  // it('should display the empty state when there are no orders', () => {
  //   component.orders = [];
  //   fixture.detectChanges();

  //   const compiled = fixture.nativeElement as HTMLElement;

  //   expect(compiled.textContent).toContain('No orders yet');
  // });   

  it('should display the empty state when there are no orders', () => {
  orderServiceMock.getMyOrders.mockReturnValue(of([]));

  component.loadOrders();
  fixture.detectChanges();

  const compiled = fixture.nativeElement as HTMLElement;

  expect(compiled.textContent).toContain('No orders yet');
});

  it('should cancel a pending order after confirmation', () => {
    vi.spyOn(globalThis, 'confirm').mockReturnValue(true);

    component.cancelOrder(1);

    expect(orderServiceMock.cancelOrder).toHaveBeenCalledWith(1);
    expect(orderServiceMock.getMyOrders).toHaveBeenCalledTimes(2);
  });

  it('should not cancel an order when confirmation is declined', () => {
    vi.spyOn(globalThis, 'confirm').mockReturnValue(false);

    component.cancelOrder(1);

    expect(orderServiceMock.cancelOrder).not.toHaveBeenCalled();
  });
});

