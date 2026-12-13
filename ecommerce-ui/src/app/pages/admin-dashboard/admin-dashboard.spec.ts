
// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { provideRouter } from '@angular/router';
// import { provideHttpClient } from '@angular/common/http';
// import { AdminDashboard } from './admin-dashboard';

// describe('AdminDashboard', () => {
//   let component: AdminDashboard;
//   let fixture: ComponentFixture<AdminDashboard>;

//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [AdminDashboard],
//       providers: [
//         provideRouter([]),
//         provideHttpClient()
//       ]
//     }).compileComponents();

//     fixture = TestBed.createComponent(AdminDashboard);
//     component = fixture.componentInstance;
//     fixture.detectChanges();
//     await fixture.whenStable();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });
// }); 



import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { AdminDashboard } from './admin-dashboard';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { DashboardService } from '../../services/dashboard';

import { Product } from '../../models/product.model';
import { Category } from '../../models/category.model';
import { Dashboard } from '../../models/dashboard';

describe('AdminDashboard', () => {
  let component: AdminDashboard;
  let fixture: ComponentFixture<AdminDashboard>;

  let productService: {
    getProducts: ReturnType<typeof vi.fn>;
  };

  let categoryService: {
    getCategories: ReturnType<typeof vi.fn>;
  };

  let dashboardService: {
    getDashboard: ReturnType<typeof vi.fn>;
  };

  const mockProducts: Product[] = [
    {
      productId: 1,
      productName: 'Wireless Headphones',
      description: 'Wireless headphones',
      imageUrl: null,
      price: 2499,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true,
      createdAt: '2026-12-13T00:00:00'
    },
    {
      productId: 2,
      productName: 'Smart Watch',
      description: 'Smart watch',
      imageUrl: null,
      price: 3999,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: false,
      createdAt: '2026-12-13T00:00:00'
    }
  ];

  const mockCategories = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products'
    } as Category
  ];

  const mockDashboard: Dashboard = {
    totalSales: 799,
    totalOrders: 5,
    totalProducts: 35,
    totalCustomers: 2,
    productSales: [
      {
        productId: 41,
        productName: 'Advanced C# Programming',
        totalQuantitySold: 1,
        totalRevenue: 799
      }
    ]
  };

  beforeEach(async () => {
    productService = {
      getProducts: vi.fn().mockReturnValue(of(mockProducts))
    };

    categoryService = {
      getCategories: vi.fn().mockReturnValue(of(mockCategories))
    };

    dashboardService = {
      getDashboard: vi.fn().mockReturnValue(of(mockDashboard))
    };

    await TestBed.configureTestingModule({
      imports: [AdminDashboard],
      providers: [
        provideRouter([]),
        {
          provide: ProductService,
          useValue: productService
        },
        {
          provide: CategoryService,
          useValue: categoryService
        },
        {
          provide: DashboardService,
          useValue: dashboardService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminDashboard);
    component = fixture.componentInstance;

    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load dashboard statistics', () => {
    expect(component.dashboard()).toEqual(mockDashboard);
    expect(component.dashboard()?.totalSales).toBe(799);
    expect(component.dashboard()?.totalOrders).toBe(5);
    expect(component.dashboard()?.totalCustomers).toBe(2);
  });

  it('should load product and category statistics', () => {
    expect(component.totalProducts()).toBe(2);
    expect(component.activeProducts()).toBe(1);
    expect(component.inactiveProducts()).toBe(1);
    expect(component.totalCategories()).toBe(1);
  });

  it('should display product-wise sales', () => {
    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.textContent).toContain(
      'Advanced C# Programming'
    );

    expect(compiled.textContent).toContain('799');
  });

  it('should display an empty sales message when there are no sales', async () => {
    dashboardService.getDashboard.mockReturnValue(
      of({
        ...mockDashboard,
        productSales: []
      })
    );

    component.loadDashboardData();
    await fixture.whenStable();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.textContent).toContain(
      'No paid product sales available yet.'
    );
  });

 it('should handle dashboard API errors', async () => {
  dashboardService.getDashboard.mockReturnValue(
    throwError(() => new Error('Dashboard API failed'))
  );

  component.loadDashboardData();
  await fixture.whenStable();
  fixture.detectChanges();

  // Previously loaded dashboard data should remain available.
  expect(component.dashboard()).toEqual(mockDashboard);

  expect(component.errorMessage()).toContain(
    'Unable to load sales statistics.'
  );
});
});
