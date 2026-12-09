// import { TestBed } from '@angular/core/testing';
// import { CanActivateFn } from '@angular/router';
// import { adminGuard } from './admin-guard';

// describe('adminGuard', () => {
//   const executeGuard: CanActivateFn = (...guardParameters) =>
//     TestBed.runInInjectionContext(() => adminGuard(...guardParameters));

//   beforeEach(() => {
//     TestBed.configureTestingModule({});
//   });

//   it('should be created', () => {
//     expect(executeGuard).toBeTruthy();
//   });
// });



import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { adminGuard } from './admin-guard';
import { TokenService } from '../services/token.service';

describe('adminGuard', () => {
  let tokenService: TokenService;
  let router: Router;

  const createToken = (role: string): string => {
    const payload = btoa(JSON.stringify({ role }))
      .replace(/=/g, '')
      .replace(/\+/g, '-')
      .replace(/\//g, '_');

    return `header.${payload}.signature`;
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TokenService,
        {
          provide: Router,
          useValue: {
            createUrlTree: vi.fn().mockReturnValue('/')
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

  it('should allow access for Admin role', () => {
    tokenService.saveToken(createToken('Admin'));

    const result = TestBed.runInInjectionContext(() =>
      adminGuard({} as any, {} as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect Customer role to home', () => {
    tokenService.saveToken(createToken('Customer'));

    const result = TestBed.runInInjectionContext(() =>
      adminGuard({} as any, {} as any)
    );

    expect(router.createUrlTree).toHaveBeenCalledWith(['/']);
    expect(result).toBe('/');
  });

  it('should redirect when no role exists', () => {
    const result = TestBed.runInInjectionContext(() =>
      adminGuard({} as any, {} as any)
    );

    expect(router.createUrlTree).toHaveBeenCalledWith(['/']);
    expect(result).toBe('/');
  });
});
