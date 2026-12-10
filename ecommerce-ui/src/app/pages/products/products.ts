// // // import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
// // // import { ProductService } from '../../services/product';
// // // import { Product } from '../../models/product.model';
// // // import { ProductCard } from '../../components/product-card/product-card';

// // // @Component({
// // //   selector: 'app-products',
// // //   standalone: true,
// // //   imports: [ProductCard],
// // //   templateUrl: './products.html',
// // //   styleUrl: './products.css'
// // // })
// // // export class Products implements OnInit {

// // //   private readonly productService = inject(ProductService);
// // //   private readonly cdr = inject(ChangeDetectorRef);
// // //   products: Product[] = [];
// // //   isLoading = true;
// // //   errorMessage = '';

// // //   ngOnInit(): void {
// // //       console.log('Products component initialized!');

// // //     this.loadProducts();
// // //   }

// // //   loadProducts(): void {
// // //   console.log('Calling Product API...');

// // //   this.productService.getProducts().subscribe({
// // //     next: (response) => {
// // //       console.log('API SUCCESS:', response);
// // //       console.log('First Product Image URL:', response[0]?.imageUrl);
// // //       this.products = response;
// // //       this.isLoading = false;

// // //       this.cdr.markForCheck();

// // //     },
// // //     error: (error) => {
// // //       console.error('API ERROR:', error);

// // //       this.errorMessage = 'Unable to load products. Please try again later.';
// // //       this.isLoading = false;

// // //       this.cdr.markForCheck();

// // //     },
// // //     complete: () => {
// // //       console.log('API request completed.');
// // //     }
// // //   });
// // // }
// // // } 


// // import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
// // import { ProductService } from '../../services/product';
// // import { CategoryService } from '../../services/category';
// // import { Product } from '../../models/product.model';
// // import { Category } from '../../models/category.model';
// // import { ProductCard } from '../../components/product-card/product-card';

// // type SortOption = 'default' | 'priceLowToHigh' | 'priceHighToLow' | 'newest';

// // @Component({
// //   selector: 'app-products',
// //   standalone: true,
// //   imports: [ProductCard],
// //   templateUrl: './products.html',
// //   styleUrl: './products.css'
// // })
// // export class Products implements OnInit {

// //   private readonly productService = inject(ProductService);
// //   private readonly categoryService = inject(CategoryService);
// //   private readonly cdr = inject(ChangeDetectorRef);

// //   products: Product[] = [];
// //   categories: Category[] = [];

// //   isLoading = true;
// //   errorMessage = '';

// //   selectedCategoryId: number | null = null;
// //   searchTerm = '';
// //   sortOption: SortOption = 'default';

// //     // Mobile sidebar
// //   isMobileFiltersOpen = false;

// //   toggleMobileFilters(): void {
// //     this.isMobileFiltersOpen = !this.isMobileFiltersOpen;
// //   }


// //   ngOnInit(): void {
// //     console.log('Products component initialized!');

// //     this.loadProducts();
// //     this.loadCategories();
// //   }

// //   loadProducts(): void {
// //     console.log('Calling Product API...');

// //     this.productService.getProducts().subscribe({
// //       next: (response) => {
// //         console.log('API SUCCESS:', response);
// //         console.log('First Product Image URL:', response[0]?.imageUrl);

// //         this.products = response;
// //         this.isLoading = false;

// //         this.cdr.markForCheck();
// //       },
// //       error: (error) => {
// //         console.error('API ERROR:', error);

// //         this.errorMessage = 'Unable to load products. Please try again later.';
// //         this.isLoading = false;

// //         this.cdr.markForCheck();
// //       },
// //       complete: () => {
// //         console.log('API request completed.');
// //       }
// //     });
// //   }

// //   loadCategories(): void {
// //     this.categoryService.getCategories().subscribe({
// //       next: (response) => {
// //         this.categories = response.filter(category => category.isActive);
// //         this.cdr.markForCheck();
// //       },
// //       error: (error) => {
// //         console.error('CATEGORY API ERROR:', error);
// //       }
// //     });
// //   }

// //   get filteredProducts(): Product[] {
// //     let result = [...this.products];

// //     // Category filtering
// //     if (this.selectedCategoryId !== null) {
// //       result = result.filter(
// //         product => product.categoryId === this.selectedCategoryId
// //       );
// //     }

// //     // Product name search
// //     const search = this.searchTerm.trim().toLowerCase();

