// import { TestBed } from '@angular/core/testing';
// import { HttpInterceptorFn } from '@angular/common/http';
// import { authInterceptor } from './auth-interceptor';

// describe('authInterceptor', () => {
//   const interceptor: HttpInterceptorFn = (req, next) =>
//     TestBed.runInInjectionContext(() => authInterceptor(req, next));

//   beforeEach(() => {
//     TestBed.configureTestingModule({});
//   });

//   it('should be created', () => {
//     expect(interceptor).toBeTruthy();
//   });
// });



import { TestBed } from '@angular/core/testing';
import {
  HttpClient,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { authInterceptor } from './auth-interceptor';
import { TokenService } from '../services/token.service';

describe('authInterceptor', () => {
  let httpMock: HttpTestingController;
  let http: HttpClient;
  let tokenService: TokenService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TokenService,
        provideHttpClient(
          withInterceptors([authInterceptor])
        ),
        provideHttpClientTesting()
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    tokenService = TestBed.inject(TokenService);

    tokenService.removeToken();
  });

  afterEach(() => {
    httpMock.verify();
    tokenService.removeToken();
  });

  it('should be created', () => {
    expect(authInterceptor).toBeTruthy();
  });

  it('should add the Bearer token to the request', () => {
    tokenService.saveToken('test-jwt-token');

    http.get('/api/products').subscribe();

    const req = httpMock.expectOne('/api/products');

    expect(req.request.headers.get('Authorization'))
      .toBe('Bearer test-jwt-token');

    req.flush([]);
  });

  it('should not add Authorization header when token is missing', () => {
    http.get('/api/products').subscribe();

    const req = httpMock.expectOne('/api/products');

    expect(req.request.headers.has('Authorization')).toBe(false);

    req.flush([]);
  });
});
