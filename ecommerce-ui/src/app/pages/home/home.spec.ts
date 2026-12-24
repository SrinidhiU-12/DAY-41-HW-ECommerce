
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';
import { Home } from './home';
import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { vi } from 'vitest';
import { CartService } from '../../services/cart';

describe('Home', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;

  const cartServiceMock = {
  addItem: vi.fn().mockReturnValue(of({}))
};

  const mockProducts = [
    {
      productId: 1,
      productName: 'Wireless Headphones',
      description: 'High-quality wireless headphones',
      price: 2499,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true
    }
  ];

  const mockCategories = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true
    }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],

      providers: [
        provideRouter([]),
        {
  provide: CartService,
  useValue: cartServiceMock
},
        {
          provide: ProductService,
          useValue: {
            getProducts: () => of(mockProducts)
          }
        },
        {
          provide: CategoryService,
          useValue: {
            getCategories: () => of(mockCategories)
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the home component', () => {
    expect(component).toBeTruthy();
  });

  it('should stop loading after products and categories load successfully', () => {
  expect(component.isLoading).toBe(false);
  expect(component.categoriesLoading).toBe(false);
  expect(component.errorMessage).toBe('');
  expect(component.categoryError).toBe('');
});

it('should display an error when products fail to load', () => {
  const productService = TestBed.inject(ProductService);

  vi.spyOn(productService, 'getProducts')
    .mockReturnValue(throwError(() => new Error('API failed')));

  component.loadProducts();

  expect(component.isLoading).toBe(false);
  expect(component.errorMessage)
    .toBe('Unable to load products. Please try again later.');
});

  it('should display the welcome heading', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Discover More.');
    expect(element.textContent).toContain('Shop');
    expect(element.textContent).toContain('Smarter.');
  });

  it('should display the featured product name', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Wireless Headphones');
  });

  it('should display the product price', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('2,499');
  });

  it('should update the customer name using two-way binding', async () => {
    const nameInput: HTMLInputElement =
      fixture.nativeElement.querySelector('#customerName');

    nameInput.value = 'Srinidhi';
    nameInput.dispatchEvent(new Event('input'));

    fixture.detectChanges();
    await fixture.whenStable();

    expect(component.customerName).toBe('Srinidhi');
  });

  // it('should display the welcome message after valid form submission', async () => {
  //   component.customerName = 'Srinidhi';
  //   component.customerEmail = 'srinidhi@example.com';

  //   fixture.detectChanges();

  //   const form: HTMLFormElement =
  //     fixture.nativeElement.querySelector('.welcome-form');

  //   form.dispatchEvent(new Event('submit'));

  //   fixture.detectChanges();
  //   await fixture.whenStable();

  //   expect(component.welcomeSuccess)
  //     .toBe('Hello Srinidhi! Welcome to NexaMart.');
  // });
  it('should display the welcome message after valid form submission', () => {
  component.customerName = 'Srinidhi';

  component.onWelcomeSubmit(true);

  expect(component.welcomeSuccess)
    .toBe('Hello Srinidhi! Welcome to NexaMart.');
});

  // it('should call the Add to Cart handler with the product name', () => {
  //   const handler = vi.spyOn(component, 'handleAddToCart');

  //   component.handleAddToCart('Wireless Headphones');

  //   expect(handler).toHaveBeenCalledWith('Wireless Headphones');
  // });
  it('should add a product to the cart using its product ID', () => {
  const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {});

  component.handleAddToCart(1);

  expect(cartServiceMock.addItem).toHaveBeenCalledWith(1, 1);
  expect(alertSpy).toHaveBeenCalledWith(
    'Product added to cart successfully!'
  );

  alertSpy.mockRestore();
});

  it('should scroll to featured products when Shop Now is clicked', () => {
    const featuredSection: HTMLElement =
      fixture.nativeElement.querySelector('#featured-products');

    const scrollSpy = vi.fn();
    featuredSection.scrollIntoView = scrollSpy;

    component.shopNow();

    expect(scrollSpy).toHaveBeenCalledWith({
      behavior: 'smooth'
    });
  });
});