// //     if (search) {
// //       result = result.filter(product =>
// //         product.productName.toLowerCase().includes(search)
// //       );
// //     }
    
// //     // Product sorting
// //     switch (this.sortOption) {
// //       case 'priceLowToHigh':
// //         result.sort((a, b) => a.price - b.price);
// //         break;

// //       case 'priceHighToLow':
// //         result.sort((a, b) => b.price - a.price);
// //         break;

// //       case 'newest':
// //         result.sort(
// //           (a, b) =>
// //             new Date(b.createdAt).getTime() -
// //             new Date(a.createdAt).getTime()
// //         );
// //         break;
// //     }

// //     return result;
// //   }

// //   selectCategory(categoryId: number | null): void {
// //   this.selectedCategoryId = categoryId;
// //   this.isMobileFiltersOpen = false;
// // }
// //   onSearchChange(event: Event): void {
// //     const input = event.target as HTMLInputElement;
// //     this.searchTerm = input.value;
// //   }

// //   onSortChange(event: Event): void {
// //     const select = event.target as HTMLSelectElement;
// //     this.sortOption = select.value as SortOption;
// //   }

// // resetFilters(): void {
// //   this.selectedCategoryId = null;
// //   this.searchTerm = '';
// //   this.sortOption = 'default';
// //   this.isMobileFiltersOpen = false;
// // }
// // }   



// import {
//   Component,
//   OnInit,
//   inject,
//   ChangeDetectorRef
// } from '@angular/core';

// import { ProductService } from '../../services/product';
// import { CategoryService } from '../../services/category';
// import { WishlistService } from '../../services/wishlist';
// import { TokenService } from '../../services/token.service';

// import { Product } from '../../models/product.model';
// import { Category } from '../../models/category.model';
// import { WishlistItem } from '../../models/wishlist';

// import { ProductCard } from '../../components/product-card/product-card';

// type SortOption =
//   | 'default'
//   | 'priceLowToHigh'
//   | 'priceHighToLow'
//   | 'newest';
//   minPrice: number | null = null;
// maxPrice: number | null = null;

// currentPage = 1;
// pageSize = 10;
// totalCount = 0;
// totalPages = 0;

// @Component({
//   selector: 'app-products',
//   standalone: true,
//   imports: [ProductCard],
//   templateUrl: './products.html',
//   styleUrl: './products.css'
// })
// export class Products implements OnInit {

//   private readonly productService = inject(ProductService);
//   private readonly categoryService = inject(CategoryService);
//   private readonly wishlistService = inject(WishlistService);
//   private readonly tokenService = inject(TokenService);
//   private readonly cdr = inject(ChangeDetectorRef);

//   products: Product[] = [];
//   categories: Category[] = [];

//   // Wishlist product IDs
//   wishlistProductIds = new Set<number>();

//   isLoading = true;
//   errorMessage = '';

//   selectedCategoryId: number | null = null;
//   searchTerm = '';
//   sortOption: SortOption = 'default';

//   // Mobile sidebar
//   isMobileFiltersOpen = false;

//   ngOnInit(): void {
//     console.log('Products component initialized!');

//     this.loadProducts();
//     this.loadCategories();

//     if (this.tokenService.isLoggedIn()) {
//       this.loadWishlist();
//     }
//   }

//   // Load Products
//   // loadProducts(): void {
//   //   this.productService.getProducts().subscribe({
//   //     next: (response) => {
//   //       this.products = response;
//   //       this.isLoading = false;
//   //       this.cdr.markForCheck();
//   //     },
//   //     error: (error: unknown) => {
//   //       console.error('PRODUCT API ERROR:', error);
//   //       this.errorMessage =
//   //         'Unable to load products. Please try again later.';
//   //       this.isLoading = false;
//   //       this.cdr.markForCheck();
//   //     }
//   //   });
//   // }
//   loadProducts(): void {
//   this.isLoading = true;
//   this.errorMessage = '';

//   const sortBy: Record<SortOption, string | undefined> = {
//     default: undefined,
//     priceLowToHigh: 'price-low-to-high',
//     priceHighToLow: 'price-high-to-low',
//     newest: 'newest-first'
//   };

//   this.productService.getCatalog(
//     this.searchTerm.trim() || undefined,
//     this.selectedCategoryId ?? undefined,
//     this.minPrice ?? undefined,
//     this.maxPrice ?? undefined,
//     sortBy[this.sortOption],
//     this.currentPage,
//     this.pageSize
//   ).subscribe({
//     next: (response) => {
//       this.products = response.items;
//       this.currentPage = response.pageNumber;
//       this.pageSize = response.pageSize;
//       this.totalCount = response.totalCount;
//       this.totalPages = response.totalPages;

