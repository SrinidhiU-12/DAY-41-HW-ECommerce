// // import { TestBed } from '@angular/core/testing';
// import { TestBed } from '@angular/core/testing';
// import { provideRouter } from '@angular/router';
// import { Login } from './login';
// import { describe, it, expect, beforeEach } from 'vitest';

// describe('Login', () => {
//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [Login],
//       providers: [provideRouter([])]
//     }).compileComponents();
//   });

//   it('should create', () => {
//     const fixture = TestBed.createComponent(Login);
//     expect(fixture.componentInstance).toBeTruthy();
//   });
// });



import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { Login } from './login';
import { AuthService } from '../../services/auth';

describe('Login', () => {
  let authService: {
    login: ReturnType<typeof vi.fn>;
  };

  let router: Router;

  beforeEach(async () => {
    authService = {
      login: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authService }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate');
  });

  it('should create the component', () => {
    const fixture = TestBed.createComponent(Login);

    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should have an invalid form initially', () => {
    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    expect(component.loginForm.invalid).toBe(true);
  });

  it('should require email and password', () => {
    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    expect(component.loginForm.controls.email.hasError('required'))
      .toBe(true);

    expect(component.loginForm.controls.password.hasError('required'))
      .toBe(true);
  });

  it('should reject an invalid email address', () => {
    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    component.loginForm.controls.email.setValue('invalid-email');

    expect(component.loginForm.controls.email.hasError('email'))
      .toBe(true);
  });

  it('should not call login when the form is invalid', () => {
    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    component.onSubmit();

    expect(authService.login).not.toHaveBeenCalled();
  });

  it('should navigate Admin to the admin dashboard after login', () => {
    authService.login.mockReturnValue(of({
      userId: 1,
      name: 'Test Admin',
      email: 'admin@nexamart.com',
      role: 'Admin',
      token: 'test-token'
    }));

    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    component.loginForm.setValue({
      email: 'admin@nexamart.com',
      password: 'Admin@123'
    });

    component.onSubmit();

    expect(authService.login).toHaveBeenCalled();
    expect(router.navigate).toHaveBeenCalledWith(['/admin/dashboard']);
    expect(component.isSubmitting).toBe(false);
  });

  it('should navigate Customer to home after login', () => {
    authService.login.mockReturnValue(of({
      userId: 2,
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      role: 'Customer',
      token: 'test-token'
    }));

    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    component.loginForm.setValue({
      email: 'customer@nexamart.com',
      password: 'Customer@123'
    });

    component.onSubmit();

    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should show an error for invalid credentials', () => {
    authService.login.mockReturnValue(
      throwError(() => ({ status: 401 }))
    );

    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    component.loginForm.setValue({
      email: 'customer@nexamart.com',
      password: 'WrongPassword'
    });

    component.onSubmit();

    expect(component.errorMessage)
      .toBe('Invalid email or password.');

    expect(component.isSubmitting).toBe(false);
  });

  it('should show a general error when login fails unexpectedly', () => {
    authService.login.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    const fixture = TestBed.createComponent(Login);
    const component = fixture.componentInstance;

    component.loginForm.setValue({
      email: 'customer@nexamart.com',
      password: 'Customer@123'
    });

    component.onSubmit();

    expect(component.errorMessage)
      .toBe('Unable to login. Please try again.');
  });
});
