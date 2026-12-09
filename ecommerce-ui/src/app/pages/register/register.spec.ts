
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { Register } from './register';
import { AuthService } from '../../services/auth';

describe('Register', () => {
  let authService: {
    register: ReturnType<typeof vi.fn>;
  };

  let router: Router;

  beforeEach(async () => {
    authService = {
      register: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authService }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate');
  });

  it('should create the component', () => {
    const fixture = TestBed.createComponent(Register);

    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should have an invalid form initially', () => {
    const fixture = TestBed.createComponent(Register);

    expect(fixture.componentInstance.registerForm.invalid).toBe(true);
  });

  it('should require all registration fields', () => {
    const fixture = TestBed.createComponent(Register);
    const form = fixture.componentInstance.registerForm;

    expect(form.controls.name.hasError('required')).toBe(true);
    expect(form.controls.email.hasError('required')).toBe(true);
    expect(form.controls.password.hasError('required')).toBe(true);
    expect(form.controls.confirmPassword.hasError('required')).toBe(true);
  });

  it('should reject an invalid email address', () => {
    const fixture = TestBed.createComponent(Register);
    const form = fixture.componentInstance.registerForm;

    form.controls.email.setValue('invalid-email');

    expect(form.controls.email.hasError('email')).toBe(true);
  });

  it('should reject passwords shorter than 8 characters', () => {
    const fixture = TestBed.createComponent(Register);
    const form = fixture.componentInstance.registerForm;

    form.controls.password.setValue('short');

    expect(form.controls.password.hasError('minlength')).toBe(true);
  });

  it('should reject passwords that do not match', () => {
    const fixture = TestBed.createComponent(Register);
    const form = fixture.componentInstance.registerForm;

    form.controls.password.setValue('Password@123');
    form.controls.confirmPassword.setValue('Different@123');

    expect(form.hasError('passwordMismatch')).toBe(true);
  });

  it('should accept matching passwords', () => {
    const fixture = TestBed.createComponent(Register);
    const form = fixture.componentInstance.registerForm;

    form.setValue({
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      password: 'Password@123',
      confirmPassword: 'Password@123'
    });

    expect(form.valid).toBe(true);
  });

  it('should not call register when the form is invalid', () => {
    const fixture = TestBed.createComponent(Register);

    fixture.componentInstance.onSubmit();

    expect(authService.register).not.toHaveBeenCalled();
  });

  it('should register successfully and navigate to home', () => {
    authService.register.mockReturnValue(of({
      userId: 1,
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      role: 'Customer',
      token: 'test-token'
    }));

    const fixture = TestBed.createComponent(Register);
    const component = fixture.componentInstance;

    component.registerForm.setValue({
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      password: 'Password@123',
      confirmPassword: 'Password@123'
    });

    component.onSubmit();

    expect(authService.register).toHaveBeenCalledWith({
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      password: 'Password@123'
    });

    expect(router.navigate).toHaveBeenCalledWith(['/']);
    expect(component.isSubmitting).toBe(false);
  });

  it('should show an error when the email already exists', () => {
    authService.register.mockReturnValue(
      throwError(() => ({ status: 409 }))
    );

    const fixture = TestBed.createComponent(Register);
    const component = fixture.componentInstance;

    component.registerForm.setValue({
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      password: 'Password@123',
      confirmPassword: 'Password@123'
    });

    component.onSubmit();

    expect(component.errorMessage)
      .toBe('An account with this email already exists.');

    expect(component.isSubmitting).toBe(false);
  });

  it('should show a general error when registration fails', () => {
    authService.register.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    const fixture = TestBed.createComponent(Register);
    const component = fixture.componentInstance;

    component.registerForm.setValue({
      name: 'Test Customer',
      email: 'customer@nexamart.com',
      password: 'Password@123',
      confirmPassword: 'Password@123'
    });

    component.onSubmit();

    expect(component.errorMessage)
      .toBe('Registration failed. Please try again.');
  });
});
