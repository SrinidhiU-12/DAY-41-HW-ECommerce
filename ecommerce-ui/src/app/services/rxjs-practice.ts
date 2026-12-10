
import { Injectable } from '@angular/core';
import { from, mergeMap, of, delay } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class RxjsPractice {

  // Practice mergeMap with multiple product IDs
  getProductDetails() {
    const productIds = [1, 2, 3];

    return from(productIds).pipe(
      mergeMap(productId =>
        of({
          productId,
          productName: `Product ${productId}`
        }).pipe(
          delay(1000)
        )
      )
    );
  }
}
