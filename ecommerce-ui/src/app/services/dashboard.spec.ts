// import { TestBed } from '@angular/core/testing';
// import { Dashboard } from './dashboard';

// describe('Dashboard', () => {
//   let service: Dashboard;

//   beforeEach(() => {
//     TestBed.configureTestingModule({});
//     service = TestBed.inject(Dashboard);
//   });

//   it('should be created', () => {
//     expect(service).toBeTruthy();
//   });
// });   


import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { DashboardService } from './dashboard';
import { Dashboard } from '../models/dashboard';

describe('DashboardService', () => {
  let service: DashboardService;
  let httpMock: HttpTestingController;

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

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(DashboardService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve dashboard statistics', () => {
    service.getDashboard().subscribe(result => {
      expect(result).toEqual(mockDashboard);
    });

    const request = httpMock.expectOne(
      'http://localhost:5271/api/Dashboard'
    );

    expect(request.request.method).toBe('GET');
    request.flush(mockDashboard);
  });
});

