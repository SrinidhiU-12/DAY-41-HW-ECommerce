
// import {
//   Component,
//   OnInit,
//   inject,
//   ChangeDetectorRef
// } from '@angular/core';

// import { ProductService } from '../../services/product';
// import { CategoryService } from '../../services/category';
// import { Product } from '../../models/product.model';
// import { Category } from '../../models/category.model';
// import { RouterLink } from '@angular/router';

// @Component({
//   selector: 'app-admin-dashboard',
//   standalone: true,
// imports: [RouterLink],
//   templateUrl: './admin-dashboard.html',
//   styleUrl: './admin-dashboard.css'
// })
// export class AdminDashboard implements OnInit {

//   private productService = inject(ProductService);
//   private categoryService = inject(CategoryService);
//   private cdr = inject(ChangeDetectorRef);

//   totalProducts = 0;
//   activeProducts = 0;
//   inactiveProducts = 0;
//   totalCategories = 0;

//   isLoading = true;
//   errorMessage = '';

//   ngOnInit(): void {
//     this.loadDashboardData();
//   }

//   loadDashboardData(): void {
//     this.isLoading = true;
//     this.errorMessage = '';

//     this.productService.getProducts().subscribe({
//       next: (products: Product[]) => {
//         this.totalProducts = products.length;
//         this.activeProducts = products.filter(p => p.isActive).length;
//         this.inactiveProducts = products.filter(p => !p.isActive).length;

//         this.isLoading = false;
//         this.cdr.detectChanges();
//       },
//       error: () => {
//         this.errorMessage = 'Unable to load product statistics.';
//         this.isLoading = false;
//         this.cdr.detectChanges();
//       }
//     });

//     this.categoryService.getCategories().subscribe({
//       next: (categories: Category[]) => {
//         this.totalCategories = categories.length;
//         this.cdr.detectChanges();
//       },
//       error: () => {
//         this.errorMessage = 'Unable to load category statistics.';
//         this.cdr.detectChanges();
//       }
//     });
//   }
// }   




import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { DashboardService } from '../../services/dashboard';

import { Product } from '../../models/product.model';
import { Category } from '../../models/category.model';
import { Dashboard } from '../../models/dashboard';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [RouterLink, DecimalPipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {

  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly dashboardService = inject(DashboardService);

  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  dashboard = signal<Dashboard | null>(null);

  totalProducts = computed(() => this.products().length);

  activeProducts = computed(
    () => this.products().filter(product => product.isActive).length
  );

  inactiveProducts = computed(
    () => this.products().filter(product => !product.isActive).length
  );

  totalCategories = computed(() => this.categories().length);

  isLoading = signal(true);
  errorMessage = signal('');

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    forkJoin({
      products: this.productService.getProducts().pipe(
        catchError(() => {
          this.errorMessage.set('Unable to load product statistics.');
          return of(null);
        })
      ),

      categories: this.categoryService.getCategories().pipe(
        catchError(() => {
          this.errorMessage.set(
            this.errorMessage()
              ? this.errorMessage() + ' Unable to load category statistics.'
              : 'Unable to load category statistics.'
          );
          return of(null);
        })
      ),

      dashboard: this.dashboardService.getDashboard().pipe(
        catchError(() => {
          this.errorMessage.set(
            this.errorMessage()
              ? this.errorMessage() + ' Unable to load sales statistics.'
              : 'Unable to load sales statistics.'
          );
          return of(null);
        })
      )
    }).subscribe({
      next: result => {
        if (result.products) {
          this.products.set(result.products);
        }

        if (result.categories) {
          this.categories.set(result.categories);
        }

        if (result.dashboard) {
          this.dashboard.set(result.dashboard);
        }

        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load dashboard data.');
        this.isLoading.set(false);
      }
    });
  }
}

