
// import { TestBed } from '@angular/core/testing';
// import { AuthService } from './auth';
// import { provideHttpClient } from '@angular/common/http';
// import {
//   provideHttpClientTesting
// } from '@angular/common/http/testing';

// describe('AuthService', () => {
//   let service: AuthService;

//   beforeEach(() => {
//     TestBed.configureTestingModule({
//       providers: [
//         AuthService,
//         provideHttpClient(),
//         provideHttpClientTesting()
//       ]
//     });

//     service = TestBed.inject(AuthService);
//   });

//   it('should be created', () => {
//     expect(service).toBeTruthy();
//   });
// });


import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { AuthService } from './auth';
import { TokenService } from './token.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let tokenService: TokenService;

  const mockResponse = {
    userId: 1,
    name: 'Test Customer',
    email: 'testcustomer@nexamart.com',
    role: 'Customer' as const,
    token: 'mock-jwt-token'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        TokenService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    tokenService = TestBed.inject(TokenService);
    tokenService.removeToken();
  });

  afterEach(() => {
    httpMock.verify();
    tokenService.removeToken();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should register a customer and save the token', () => {
    const request = {
      name: 'Test Customer',
      email: 'testcustomer@nexamart.com',
      password: 'Test@123'
    };

    service.register(request).subscribe(response => {
      expect(response).toEqual(mockResponse);
      expect(tokenService.getToken()).toBe(mockResponse.token);
    });

    const req = httpMock.expectOne(
      'http://localhost:5271/api/auth/register'
    );

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);

    req.flush(mockResponse);
  });

  it('should login a customer and save the token', () => {
    const request = {
      email: 'testcustomer@nexamart.com',
      password: 'Test@123'
    };

    service.login(request).subscribe(response => {
      expect(response).toEqual(mockResponse);
      expect(tokenService.getToken()).toBe(mockResponse.token);
    });

    const req = httpMock.expectOne(
      'http://localhost:5271/api/auth/login'
    );

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);

    req.flush(mockResponse);
  });

  it('should not save a token when registration fails', () => {
    service.register({
      name: 'Test Customer',
      email: 'testcustomer@nexamart.com',
      password: 'Test@123'
    }).subscribe({
      error: () => {
        expect(tokenService.getToken()).toBeNull();
      }
    });

    const req = httpMock.expectOne(
      'http://localhost:5271/api/auth/register'
    );

    req.flush(
      { message: 'Email already exists' },
      { status: 409, statusText: 'Conflict' }
    );
  });

  it('should not save a token when login fails', () => {
    service.login({
      email: 'testcustomer@nexamart.com',
      password: 'WrongPassword'
    }).subscribe({
      error: () => {
        expect(tokenService.getToken()).toBeNull();
      }
    });

    const req = httpMock.expectOne(
      'http://localhost:5271/api/auth/login'
    );

    req.flush(
      { message: 'Invalid credentials' },
      { status: 401, statusText: 'Unauthorized' }
    );
  });

  it('should remove the token during logout', () => {
    tokenService.saveToken('mock-jwt-token');

    service.logout();

    expect(tokenService.getToken()).toBeNull();
  });

  it('should return true when authenticated', () => {
    tokenService.saveToken('mock-jwt-token');

    expect(service.isAuthenticated()).toBe(true);
  });

  it('should return false when not authenticated', () => {
    expect(service.isAuthenticated()).toBe(false);
  });
});

