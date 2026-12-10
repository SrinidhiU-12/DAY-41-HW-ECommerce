// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { Products } from './products';

// describe('Products', () => {
//   let component: Products;
//   let fixture: ComponentFixture<Products>;

//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [Products],
//     }).compileComponents();

//     fixture = TestBed.createComponent(Products);
//     component = fixture.componentInstance;
//     await fixture.whenStable();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });
// });


import { ComponentFixture, TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { of } from 'rxjs';

import { Products } from './products';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { WishlistService } from '../../services/wishlist';
import { TokenService } from '../../services/token.service';
import { CartService } from '../../services/cart';

describe('Products', () => {
  let component: Products;
  let fixture: ComponentFixture<Products>;

  const mockCatalog = {
    items: [],
    pageNumber: 1,
    pageSize: 10,
    totalCount: 35,
    totalPages: 4
  };

  const productServiceMock = {
    getCatalog: vi.fn()
  };

  const categoryServiceMock = {
    getCategories: vi.fn()
  };

  const wishlistServiceMock = {
    getWishlist: vi.fn()
  };

  const tokenServiceMock = {
    isLoggedIn: vi.fn()
  };

  const cartServiceMock = {
    addItem: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    productServiceMock.getCatalog.mockReturnValue(of(mockCatalog));
    categoryServiceMock.getCategories.mockReturnValue(of([]));
    wishlistServiceMock.getWishlist.mockReturnValue(of([]));
    tokenServiceMock.isLoggedIn.mockReturnValue(false);
    cartServiceMock.addItem.mockReturnValue(of({}));

    await TestBed.configureTestingModule({
      imports: [Products],
      providers: [
        { provide: ProductService, useValue: productServiceMock },
        { provide: CategoryService, useValue: categoryServiceMock },
        { provide: WishlistService, useValue: wishlistServiceMock },
        { provide: TokenService, useValue: tokenServiceMock },
        { provide: CartService, useValue: cartServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Products);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load products from the catalogue API', () => {
    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      undefined, undefined, undefined, undefined,
      undefined, 1, 10
    );
  });

  it('should search products by keyword', () => {
    productServiceMock.getCatalog.mockClear();

    const event = {
      target: { value: 'headphones' }
    } as unknown as Event;

    component.onSearchChange(event);

    expect(component.searchTerm).toBe('headphones');
    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      'headphones', undefined, undefined, undefined,
      undefined, 1, 10
    );
  });

  it('should filter products by category', () => {
    productServiceMock.getCatalog.mockClear();

    component.selectCategory(2);

    expect(component.selectedCategoryId).toBe(2);
    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      undefined, 2, undefined, undefined,
      undefined, 1, 10
    );
  });

  it('should filter products by minimum price', () => {
    productServiceMock.getCatalog.mockClear();

    const event = {
      target: { value: '500' }
    } as unknown as Event;

    component.onMinPriceChange(event);

    expect(component.minPrice).toBe(500);
    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      undefined, undefined, 500, undefined,
      undefined, 1, 10
    );
  });

  it('should sort products by price from low to high', () => {
    productServiceMock.getCatalog.mockClear();

    const event = {
      target: { value: 'priceLowToHigh' }
    } as unknown as Event;

    component.onSortChange(event);

    expect(component.sortOption).toBe('priceLowToHigh');
    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      undefined, undefined, undefined, undefined,
      'price-low-to-high', 1, 10
    );
  });

  it('should navigate to the selected page', () => {
    productServiceMock.getCatalog.mockClear();

    component.goToPage(2);

    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      undefined, undefined, undefined, undefined,
      undefined, 2, 10
    );
  });

  it('should reset all filters', () => {
    productServiceMock.getCatalog.mockClear();

    component.searchTerm = 'watch';
    component.selectedCategoryId = 2;
    component.minPrice = 500;
    component.maxPrice = 5000;
    component.sortOption = 'priceLowToHigh';
    component.currentPage = 3;

    component.resetFilters();

    expect(component.searchTerm).toBe('');
    expect(component.selectedCategoryId).toBeNull();
    expect(component.minPrice).toBeNull();
    expect(component.maxPrice).toBeNull();
    expect(component.sortOption).toBe('default');
    expect(component.currentPage).toBe(1);

    expect(productServiceMock.getCatalog).toHaveBeenCalledWith(
      undefined, undefined, undefined, undefined,
      undefined, 1, 10
    );
  });
});

