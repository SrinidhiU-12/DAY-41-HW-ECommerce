
// import {
//   Component,
//   Input,
//   Output,
//   EventEmitter,
//   OnInit,
//   OnChanges,
//   OnDestroy,
//   AfterViewInit,
//   DoCheck,
//   AfterContentInit,
//   AfterContentChecked,
//   SimpleChanges
// } from '@angular/core';

// import { CurrencyPipe, DatePipe } from '@angular/common';


// @Component({
//   selector: 'app-product-card',
//   standalone: true,
// imports: [CurrencyPipe, DatePipe],  templateUrl: './product-card.html',
//   styleUrl: './product-card.css'
// })
// export class ProductCard implements
//   OnInit,
//   OnChanges,
//   DoCheck,
//   AfterViewInit,
//   AfterContentInit,
//   AfterContentChecked,
//   OnDestroy {

//   @Input() productName = '';
//   @Input() productPrice = 0;
//   @Input() productCategory = '';
//   @Input() productDescription = '';
//   @Input() productImage = '';

//   @Output() addToCart = new EventEmitter<string>();

//   ngOnChanges(changes: SimpleChanges): void {
//     console.log('Product input values changed:', changes);
//   }

//   ngOnInit(): void {
//     console.log('ProductCard initialized:', this.productName);
//   }

//   ngDoCheck(): void {
//     // Runs during Angular change detection.
//   }

//   ngAfterContentInit(): void {
//     console.log('Projected content initialized:', this.productName);
//   }

//   ngAfterContentChecked(): void {
//     // Runs whenever Angular checks projected content.
//   }

//   ngAfterViewInit(): void {
//     console.log('ProductCard view initialized:', this.productName);
//   }

//   ngOnDestroy(): void {
//     console.log('ProductCard destroyed:', this.productName);
//   }

//   onAddToCart(): void {
//     this.addToCart.emit(this.productName);
//   }
// }




import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnChanges,
  OnDestroy,
  AfterViewInit,
  DoCheck,
  AfterContentInit,
  AfterContentChecked,
  SimpleChanges,
  inject
} from '@angular/core';

import { CurrencyPipe, DatePipe } from '@angular/common';
import { WishlistService } from '../../services/wishlist';
import { RouterLink } from '@angular/router';


@Component({
  selector: 'app-product-card',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './product-card.html',
  styleUrl: './product-card.css'
})
export class ProductCard implements
  OnInit,
  OnChanges,
  DoCheck,
  AfterViewInit,
  AfterContentInit,
  AfterContentChecked,
  OnDestroy {

  private readonly wishlistService = inject(WishlistService);

  // Product inputs
  @Input() productId = 0;
  @Input() productName = '';
  @Input() productPrice = 0;
  @Input() productCategory = '';
  @Input() productDescription = '';
  @Input() productImage = '';

  // Wishlist state
  @Input() isWishlisted = false;

  // Events
@Output() addToCart = new EventEmitter<number>();

  @Output() wishlistChanged = new EventEmitter<{
    productId: number;
    isWishlisted: boolean;
  }>();

  isWishlistLoading = false;

  // Lifecycle hooks
  ngOnChanges(changes: SimpleChanges): void {
    console.log('Product input values changed:', changes);
  }

  ngOnInit(): void {
    console.log('ProductCard initialized:', this.productName);
  }

  ngDoCheck(): void {
    // Runs during Angular change detection.
  }

  ngAfterContentInit(): void {
    console.log('Projected content initialized:', this.productName);
  }

  ngAfterContentChecked(): void {
    // Runs whenever Angular checks projected content.
  }

  ngAfterViewInit(): void {
    console.log('ProductCard view initialized:', this.productName);
  }

  ngOnDestroy(): void {
    console.log('ProductCard destroyed:', this.productName);
  }

  // Add to Cart
onAddToCart(): void {
  this.addToCart.emit(this.productId);
}

  // Toggle Wishlist
  toggleWishlist(): void {
    if (this.isWishlistLoading || !this.productId) {
      return;
    }

    this.isWishlistLoading = true;

    if (this.isWishlisted) {
      this.wishlistService
        .removeFromWishlist(this.productId)
        .subscribe({
          next: () => {
            this.updateWishlistState(false);
          },
          error: (error: unknown) => {
            console.error('Unable to remove from wishlist:', error);
            this.isWishlistLoading = false;
          }
        });

    } else {
      this.wishlistService
        .addToWishlist(this.productId)
        .subscribe({
          next: () => {
            this.updateWishlistState(true);
          },
          error: (error: unknown) => {
            console.error('Unable to add to wishlist:', error);
            this.isWishlistLoading = false;
          }
        });
    }
  }

  // Update Wishlist State
  private updateWishlistState(isWishlisted: boolean): void {
    this.isWishlisted = isWishlisted;

    this.wishlistChanged.emit({
      productId: this.productId,
      isWishlisted: isWishlisted
    });

    this.isWishlistLoading = false;
  }
}
