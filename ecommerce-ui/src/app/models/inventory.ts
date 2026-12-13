
export interface Inventory {
  inventoryId: number;
  productId: number;
  productName: string;
  categoryName: string;
  price: number;
  availableStock: number;
  reorderLevel: number;
  lastUpdated: string;
  isLowStock: boolean;
  isOutOfStock: boolean;
}

export interface AdjustStock {
  quantity: number;
  action: 'Increase' | 'Decrease';
  reason?: string;
}
