
import {
  Component,
  inject,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { ProductService } from '../../services/product';
import { ProductCard } from '../../components/product-card/product-card';
import { Product } from '../../models/product.model';
import { CategoryService } from '../../services/category';
import { Category } from '../../models/category.model';
import { CartService } from '../../services/cart';


@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule, ProductCard],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {

  storeName = 'Welcome to NexaMart!';
  welcomeMessage = 'Discover amazing products at great prices.';
  buttonText = 'Explore Collection';
  isDisabled = false;

  customerName = '';
  customerEmail = '';
  welcomeSuccess = '';

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);
  private cartService = inject(CartService);

  products: Product[] = [];
  categories: Category[] = [];

  isLoading = true;
  errorMessage = '';
  categoryError = '';
  categoriesLoading = true;
  selectedCategoryId: number | null = null;


get filteredProducts(): Product[] {
  if (this.selectedCategoryId === null) {
    return this.products;
  }

  return this.products.filter(
    product => product.categoryId === this.selectedCategoryId
  );
}
selectCategory(categoryId: number | null): void {
  this.selectedCategoryId = categoryId;
}

loadProducts(): void {
  this.isLoading = true;
  this.errorMessage = '';

  this.productService.getProducts().subscribe({
    next: (data) => {
      this.products = data.filter(product => product.isActive);
      this.isLoading = false;
      console.log('Products loaded:', this.products);
      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Error fetching products:', error);
      this.errorMessage =
        'Unable to load products. Please try again later.';
      this.isLoading = false;
      this.cdr.detectChanges();
    }
  });
}
  ngOnInit(): void {

    // Fetch Products
    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products = data.filter(product => product.isActive);
        this.isLoading = false;

        console.log('Products loaded:', this.products);

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error fetching products:', error);

        this.errorMessage =
          'Unable to load products. Please try again later.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });

    // Fetch Categories
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data.filter(category => category.isActive);
        this.categoriesLoading = false;

        console.log('Categories loaded:', this.categories);
        console.log('Category count:', this.categories.length);

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error fetching categories:', error);

        this.categoryError = 'Unable to load categories.';
        this.categoriesLoading = false;
        this.cdr.detectChanges();
      }
    });


  }


getProductImage(productName: string): string {
  const images: Record<string, string> = {
    // Electronics
    'Wireless Headphones':
      'https://images.unsplash.com/photo-1505740106531-4243f3831c78?auto=format&fit=crop&w=900&q=85',
    'Smart Watch':
      'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85',
    'Digital Camera':
      'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85',

    // Fashion
    'Running Sneakers':
      'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85',
    'Casual Cotton T-Shirt':
      'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85',
    'Classic Denim Jeans':
      'https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=900&q=85',

    // Home & Living
    'Modern Table Lamp':
      'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=85',
    'Ceramic Dinner Set':
      'https://images.unsplash.com/photo-1490312278390-ab64016e0aa9?auto=format&fit=crop&w=900&q=85',
    'Decorative Wall Clock':
      'https://images.unsplash.com/photo-1563861826100-9cb868fdbe1c?auto=format&fit=crop&w=900&q=85',

    // Accessories
    'Travel Backpack':
      'https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85',
    'Leather Wallet':
      'https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85',
    'Classic Sunglasses':
      'https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85',

    // Appliances
    'Electric Blender':
      'https://images.unsplash.com/photo-1570222094114-d054a817e56b?auto=format&fit=crop&w=900&q=85',
    'Electric Kettle':
    'https://fastshopbr.vtexassets.com/arquivos/ids/296542/17237510673909.jpg?v=638604771471600000',
  'Air Fryer':
  'https://static.wixstatic.com/media/0583c7_80a9ab9a3dcd44a2a462253b5a883342~mv2.png/v1/fill/w_980%2Ch_992%2Cal_c%2Cq_90%2Cusm_0.66_1.00_0.01%2Cenc_avif%2Cquality_auto/0583c7_80a9ab9a3dcd44a2a462253b5a883342~mv2.png',

  // Sports & Fitness
'Yoga Mat':
  'https://images.unsplash.com/photo-1592432678016-e910b452f9a2?auto=format&fit=crop&w=900&q=85',
'Dumbbell Set':
  'https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?auto=format&fit=crop&w=900&q=85',

// Beauty & Personal Care
'Face Wash':
  'https://images.unsplash.com/photo-1608248543803-ba4f8c70ae0b?auto=format&fit=crop&w=900&q=85',
'Hair Dryer':
  'https://images.unsplash.com/photo-1522338140262-f46f5913618a?auto=format&fit=crop&w=900&q=85',

// Toys & Games
'Chess Board':
  'https://images.unsplash.com/photo-1586165368502-1bad197a6461?auto=format&fit=crop&w=900&q=85',
'Building Blocks Set':
  'https://images.unsplash.com/photo-1599623560574-39d485900c95?auto=format&fit=crop&w=900&q=85',

// Stationery & Office
'Premium Notebook':
  'https://images.unsplash.com/photo-1531346878377-a5be20888e57?auto=format&fit=crop&w=900&q=85',
'Desk Organizer':
  'https://images.unsplash.com/photo-1498050108023-c5249f4df085?auto=format&fit=crop&w=900&q=85',


    // Books & Programming
    'Programming in C':
      'https://images.unsplash.com/photo-1515879218367-8466d910aaa4?auto=format&fit=crop&w=900&q=85',
    'Advanced C# Programming':
      'https://images.unsplash.com/photo-1532012197267-da84d127e765?auto=format&fit=crop&w=900&q=85',
    'Clean Code':
      'https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=900&q=85',
// Additional Electronics
'Wireless Mouse':
  'https://images.unsplash.com/photo-1527814050087-3793815479db?auto=format&fit=crop&w=900&q=85',

'Portable SSD':
  'https://images.unsplash.com/photo-1756142752564-586c77618757?auto=format&fit=crop&w=900&q=85',

// Additional Fashion
'Polo T-Shirt':
  'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85',

// Additional Home & Living
'Decorative Floor Vase':
  'https://images.unsplash.com/photo-1578500494198-246f612d3b3d?auto=format&fit=crop&w=900&q=85',

// Additional Accessories
'Leather Card Holder':
  'https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85',

// Additional Appliances
'Sandwich Maker':
  'https://images.unsplash.com/photo-1528735602780-2552fd46c7af?auto=format&fit=crop&w=900&q=85',

'Hand Mixer':
  'https://images.unsplash.com/photo-1570222094114-d054a817e56b?auto=format&fit=crop&w=900&q=85',

// Additional Books
'The C Programming Language':
  'https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&w=900&q=85'

  };

return images[productName.trim()] ??
  'https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=900&q=85';}

  shopNow(): void {
    document.getElementById('featured-products')?.scrollIntoView({
      behavior: 'smooth'
    });
  }

handleAddToCart(productId: number): void {
  this.cartService.addItem(productId, 1).subscribe({
    next: (cart) => {
      console.log('PRODUCT ADDED TO CART:', cart);
      alert('Product added to cart successfully!');
    },
    error: (error: unknown) => {
      console.error('ADD TO CART API ERROR:', error);

      const message = error instanceof Object && 'status' in error
        && error.status === 401
        ? 'Please log in to add products to your cart.'
        : 'Unable to add product to cart. Please try again.';

      alert(message);
    }
  });
}

  onWelcomeSubmit(isValid: boolean | null): void {
    if (!isValid) {
      this.welcomeSuccess = '';
      return;
    }

    this.welcomeSuccess =
      `Hello ${this.customerName}! Welcome to NexaMart.`;
  }
}
