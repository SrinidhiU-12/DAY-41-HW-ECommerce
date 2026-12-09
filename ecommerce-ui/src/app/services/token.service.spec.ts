
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TokenService } from './token.service';

describe('TokenService', () => {
  let service: TokenService;

  const createToken = (claims: object): string => {
    const payload = btoa(JSON.stringify(claims))
      .replace(/=/g, '')
      .replace(/\+/g, '-')
      .replace(/\//g, '_');

    return `header.${payload}.signature`;
  };

  beforeEach(() => {
    localStorage.clear();
    service = new TokenService();
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should save a token', () => {
    service.saveToken('test-token');

    expect(service.getToken()).toBe('test-token');
  });

  it('should return null when no token exists', () => {
    expect(service.getToken()).toBeNull();
  });

  it('should remove the saved token', () => {
    service.saveToken('test-token');

    service.removeToken();

    expect(service.getToken()).toBeNull();
  });

  it('should return true when logged in', () => {
    service.saveToken('test-token');

    expect(service.isLoggedIn()).toBe(true);
  });

  it('should return false when logged out', () => {
    expect(service.isLoggedIn()).toBe(false);
  });

  it('should extract the Admin role from a token', () => {
    service.saveToken(createToken({ role: 'Admin' }));

    expect(service.getRole()).toBe('Admin');
  });

  it('should extract the Customer role from a token', () => {
    service.saveToken(createToken({ role: 'Customer' }));

    expect(service.getRole()).toBe('Customer');
  });

  it('should support the full role claim URI', () => {
    service.saveToken(createToken({
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role':
        'Admin'
    }));

    expect(service.getRole()).toBe('Admin');
  });

  it('should return null when no token exists', () => {
    expect(service.getRole()).toBeNull();
  });

  it('should return null for a malformed token', () => {
    service.saveToken('invalid-token');

    expect(service.getRole()).toBeNull();
  });
});