//       this.isLoading = false;
//       this.cdr.markForCheck();
//     },
//     error: (error: unknown) => {
//       console.error('PRODUCT CATALOG API ERROR:', error);

//       this.errorMessage =
//         'Unable to load products. Please try again later.';

//       this.isLoading = false;
//       this.cdr.markForCheck();
//     }
//   });
// }

//   // Load Categories
//   loadCategories(): void {
//     this.categoryService.getCategories().subscribe({
//       next: (response) => {
//         this.categories = response.filter(
//           category => category.isActive
//         );
//         this.cdr.markForCheck();
//       },
//       error: (error: unknown) => {
//         console.error('CATEGORY API ERROR:', error);
//       }
//     });
//   }

//   // Load Customer Wishlist
//   loadWishlist(): void {
//     this.wishlistService.getWishlist().subscribe({
//       next: (items: WishlistItem[]) => {
//         this.wishlistProductIds = new Set(
//           items.map(item => item.productId)
//         );

//         this.cdr.markForCheck();
//       },
//       error: (error: unknown) => {
//         console.error('WISHLIST API ERROR:', error);
//       }
//     });
//   }

//   // Handle Wishlist Changes from ProductCard
//   onWishlistChanged(event: {
//     productId: number;
//     isWishlisted: boolean;
//   }): void {

//     const updatedIds = new Set(this.wishlistProductIds);

//     if (event.isWishlisted) {
//       updatedIds.add(event.productId);
//     } else {
//       updatedIds.delete(event.productId);
//     }

//     this.wishlistProductIds = updatedIds;

//     this.cdr.markForCheck();
//   }

//   // Filter and Sort Products
//   get filteredProducts(): Product[] {
//     let result = [...this.products];

//     if (this.selectedCategoryId !== null) {
//       result = result.filter(
//         product => product.categoryId === this.selectedCategoryId
//       );
//     }

//     const search = this.searchTerm.trim().toLowerCase();

//     if (search) {
//       result = result.filter(product =>
//         product.productName.toLowerCase().includes(search)
//       );
//     }

//     switch (this.sortOption) {
//       case 'priceLowToHigh':
//         result.sort((a, b) => a.price - b.price);
//         break;

//       case 'priceHighToLow':
//         result.sort((a, b) => b.price - a.price);
//         break;

//       case 'newest':
//         result.sort(
//           (a, b) =>
//             new Date(b.createdAt).getTime() -
//             new Date(a.createdAt).getTime()
//         );
//         break;
//     }

//     return result;
//   }

//   // Category Filter
//   selectCategory(categoryId: number | null): void {
//     this.selectedCategoryId = categoryId;
//     this.isMobileFiltersOpen = false;
//   }

//   // Search
//   onSearchChange(event: Event): void {
//     const input = event.target as HTMLInputElement;
//     this.searchTerm = input.value;
//   }

//   // Sorting
//   onSortChange(event: Event): void {
//     const select = event.target as HTMLSelectElement;
//     this.sortOption = select.value as SortOption;
//   }

//   // Reset Filters
//   resetFilters(): void {
//     this.selectedCategoryId = null;
//     this.searchTerm = '';
//     this.sortOption = 'default';
//     this.isMobileFiltersOpen = false;
//   }

//   // Mobile Filter Toggle
//   toggleMobileFilters(): void {
//     this.isMobileFiltersOpen = !this.isMobileFiltersOpen;
//   }
// }




import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { WishlistService } from '../../services/wishlist';
import { TokenService } from '../../services/token.service';

import { Product } from '../../models/product.model';
import { Category } from '../../models/category.model';
import { WishlistItem } from '../../models/wishlist';

import { ProductCard } from '../../components/product-card/product-card';
import { CartService } from '../../services/cart';

