// import { TestBed } from '@angular/core/testing';
// import { CanActivateFn } from '@angular/router';
// import { authGuard } from './auth-guard';

// describe('authGuard', () => {
//   const executeGuard: CanActivateFn = (...guardParameters) =>
//     TestBed.runInInjectionContext(() => authGuard(...guardParameters));

//   beforeEach(() => {
//     TestBed.configureTestingModule({});
//   });

//   it('should be created', () => {
//     expect(executeGuard).toBeTruthy();
//   });
// });


import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { authGuard } from './auth-guard';
import { TokenService } from '../services/token.service';

describe('authGuard', () => {
  let tokenService: TokenService;
  let router: Router;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TokenService,
        {
          provide: Router,
          useValue: {
            createUrlTree: vi.fn().mockReturnValue('/login')
          }
        }
      ]
    });

    tokenService = TestBed.inject(TokenService);
    router = TestBed.inject(Router);
    tokenService.removeToken();
  });

  afterEach(() => {
    tokenService.removeToken();
  });

  it('should allow access when a token exists', () => {
    tokenService.saveToken('test-jwt-token');

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, {} as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect to login when no token exists', () => {
    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, {} as any)
    );

    expect(router.createUrlTree).toHaveBeenCalledWith(['/login']);
    expect(result).toBe('/login');
  });
});
