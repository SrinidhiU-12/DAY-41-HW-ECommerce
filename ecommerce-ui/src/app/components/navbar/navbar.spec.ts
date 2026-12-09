
// // import { ComponentFixture, TestBed } from '@angular/core/testing';
// // import { provideRouter } from '@angular/router';
// // import { Navbar } from './navbar';

// // describe('Navbar', () => {
// //   let component: Navbar;
// //   let fixture: ComponentFixture<Navbar>;

// //   beforeEach(async () => {
// //     await TestBed.configureTestingModule({
// //       imports: [Navbar],
// //       providers: [provideRouter([])]
// //     }).compileComponents();

// //     fixture = TestBed.createComponent(Navbar);
// //     component = fixture.componentInstance;
// //     fixture.detectChanges();
// //   });

// //   it('should create the navbar component', () => {
// //     expect(component).toBeTruthy();
// //   });

// //   it('should display the Home navigation link', () => {
// //     expect(fixture.nativeElement.textContent).toContain('Home');
// //   });

// //   it('should display the Shop navigation link', () => {
// //     expect(fixture.nativeElement.textContent).toContain('Shop');
// //   });

// //   it('should display the Categories navigation link', () => {
// //     expect(fixture.nativeElement.textContent).toContain('Categories');
// //   });

// //   it('should display the Cart navigation link', () => {
// //     expect(fixture.nativeElement.textContent).toContain('Cart');
// //   });

// //   it('should display the Admin Panel link', () => {
// //     expect(fixture.nativeElement.textContent).toContain('Admin Panel');
// //   });
// // });

// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { provideRouter } from '@angular/router';
// import { vi } from 'vitest';

// import { Navbar } from './navbar';
// import { AuthService } from '../../services/auth';
// import { TokenService } from '../../services/token.service';

// describe('Navbar', () => {
//   let component: Navbar;
//   let fixture: ComponentFixture<Navbar>;

//   const authServiceMock = {
//     isAuthenticated: vi.fn(() => false),
//     logout: vi.fn()
//   };

//   const tokenServiceMock = {
// getRole: vi.fn<() => string | null>(() => null)
//   };

//   beforeEach(async () => {
//     authServiceMock.isAuthenticated.mockReturnValue(false);
//     tokenServiceMock.getRole.mockReturnValue(null);

//     await TestBed.configureTestingModule({
//       imports: [Navbar],
//       providers: [
//         provideRouter([]),
//         { provide: AuthService, useValue: authServiceMock },
//         // { provide: TokenService, useValue: tokenServiceMock }
//       ]
//     }).compileComponents();

//     fixture = TestBed.createComponent(Navbar);
//     component = fixture.componentInstance;
//     fixture.detectChanges();
//   });

//   it('should create the navbar component', () => {
//     expect(component).toBeTruthy();
//   });

//   it('should display the Home navigation link', () => {
//     expect(fixture.nativeElement.textContent).toContain('Home');
//   });

//   it('should display the Shop navigation link', () => {
//     expect(fixture.nativeElement.textContent).toContain('Shop');
//   });

//   it('should display the Categories navigation link', () => {
//     expect(fixture.nativeElement.textContent).toContain('Categories');
//   });

//   it('should display the Cart navigation link', () => {
//     expect(fixture.nativeElement.textContent).toContain('Cart');
//   });

//   // it('should display the Admin Panel link for Admin users', () => {
//   //   tokenServiceMock.getRole.mockReturnValue('Admin');
//   //   fixture.detectChanges();

//   //   expect(fixture.nativeElement.textContent).toContain('Admin Panel');
//   // });
// it('should display the Admin Panel link for Admin users', () => {
//   const tokenService = TestBed.inject(TokenService);
//   const authService = TestBed.inject(AuthService);

//   const payload = btoa(JSON.stringify({ role: 'Admin' }));
//   tokenService.saveToken(`header.${payload}.signature`);

//   vi.spyOn(authService, 'isAuthenticated').mockReturnValue(true);

//   fixture.detectChanges();

//   expect(component.isAdmin).toBe(true);
//   expect(component.isLoggedIn).toBe(true);
//   expect(fixture.nativeElement.textContent).toContain('Admin Panel');
//   expect(fixture.nativeElement.textContent).toContain('Logout');

//   tokenService.removeToken();
// });
// });


import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { vi } from 'vitest';

import { Navbar } from './navbar';
import { AuthService } from '../../services/auth';
import { TokenService } from '../../services/token.service';

describe('Navbar', () => {
  let component: Navbar;
  let fixture: ComponentFixture<Navbar>;

  const authServiceMock = {
    isAuthenticated: vi.fn(() => false),
    logout: vi.fn()
  };

  const tokenServiceMock = {
    getRole: vi.fn<() => string | null>(() => null)
  };

  beforeEach(async () => {
    authServiceMock.isAuthenticated.mockReturnValue(false);
    tokenServiceMock.getRole.mockReturnValue(null);

    await TestBed.configureTestingModule({
      imports: [Navbar],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authServiceMock },
        { provide: TokenService, useValue: tokenServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Navbar);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the navbar component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the Home navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Home');
  });

  it('should display the Shop navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Shop');
  });

  it('should display the Categories navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Categories');
  });

  it('should display the Cart navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Cart');
  });

//   it('should display the Admin Panel link for Admin users', () => {
//     authServiceMock.isAuthenticated.mockReturnValue(true);
//     tokenServiceMock.getRole.mockReturnValue('Admin');

//     fixture.detectChanges();

//     console.log('isLoggedIn:', component.isLoggedIn);
// console.log('isAdmin:', component.isAdmin);
// console.log('Rendered HTML:', fixture.nativeElement.innerHTML);

//     expect(component.isLoggedIn).toBe(true);
//     expect(component.isAdmin).toBe(true);
//     expect(fixture.nativeElement.textContent).toContain('Admin Panel');
//     expect(fixture.nativeElement.textContent).toContain('Logout');
//     expect(fixture.nativeElement.textContent).not.toContain('Register');
//   });

it('should display the Admin Panel link for Admin users', () => {
  authServiceMock.isAuthenticated.mockReturnValue(true);
  tokenServiceMock.getRole.mockReturnValue('Admin');

  fixture.destroy();

  fixture = TestBed.createComponent(Navbar);
  component = fixture.componentInstance;
  fixture.detectChanges();

  expect(component.isLoggedIn).toBe(true);
  expect(component.isAdmin).toBe(true);
  expect(fixture.nativeElement.textContent).toContain('Admin Panel');
  expect(fixture.nativeElement.textContent).toContain('Logout');
  expect(fixture.nativeElement.textContent).not.toContain('Register');
});
});