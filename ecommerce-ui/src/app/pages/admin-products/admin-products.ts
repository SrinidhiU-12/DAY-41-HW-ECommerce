
// import { Component, OnInit, inject } from '@angular/core';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { Product } from '../../models/product.model';
import { Category } from '../../models/category.model';

@Component({
  selector: 'app-admin-products',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin-products.html',
  styleUrl: './admin-products.css'
})
export class AdminProducts implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  products: Product[] = [];
  categories: Category[] = [];

  productName = '';
  description = '';
  price: number | null = null;
  categoryId: number | null = null;
  isActive = true;

  editingProductId: number | null = null;

  errorMessage = '';
  successMessage = '';
  isLoading = false;
  productLoadError = '';

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
    this.isLoading = true;
      this.productLoadError = '';


    this.productService.getProducts().subscribe({
      // next: (data) => {
      //   this.products = data;
      //   this.isLoading = false;
      // },
//       next: (data) => {
//   console.log('Admin Products loaded:', data.length);
//   this.products = data;
//   this.isLoading = false;
// },
next: (data) => {
  this.products = data;
  this.isLoading = false;
  this.cdr.detectChanges();
},
      // error: () => {
      //   this.errorMessage = 'Unable to load products.';
      //   this.isLoading = false;
      // }
//       error: () => {
//   this.errorMessage = 'Unable to load products.';
//   this.isLoading = false;
//   this.cdr.detectChanges();
// }

error: () => {
  this.productLoadError = 'Unable to load products.';
  this.errorMessage = 'Unable to load products.';
  this.isLoading = false;
  this.cdr.detectChanges();
}
    });
  }

  loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Unable to load categories.';
        this.cdr.detectChanges();
      }
    });
  }

  saveProduct(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.productName.trim() || !this.description.trim()) {
      this.errorMessage = 'Product name and description are required.';
      return;
    }

    if (!this.price || this.price <= 0) {
      this.errorMessage = 'Enter a valid price greater than zero.';
      return;
    }

    if (!this.categoryId) {
      this.errorMessage = 'Please select a category.';
      return;
    }

    const productData = {
      productName: this.productName.trim(),
      description: this.description.trim(),
      price: this.price,
      categoryId: this.categoryId,
      isActive: this.isActive
    };

    const request = this.editingProductId === null
      ? this.productService.createProduct({
          productName: productData.productName,
          description: productData.description,
          price: productData.price,
          categoryId: productData.categoryId
        })
      : this.productService.updateProduct(
          this.editingProductId,
          productData
        );

    request.subscribe({
      next: () => {
        this.successMessage = this.editingProductId === null
          ? 'Product added successfully.'
          : 'Product updated successfully.';

        this.resetForm();
        this.loadProducts();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to save product.';
        this.cdr.detectChanges();
      }
    });
  }

  editProduct(product: Product): void {
    this.editingProductId = product.productId;
    this.productName = product.productName;
    this.description = product.description;
    this.price = product.price;
    this.categoryId = product.categoryId;
    this.isActive = product.isActive;

    this.errorMessage = '';
    this.successMessage = '';
    this.cdr.detectChanges();
  }

  deleteProduct(id: number): void {
    const confirmed = confirm('Are you sure you want to delete this product?');

    if (!confirmed) return;

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully.';
        this.loadProducts();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to delete product.';
      }
    });
  }

  resetForm(): void {
    this.productName = '';
    this.description = '';
    this.price = null;
    this.categoryId = null;
    this.isActive = true;
    this.editingProductId = null;
  }
}
