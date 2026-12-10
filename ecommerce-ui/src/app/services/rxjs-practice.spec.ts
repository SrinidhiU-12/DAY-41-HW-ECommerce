
import { TestBed } from '@angular/core/testing';
import { RxjsPractice } from './rxjs-practice';
import { firstValueFrom, toArray } from 'rxjs';

describe('RxjsPractice', () => {
  let service: RxjsPractice;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RxjsPractice);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return all products using mergeMap', async () => {
    const products = await firstValueFrom(
      service.getProductDetails().pipe(toArray())
    );

    expect(products.length).toBe(3);
    expect(products[0].productId).toBe(1);
    expect(products[1].productId).toBe(2);
    expect(products[2].productId).toBe(3);
  });
});
