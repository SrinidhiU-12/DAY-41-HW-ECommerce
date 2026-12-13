// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { AdminInventory } from './admin-inventory';

// describe('AdminInventory', () => {
//   let component: AdminInventory;
//   let fixture: ComponentFixture<AdminInventory>;

//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [AdminInventory],
//     }).compileComponents();

//     fixture = TestBed.createComponent(AdminInventory);
//     component = fixture.componentInstance;
//     await fixture.whenStable();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });
// });    



import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';

import { AdminInventory } from './admin-inventory';
import { InventoryService } from '../../services/inventory';
import { Inventory } from '../../models/inventory';

describe('AdminInventory', () => {
  let component: AdminInventory;
  let fixture: ComponentFixture<AdminInventory>;
  let inventoryService: {
    getInventory: ReturnType<typeof vi.fn>;
    adjustStock: ReturnType<typeof vi.fn>;
  };

  const mockInventory: Inventory[] = [
    {
      inventoryId: 1,
      productId: 41,
      productName: 'Advanced C# Programming',
      categoryName: 'Books',
      price: 799,
      availableStock: 49,
      reorderLevel: 5,
      lastUpdated: '2026-12-13T10:00:00',
      isLowStock: false,
      isOutOfStock: false
    },
    {
      inventoryId: 2,
      productId: 42,
      productName: 'Wireless Mouse',
      categoryName: 'Electronics',
      price: 599,
      availableStock: 3,
      reorderLevel: 5,
      lastUpdated: '2026-12-13T10:00:00',
      isLowStock: true,
      isOutOfStock: false
    },
    {
      inventoryId: 3,
      productId: 43,
      productName: 'USB Cable',
      categoryName: 'Accessories',
      price: 199,
      availableStock: 0,
      reorderLevel: 5,
      lastUpdated: '2026-12-13T10:00:00',
      isLowStock: true,
      isOutOfStock: true
    }
  ];

  beforeEach(async () => {
    inventoryService = {
      getInventory: vi.fn().mockReturnValue(of(mockInventory)),
      adjustStock: vi.fn().mockReturnValue(of({
        ...mockInventory[0],
        availableStock: 59
      }))
    };

    await TestBed.configureTestingModule({
      imports: [AdminInventory],
      providers: [
        {
          provide: InventoryService,
          useValue: inventoryService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminInventory);
    component = fixture.componentInstance;
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load inventory products', () => {
    expect(component.inventory().length).toBe(3);
    expect(component.totalProducts()).toBe(3);
    expect(inventoryService.getInventory).toHaveBeenCalled();
  });

  it('should calculate low-stock and out-of-stock counts', () => {
    expect(component.lowStockCount()).toBe(1);
    expect(component.outOfStockCount()).toBe(1);
  });

  it('should display all products by default', () => {
    expect(component.filteredInventory().length).toBe(3);
  });

  it('should filter low-stock products', () => {
    component.setFilter('low');

    expect(component.filteredInventory().length).toBe(1);
    expect(component.filteredInventory()[0].productName)
      .toBe('Wireless Mouse');
  });

  it('should filter out-of-stock products', () => {
    component.setFilter('out');

    expect(component.filteredInventory().length).toBe(1);
    expect(component.filteredInventory()[0].productName)
      .toBe('USB Cable');
  });

  it('should return all products when all filter is selected', () => {
    component.setFilter('low');
    component.setFilter('all');

    expect(component.filteredInventory().length).toBe(3);
  });

  it('should increase product stock', () => {
    component.setQuantity(41, '10');
    component.adjustStock(41, 'Increase');

    expect(inventoryService.adjustStock).toHaveBeenCalledWith(41, {
      quantity: 10,
      action: 'Increase',
      reason: 'Admin inventory adjustment'
    });

    expect(component.inventory()[0].availableStock).toBe(59);
    expect(component.successMessage()).toContain('successfully increased');
  });

  it('should decrease product stock', () => {
    inventoryService.adjustStock.mockReturnValue(of({
      ...mockInventory[0],
      availableStock: 44
    }));

    component.setQuantity(41, '5');
    component.adjustStock(41, 'Decrease');

    expect(inventoryService.adjustStock).toHaveBeenCalledWith(41, {
      quantity: 5,
      action: 'Decrease',
      reason: 'Admin inventory adjustment'
    });

    expect(component.inventory()[0].availableStock).toBe(44);
    expect(component.successMessage()).toContain('successfully decreased');
  });

  it('should reject invalid stock quantities', () => {
    component.setQuantity(41, '0');
    component.adjustStock(41, 'Increase');

    expect(inventoryService.adjustStock).not.toHaveBeenCalled();
    expect(component.errorMessage()).toContain('valid quantity');
  });

  it('should handle inventory loading errors', () => {
    inventoryService.getInventory.mockReturnValue(
      throwError(() => new Error('API failed'))
    );

    component.loadInventory();

    expect(component.isLoading()).toBe(false);
    expect(component.errorMessage()).toContain('Unable to load inventory');
  });

  it('should handle stock adjustment errors', () => {
    inventoryService.adjustStock.mockReturnValue(
      throwError(() => ({
        error: { message: 'Insufficient stock' }
      }))
    );

    component.setQuantity(41, '100');
    component.adjustStock(41, 'Decrease');

    expect(component.errorMessage()).toBe('Insufficient stock');
    expect(component.adjustingProductId()).toBeNull();
  });
});

