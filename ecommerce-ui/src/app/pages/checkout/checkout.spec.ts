
// // import { ComponentFixture, TestBed } from '@angular/core/testing';
// // import { Checkout } from './checkout';

// // describe('Checkout', () => {
// //   let component: Checkout;
// //   let fixture: ComponentFixture<Checkout>;

// //   beforeEach(async () => {
// //     await TestBed.configureTestingModule({
// //       imports: [Checkout]
// //     }).compileComponents();

// //     fixture = TestBed.createComponent(Checkout);
// //     component = fixture.componentInstance;
// //     fixture.detectChanges();
// //   });

// //   it('should create the component', () => {
// //     expect(component).toBeTruthy();
// //   });

// //   it('should display checkout works message', () => {
// //     const compiled = fixture.nativeElement as HTMLElement;

// //     expect(compiled.querySelector('p')?.textContent)
// //       .toContain('checkout works!');
// //   });
// // });



// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { of, throwError } from 'rxjs';
// import { vi } from 'vitest';

// import { Checkout } from './checkout';
// import { CartService } from '../../services/cart';
// import { OrderService } from '../../services/order';

// describe('Checkout', () => {
//   let component: Checkout;
//   let fixture: ComponentFixture<Checkout>;

//   const mockCart = {
//     cartId: 1,
//     items: [
//       {
//         cartItemId: 1,
//         productId: 1,
//         productName: 'Wireless Headphones',
//         description: 'Wireless headphones',
//         imageUrl: null,
//         unitPrice: 2499,
//         quantity: 2,
//         subtotal: 4998,
//         stockQuantity: 50
//       }
//     ],
//     totalItems: 2,
//     cartTotal: 4998
//   };

//   const mockOrder = {
//     orderId: 1,
//     userId: 1,
//     orderDate: '2026-12-11T07:00:00Z',
//     totalAmount: 4998,
//     orderStatus: 'Pending',
//     deliveryAddress: ['Dindigul', ''],
//     paymentMethod: 'Cash',
//     paymentStatus: 'Pending',
//     orderItems: []
//   };

//   const cartServiceMock = {
//     getCart: vi.fn().mockReturnValue(of(mockCart))
//   };

//   const orderServiceMock = {
//     createOrder: vi.fn().mockReturnValue(of(mockOrder))
//   };

//   beforeEach(async () => {
//     vi.clearAllMocks(); 
//     orderServiceMock.createOrder.mockReturnValue(of(mockOrder));

//     await TestBed.configureTestingModule({
//       imports: [Checkout],
//       providers: [
//         { provide: CartService, useValue: cartServiceMock },
//         { provide: OrderService, useValue: orderServiceMock }
//       ]
//     }).compileComponents();

//     fixture = TestBed.createComponent(Checkout);
//     component = fixture.componentInstance;
//     fixture.detectChanges();
//   });

//   it('should create the component', () => {
//     expect(component).toBeTruthy();
//   });

//   it('should load the cart successfully', () => {
//     expect(component.cart).toEqual(mockCart);
//     expect(component.isLoading).toBe(false);
//     expect(cartServiceMock.getCart).toHaveBeenCalled();
//   });

//   it('should mark the delivery address as required', () => {
//     const addressControl = component.deliveryAddressLines.at(0);

// expect(addressControl.hasError('required')).toBe(true);
//   });   

//   it('should reject delivery addresses containing only whitespace', () => {
//   const addressControl = component.checkoutForm.get('deliveryAddress');

//   addressControl?.setValue('   ');

//   expect(addressControl?.hasError('whitespace')).toBe(true);
//   expect(addressControl?.valid).toBe(false);
// });

//   it('should reject delivery addresses longer than 500 characters', () => {
//   const addressControl = component.checkoutForm.get('deliveryAddress');

//   addressControl?.setValue('A'.repeat(501));

//   expect(addressControl?.hasError('maxlength')).toBe(true);
// });

// it('should not create an order when the form is invalid', () => {
//   component.checkoutForm.setValue({
//     deliveryAddress: [''],
//     paymentMethod: 'Cash'
//   });

//   component.placeOrder();

//   expect(orderServiceMock.createOrder).not.toHaveBeenCalled();
//   expect(component.checkoutForm.controls.deliveryAddress.touched).toBe(true);
// });

// //   it('should create an order when the form is valid', () => {
// //     component.checkoutForm.setValue({
// //       deliveryAddress: 'Dindigul',
// //       paymentMethod: 'Cash'
// //     }); 

