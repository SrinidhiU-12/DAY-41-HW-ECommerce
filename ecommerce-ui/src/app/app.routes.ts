
// import { Routes } from '@angular/router';

// import { authGuard } from './guards/auth-guard';
// import { adminGuard } from './guards/admin-guard';

// import { Home } from './pages/home/home';
// import { Login } from './pages/login/login';
// import { Register } from './pages/register/register';

// import { AdminCategories } from './pages/admin-categories/admin-categories';
// import { AdminProducts } from './pages/admin-products/admin-products';
// import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';

// export const routes: Routes = [
//   {
//     path: '',
//     component: Home,
//     title: 'NexaMart | Home'
//   },
//   {
//     path: 'login',
//     component: Login,
//     title: 'NexaMart | Login'
//   },
//   {
//     path: 'register',
//     component: Register,
//     title: 'NexaMart | Register'
//   },
//   {
//     path: 'admin/dashboard',
//     component: AdminDashboard,
//     canActivate: [authGuard, adminGuard],
//     title: 'NexaMart | Admin Dashboard'
//   },
//   {
//     path: 'admin/categories',
//     component: AdminCategories,
//     canActivate: [authGuard, adminGuard],
//     title: 'NexaMart | Category Management'
//   },
//   {
//     path: 'admin/products',
//     component: AdminProducts,
//     canActivate: [authGuard, adminGuard],
//     title: 'NexaMart | Product Management'
//   },
//   {
//     path: '**',
//     redirectTo: ''
//   }
// ];


import { Routes } from '@angular/router';
import { Products } from './pages/products/products';
import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';

import { Home } from './pages/home/home';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';

export const routes: Routes = [
  {
    path: '',
    component: Home,
    title: 'NexaMart | Home'
  },

        {
  path: 'products/:id',
  loadComponent: () =>
    import('./pages/product-details/product-details')
      .then(m => m.ProductDetails),
  title: 'NexaMart | Product Details'
},
  {
  path: 'products',
  component: Products,
  title: 'NexaMart | Shop'
},
{
  path: 'wishlist',
  loadComponent: () =>
    import('./pages/wishlist/wishlist')
      .then(m => m.Wishlist),
  canActivate: [authGuard],
  title: 'NexaMart | Wishlist'
},
{
  path: 'cart',
  loadComponent: () =>
    import('./pages/cart/cart')
      .then(m => m.Cart),
  canActivate: [authGuard],
  title: 'NexaMart | Shopping Cart'
}, 

{
  path: 'checkout',
  loadComponent: () =>
    import('./pages/checkout/checkout')
      .then(m => m.Checkout),
  canActivate: [authGuard],
  title: 'NexaMart | Checkout'
}, 

{
  path: 'orders',
  loadComponent: () =>
    import('./pages/orders/orders')
      .then(m => m.Orders),
  canActivate: [authGuard],
  title: 'NexaMart | My Orders'
},


  {
    path: 'login',
    component: Login,
    title: 'NexaMart | Login'
  },
  {
    path: 'register',
    component: Register,
    title: 'NexaMart | Register'
  },
  {
    path: 'admin',
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./pages/admin-dashboard/admin-dashboard')
            .then(m => m.AdminDashboard),
        canActivate: [authGuard, adminGuard],
        title: 'NexaMart | Admin Dashboard'
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./pages/admin-categories/admin-categories')
            .then(m => m.AdminCategories),
        canActivate: [authGuard, adminGuard],
        title: 'NexaMart | Category Management'
      },

      {
        path: 'products',
        loadComponent: () =>
          import('./pages/admin-products/admin-products')
            .then(m => m.AdminProducts),
        canActivate: [authGuard, adminGuard],
        title: 'NexaMart | Product Management'
      }, 
      
      {
  path: 'inventory',
  loadComponent: () =>
    import('./pages/admin-inventory/admin-inventory')
      .then(m => m.AdminInventory),
  canActivate: [authGuard, adminGuard],
  title: 'NexaMart | Inventory Management'
},

        {path: 'orders',
  loadComponent: () =>
    import('./pages/admin-orders/admin-orders')
      .then(m => m.AdminOrders),
  canActivate: [authGuard, adminGuard],
  title: 'NexaMart | Order Management'
},
    ]
  },  

  {
  path: 'ngrx-demo',
  loadComponent: () =>
    import('./pages/ngrx-demo/ngrx-demo')
      .then(m => m.NgrxDemo),
  canActivate: [authGuard, adminGuard],
  title: 'NexaMart | NgRx Demo'
},
 
  {
    path: '**',
    redirectTo: ''
  }
];

