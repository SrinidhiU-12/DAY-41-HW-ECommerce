
// import { Component } from '@angular/core';
// import { FormsModule } from '@angular/forms';
// import { ProductCard } from '../../components/product-card/product-card';

// @Component({
//   selector: 'app-home',
//   standalone: true,
//   imports: [FormsModule, ProductCard],
//   templateUrl: './home.html',
//   styleUrl: './home.css'
// })
// export class Home {
//   storeName = 'Welcome to NexaMart!';
//   welcomeMessage = 'Discover amazing products at great prices.';
//   buttonText = 'Explore Collection';
//   isDisabled = false;

//   customerName = '';

//   products = [
//     {
//       name: 'Wireless Headphones',
//       price: 2499,
//       category: 'Audio & Technology',
//       description: 'Enjoy immersive sound and comfortable listening.',
//       imageUrl: 'https://images.unsplash.com/photo-1505740106531-4243f3831c78?auto=format&fit=crop&w=900&q=85'
//     },
//     {
//       name: 'Smart Watch',
//       price: 3299,
//       category: 'Wearable Technology',
//       description: 'Stay connected and track your everyday activities.',
//       imageUrl: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85'
//     },
//     {
//       name: 'Running Sneakers',
//       price: 1899,
//       category: 'Fashion & Footwear',
//       description: 'Comfortable sneakers for your everyday adventures.',
//       imageUrl: 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85'
//     },
//     {
//       name: 'Travel Backpack',
//       price: 1499,
//       category: 'Bags & Accessories',
//       description: 'A practical backpack for work, travel and daily use.',
//       imageUrl: 'https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85'
//     },
//     {
//       name: 'Classic Sunglasses',
//       price: 999,
//       category: 'Fashion & Accessories',
//       description: 'Complete your look with a timeless style.',
//       imageUrl: 'https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85'
//     },
//     {
//       name: 'Digital Camera',
//       price: 12499,
//       category: 'Electronics',
//       description: 'Capture your favourite moments in detail.',
//       imageUrl: 'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85'
//     }

// {
//   name: 'Laptop',
//   price: 45999,
//   category: 'Electronics',
//   description: 'A reliable laptop for work, study and entertainment.',
//   imageUrl: 'https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=85'
// },
// {
//   name: 'Coffee Maker',
//   price: 2499,
//   category: 'Home Appliances',
//   description: 'Brew your favourite coffee at home with ease.',
//   imageUrl: 'https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=900&q=85'
// }

//   ];

//   shopNow(): void {
//     document.getElementById('featured-products')?.scrollIntoView({
//       behavior: 'smooth'
//     });
//   }

//   handleAddToCart(productName: string): void {
//     alert(productName + ' added to cart!');
//   }
// }


import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../services/product';
import { ProductCard } from '../../components/product-card/product-card';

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

 private cdr = inject(ChangeDetectorRef);

onWelcomeSubmit(isValid: boolean | null): void {
  if (!isValid) {
    this.welcomeSuccess = '';
    return;
  }

  this.welcomeSuccess =
    `Hello ${this.customerName}! Welcome to NexaMart.`;
}

  // products = [
  //   {
  //     name: 'Wireless Headphones',
  //     price: 2499,
  //     category: 'Audio & Technology',
  //     description: 'Enjoy immersive sound and comfortable listening.',
  //     imageUrl: 'https://images.unsplash.com/photo-1505740106531-4243f3831c78?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Smart Watch',
  //     price: 3299,
  //     category: 'Wearable Technology',
  //     description: 'Stay connected and track your everyday activities.',
  //     imageUrl: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Running Sneakers',
  //     price: 1899,
  //     category: 'Fashion & Footwear',
  //     description: 'Comfortable sneakers for your everyday adventures.',
  //     imageUrl: 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Travel Backpack',
  //     price: 1499,
  //     category: 'Bags & Accessories',
  //     description: 'A practical backpack for work, travel and daily use.',
  //     imageUrl: 'https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Classic Sunglasses',
  //     price: 999,
  //     category: 'Fashion & Accessories',
  //     description: 'Complete your look with a timeless style.',
  //     imageUrl: 'https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Digital Camera',
  //     price: 12499,
  //     category: 'Electronics',
  //     description: 'Capture your favourite moments in detail.',
  //     imageUrl: 'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Minimalist Desk Lamp',
  //     price: 1799,
  //     category: 'Home & Living',
  //     description: 'Brighten your workspace with a modern desk lamp.',
  //     imageUrl: 'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=85'
  //   },
  //   {
  //     name: 'Premium Coffee Mug',
  //     price: 599,
  //     category: 'Home & Kitchen',
  //     description: 'Enjoy your favourite beverages in style.',
  //     imageUrl: 'https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?auto=format&fit=crop&w=900&q=85'
  //   }
  // ];

private productService = inject(ProductService);

products: any[] = [];

// ngOnInit(): void {
//   this.productService.getProducts().subscribe({
//     next: (data) => {
//       this.products = data;
//       console.log('Products loaded:', data);
//     },
//     error: (error) => {
//       console.error('Error fetching products:', error);
//     }
//   });
// }

ngOnInit(): void {
  this.productService.getProducts().subscribe({
    next: (data) => {
      this.products = data;
      this.cdr.detectChanges();

      console.log('Products loaded:', data);
      console.log('Products count:', this.products.length);
      console.log('Products array:', this.products);
    },
    error: (error) => {
      console.error('Error fetching products:', error);
    }
  });
}

  shopNow(): void {
    document.getElementById('featured-products')?.scrollIntoView({
      behavior: 'smooth'
    });
  }

  handleAddToCart(productName: string): void {
    alert(productName + ' added to cart!');
  }
}

