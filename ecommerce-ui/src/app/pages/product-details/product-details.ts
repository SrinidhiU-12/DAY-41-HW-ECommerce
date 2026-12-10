import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';

import { ProductService } from '../../services/product';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [AsyncPipe, CurrencyPipe, RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css',
})
export class ProductDetails {
  private readonly route = inject(ActivatedRoute);
  private readonly productService = inject(ProductService);

  errorMessage = '';

  product$ = this.route.paramMap.pipe(
    map(params => Number(params.get('id'))),
    switchMap(id => {
      if (!Number.isInteger(id) || id <= 0) {
        this.errorMessage = 'Invalid product ID.';
        return of(null);
      }

      this.errorMessage = '';

      return this.productService.getProductById(id).pipe(
        catchError(error => {
          console.error('PRODUCT DETAILS API ERROR:', error);
          this.errorMessage = 'Unable to load product details.';
          return of(null);
        })
      );
    })
  );
}