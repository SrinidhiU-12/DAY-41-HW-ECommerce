
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';
import { Cart } from './cart';
import { CartService } from '../../services/cart';
import { Cart as CartModel } from '../../models/cart.model';

describe('Cart', () => {
  let component: Cart;
  let fixture: ComponentFixture<Cart>;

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

  const cartServiceMock = {
    cart$: of(mockCart),
    getCart: vi.fn(),
    updateItem: vi.fn(),
    removeItem: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    cartServiceMock.getCart.mockReturnValue(of(mockCart));
    cartServiceMock.updateItem.mockReturnValue(of(mockCart));
    cartServiceMock.removeItem.mockReturnValue(of(mockCart));

  await TestBed.configureTestingModule({
  imports: [Cart],
  providers: [
    { provide: CartService, useValue: cartServiceMock },
    provideRouter([])
  ]
}).compileComponents();

    fixture = TestBed.createComponent(Cart);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load the cart on initialization', () => {
    expect(cartServiceMock.getCart).toHaveBeenCalled();
    expect(component.cart).toEqual(mockCart);
    expect(component.isLoading).toBe(false);
  });

  it('should load cart successfully', () => {
    cartServiceMock.getCart.mockClear();

    component.loadCart();

    expect(cartServiceMock.getCart).toHaveBeenCalled();
    expect(component.cart).toEqual(mockCart);
    expect(component.isLoading).toBe(false);
    expect(component.errorMessage).toBe('');
  });

  it('should handle cart loading errors', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});

    cartServiceMock.getCart.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    component.loadCart();

    expect(component.errorMessage).toBe(
      'Unable to load your cart. Please try again.'
    );
    expect(component.isLoading).toBe(false);

    vi.restoreAllMocks();
  });

  it('should update product quantity successfully', () => {
    component.updateQuantity(1, 3);

    expect(cartServiceMock.updateItem).toHaveBeenCalledWith(1, 3);
    expect(component.cart).toEqual(mockCart);
  });

  it('should not update quantity below one', () => {
    cartServiceMock.updateItem.mockClear();

    component.updateQuantity(1, 0);

    expect(cartServiceMock.updateItem).not.toHaveBeenCalled();
  });

  it('should handle quantity update errors', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});

    cartServiceMock.updateItem.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    component.updateQuantity(1, 3);

    expect(component.errorMessage).toBe(
      'Unable to update product quantity.'
    );

    vi.restoreAllMocks();
  });

  it('should remove a cart item successfully', () => {
    component.removeItem(1);

    expect(cartServiceMock.removeItem).toHaveBeenCalledWith(1);
    expect(component.cart).toEqual(mockCart);
  });

  it('should handle item removal errors', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});

    cartServiceMock.removeItem.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    component.removeItem(1);

    expect(component.errorMessage).toBe(
      'Unable to remove product from cart.'
    );

    vi.restoreAllMocks();
  });
});