// //     component.placeOrder();

// //     expect(orderServiceMock.createOrder).toHaveBeenCalledWith({
// //       deliveryAddress: 'Dindigul',
// //       paymentMethod: 'Cash'
// //     });

// //     expect(component.createdOrder).toEqual(mockOrder);
// //     expect(component.isSubmitting).toBe(false);
// //   });
// // }); 


//   it('should display an error when order creation fails', () => {
//     orderServiceMock.createOrder.mockReturnValue(
//       throwError(() => ({
//         error: { message: 'Insufficient stock.' },
//         status: 400
//       }))
//     );

//     component.checkoutForm.setValue({
//       deliveryAddress: ['Dindigul', ''],
//       paymentMethod: 'Cash'
//     });

//     component.placeOrder();

//     expect(component.errorMessage).toBe('Insufficient stock.');
//     expect(component.isSubmitting).toBe(false);
//     expect(component.createdOrder).toBeNull();
//   });

//   it('should create an order when the form is valid', () => {
//     component.checkoutForm.setValue({
//       deliveryAddress: 'Dindigul',
//       paymentMethod: 'Cash'
//     });

//     component.placeOrder();

//     expect(orderServiceMock.createOrder).toHaveBeenCalledWith({
//       deliveryAddress: 'Dindigul',
//       paymentMethod: 'Cash'
//     });

//     expect(component.createdOrder).toEqual(mockOrder);
//     expect(component.isSubmitting).toBe(false);
//   });
// });




import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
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
    orderServiceMock.createOrder.mockReturnValue(of(mockOrder));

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

  it('should initialize two delivery address lines', () => {
    expect(component.deliveryAddressLines.length).toBe(2);
  });

  it('should mark the delivery address as required', () => {
    const addressControl = component.deliveryAddressLines.at(0);

    expect(addressControl.hasError('required')).toBe(true);
  });

  it('should reject delivery addresses containing only whitespace', () => {
    const addressControl = component.deliveryAddressLines.at(0);

    addressControl.setValue('   ');

    expect(addressControl.hasError('whitespace')).toBe(true);
    expect(addressControl.valid).toBe(false);
  });

  it('should reject delivery addresses longer than 500 characters', () => {
    const addressControl = component.deliveryAddressLines.at(0);

    addressControl.setValue('A'.repeat(501));

    expect(addressControl.hasError('maxlength')).toBe(true);
  });

  it('should add a new address line', () => {
    component.addAddressLine();

    expect(component.deliveryAddressLines.length).toBe(3);
  });

  it('should remove an additional address line', () => {
    component.addAddressLine();
    component.removeAddressLine(2);

    expect(component.deliveryAddressLines.length).toBe(2);
  });

  it('should not remove the first required address line', () => {
    component.removeAddressLine(0);

    expect(component.deliveryAddressLines.length).toBe(2);
  });

  it('should not create an order when the form is invalid', () => {
    component.checkoutForm.setValue({
      deliveryAddress: ['', ''],
      paymentMethod: 'Cash'
    });

    component.placeOrder();

    expect(orderServiceMock.createOrder).not.toHaveBeenCalled();
    expect(component.deliveryAddressLines.at(0).touched).toBe(true);
  });

  it('should display an error when order creation fails', () => {
    orderServiceMock.createOrder.mockReturnValue(
      throwError(() => ({
        error: { message: 'Insufficient stock.' },
        status: 400
      }))
    );

    component.checkoutForm.setValue({
      deliveryAddress: ['Dindigul', ''],
      paymentMethod: 'Cash'
    });

    component.placeOrder();

    expect(component.errorMessage).toBe('Insufficient stock.');
    expect(component.isSubmitting).toBe(false);
    expect(component.createdOrder).toBeNull();
  });

  it('should create an order when the form is valid', () => {
    component.checkoutForm.setValue({
      deliveryAddress: ['Dindigul', ''],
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

  it('should combine multiple address lines when creating an order', () => {
    component.checkoutForm.setValue({
      deliveryAddress: ['PSNACET', 'Dindigul'],
      paymentMethod: 'Cash'
    });

    component.placeOrder();

    expect(orderServiceMock.createOrder).toHaveBeenCalledWith({
      deliveryAddress: 'PSNACET, Dindigul',
      paymentMethod: 'Cash'
    });
  });
});

