
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { InventoryService } from './inventory';
import { Inventory } from '../models/inventory';

describe('InventoryService', () => {
  let service: InventoryService;
  let httpMock: HttpTestingController;

  const mockInventory: Inventory = {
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
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(InventoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve all inventory', () => {
    service.getInventory().subscribe(result => {
      expect(result).toEqual([mockInventory]);
    });

    const request = httpMock.expectOne(
      'http://localhost:5271/api/Inventory'
    );

    expect(request.request.method).toBe('GET');
    request.flush([mockInventory]);
  });

  it('should retrieve low-stock products', () => {
    service.getLowStock().subscribe(result => {
      expect(result).toEqual([mockInventory]);
    });

    const request = httpMock.expectOne(
      'http://localhost:5271/api/Inventory/low-stock'
    );

    expect(request.request.method).toBe('GET');
    request.flush([mockInventory]);
  });

  it('should retrieve out-of-stock products', () => {
    service.getOutOfStock().subscribe(result => {
      expect(result).toEqual([]);
    });

    const request = httpMock.expectOne(
      'http://localhost:5271/api/Inventory/out-of-stock'
    );

    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('should increase product stock', () => {
    service.adjustStock(41, {
      quantity: 10,
      action: 'Increase',
      reason: 'Restock'
    }).subscribe(result => {
      expect(result.availableStock).toBe(59);
    });

    const request = httpMock.expectOne(
      'http://localhost:5271/api/Inventory/product/41/adjust'
    );

    expect(request.request.method).toBe('PUT');

    expect(request.request.body).toEqual({
      quantity: 10,
      action: 'Increase',
      reason: 'Restock'
    });

    request.flush({
      ...mockInventory,
      availableStock: 59
    });
  });
});
