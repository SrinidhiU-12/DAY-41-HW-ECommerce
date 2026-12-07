
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { Product } from '../../models/product.model';
import { Category } from '../../models/category.model';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
imports: [RouterLink],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  totalProducts = 0;
  activeProducts = 0;
  inactiveProducts = 0;
  totalCategories = 0;

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getProducts().subscribe({
      next: (products: Product[]) => {
        this.totalProducts = products.length;
        this.activeProducts = products.filter(p => p.isActive).length;
        this.inactiveProducts = products.filter(p => !p.isActive).length;

        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Unable to load product statistics.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });

    this.categoryService.getCategories().subscribe({
      next: (categories: Category[]) => {
        this.totalCategories = categories.length;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Unable to load category statistics.';
        this.cdr.detectChanges();
      }
    });
  }
}
