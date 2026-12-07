
import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { AdminCategories } from './pages/admin-categories/admin-categories';
import { AdminProducts } from './pages/admin-products/admin-products';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';

export const routes: Routes = [
  {
    path: '',
    component: Home,
    title: 'NexaMart | Home'
  },
  {
    path: 'admin/dashboard',
    component: AdminDashboard,
    title: 'NexaMart | Admin Dashboard'
  },
  {
    path: 'admin/categories',
    component: AdminCategories,
    title: 'NexaMart | Category Management'
  },
  {
    path: 'admin/products',
    component: AdminProducts,
    title: 'NexaMart | Product Management'
  },
  {
    path: '**',
    redirectTo: ''
  }
];
