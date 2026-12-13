export interface Dashboard {
  totalSales: number;
  totalOrders: number;
  totalProducts: number;
  totalCustomers: number;
  productSales: ProductSales[];
}

export interface ProductSales {
  productId: number;
  productName: string;
  totalQuantitySold: number;
  totalRevenue: number;
}