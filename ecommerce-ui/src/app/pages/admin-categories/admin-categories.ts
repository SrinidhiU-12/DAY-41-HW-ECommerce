
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CategoryService } from '../../services/category';
import { Category } from '../../models/category.model';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin-categories.html',
  styleUrl: './admin-categories.css'
})
export class AdminCategories implements OnInit {

  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  categories: Category[] = [];

  categoryName = '';
  description = '';
  isActive = true;

  editingCategoryId: number | null = null;
  errorMessage = '';
  successMessage = '';
  isLoading = false;
  categoryLoadError = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading = true;
      this.categoryLoadError = '';


    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.isLoading = false;
              this.cdr.detectChanges();

      },
      error: () => {
              this.categoryLoadError = 'Unable to load categories.';

        this.errorMessage = 'Unable to load categories.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  saveCategory(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.categoryName.trim()) {
      this.errorMessage = 'Category name is required.';
      return;
    }

    const categoryData = {
      categoryName: this.categoryName.trim(),
      description: this.description.trim() || null,
      isActive: this.isActive
    };

    const request = this.editingCategoryId === null
      ? this.categoryService.createCategory({
          categoryName: categoryData.categoryName,
          description: categoryData.description
        })
      : this.categoryService.updateCategory(
          this.editingCategoryId,
          categoryData
        );

    request.subscribe({
      next: () => {
        this.successMessage = this.editingCategoryId === null
          ? 'Category added successfully.'
          : 'Category updated successfully.';

        this.resetForm();
        this.loadCategories();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to save category.';
      }
    });
  }

  editCategory(category: Category): void {
    this.editingCategoryId = category.categoryId;
    this.categoryName = category.categoryName;
    this.description = category.description ?? '';
    this.isActive = category.isActive;

    this.errorMessage = '';
    this.successMessage = '';
  }

  deleteCategory(id: number): void {
    const confirmed = confirm('Are you sure you want to delete this category?');

    if (!confirmed) return;

    this.categoryService.deleteCategory(id).subscribe({
      next: () => {
        this.successMessage = 'Category deleted successfully.';
        this.loadCategories();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to delete category.';
      }
    });
  }

  resetForm(): void {
    this.categoryName = '';
    this.description = '';
    this.isActive = true;
    this.editingCategoryId = null;
  }

}