type SortOption =
  | 'default'
  | 'priceLowToHigh'
  | 'priceHighToLow'
  | 'newest';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [ProductCard],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly wishlistService = inject(WishlistService);
  private readonly tokenService = inject(TokenService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly cartService = inject(CartService);

  products: Product[] = [];
  categories: Category[] = [];

  // Wishlist product IDs
  wishlistProductIds = new Set<number>();

  isLoading = true;
  errorMessage = '';

  // Existing filters
  selectedCategoryId: number | null = null;
  searchTerm = '';
  sortOption: SortOption = 'default';

  // Price filters
  minPrice: number | null = null;
  maxPrice: number | null = null;

  // Pagination
  currentPage = 1;
  pageSize = 10;
  totalCount = 0;
  totalPages = 0;

  // Mobile sidebar
  isMobileFiltersOpen = false;

  ngOnInit(): void {
    console.log('Products component initialized!');

    this.loadProducts();
    this.loadCategories();

    if (this.tokenService.isLoggedIn()) {
      this.loadWishlist();
    }
  }

  // Load Products from Backend Catalogue API
  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    const sortBy: Record<SortOption, string | undefined> = {
      default: undefined,
      priceLowToHigh: 'price-low-to-high',
      priceHighToLow: 'price-high-to-low',
      newest: 'newest-first'
    };

    this.productService.getCatalog(
      this.searchTerm.trim() || undefined,
      this.selectedCategoryId ?? undefined,
      this.minPrice ?? undefined,
      this.maxPrice ?? undefined,
      sortBy[this.sortOption],
      this.currentPage,
      this.pageSize
    ).subscribe({
      next: (response) => {
        this.products = response.items;
        this.currentPage = response.pageNumber;
        this.pageSize = response.pageSize;
        this.totalCount = response.totalCount;
        this.totalPages = response.totalPages;

        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        console.error('PRODUCT CATALOG API ERROR:', error);

        this.errorMessage =
          'Unable to load products. Please try again later.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  // Load Categories
  loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: (response) => {
        this.categories = response.filter(
          category => category.isActive
        );
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        console.error('CATEGORY API ERROR:', error);
      }
    });
  }

  // Load Customer Wishlist
  loadWishlist(): void {
    this.wishlistService.getWishlist().subscribe({
      next: (items: WishlistItem[]) => {
        this.wishlistProductIds = new Set(
          items.map(item => item.productId)
        );

        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        console.error('WISHLIST API ERROR:', error);
      }
    });
  }

  // Handle Wishlist Changes from ProductCard
  onWishlistChanged(event: {
    productId: number;
    isWishlisted: boolean;
  }): void {
    const updatedIds = new Set(this.wishlistProductIds);

    if (event.isWishlisted) {
      updatedIds.add(event.productId);
    } else {
      updatedIds.delete(event.productId);
    }

    this.wishlistProductIds = updatedIds;
    this.cdr.markForCheck();
  }

  // Display Products Returned by Backend
  get filteredProducts(): Product[] {
    return this.products;
  }

  // Category Filter
  selectCategory(categoryId: number | null): void {
    this.selectedCategoryId = categoryId;
    this.currentPage = 1;
    this.isMobileFiltersOpen = false;
    this.loadProducts();
  }

  // Search
  onSearchChange(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.searchTerm = input.value;
    this.currentPage = 1;
    this.loadProducts();
  }

  // Sorting
  onSortChange(event: Event): void {
    const select = event.target as HTMLSelectElement;

    this.sortOption = select.value as SortOption;
    this.currentPage = 1;
    this.loadProducts();
  }

  // Minimum Price Filter
  onMinPriceChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = input.value;

    this.minPrice = value === '' ? null : Number(value);
    this.currentPage = 1;
    this.loadProducts();
  }

  // Maximum Price Filter
  onMaxPriceChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = input.value;

    this.maxPrice = value === '' ? null : Number(value);
    this.currentPage = 1;
    this.loadProducts();
  }

  // Reset Filters
  resetFilters(): void {
    this.selectedCategoryId = null;
    this.searchTerm = '';
    this.sortOption = 'default';
    this.minPrice = null;
    this.maxPrice = null;
    this.currentPage = 1;
    this.isMobileFiltersOpen = false;

    this.loadProducts();
  }

  // Pagination
  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.currentPage = page;
    this.loadProducts();
  }

  // Mobile Filter Toggle
  toggleMobileFilters(): void {
    this.isMobileFiltersOpen = !this.isMobileFiltersOpen;
  } 

  // Add product to cart
addToCart(productId: number): void {
  this.cartService.addItem(productId, 1).subscribe({
    next: (cart) => {
      console.log('PRODUCT ADDED TO CART:', cart);
      this.cdr.markForCheck();
    },
    error: (error: unknown) => {
      console.error('ADD TO CART API ERROR:', error);
    }
  });
}
}


