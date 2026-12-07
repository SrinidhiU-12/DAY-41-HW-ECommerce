
// import { Injectable } from '@angular/core';

// @Injectable({
//   providedIn: 'root'
// })
// export class ProductService {
//   // Your product data and getProducts() method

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
//     },
//     {
//       name: 'Minimalist Desk Lamp',
//       price: 1799,
//       category: 'Home & Living',
//       description: 'Brighten your workspace with a modern desk lamp.',
//       imageUrl: 'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=85'
//     },
//     {
//       name: 'Premium Coffee Mug',
//       price: 599,
//       category: 'Home & Kitchen',
//       description: 'Enjoy your favourite beverages in style.',
//       imageUrl: 'https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?auto=format&fit=crop&w=900&q=85'
//     }
//   ];

//   getProducts() {
//     return this.products;
//   }
// }

import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private http = inject(HttpClient);

  private apiUrl = 'https://localhost:7204/api/products';

  getProducts(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
}
