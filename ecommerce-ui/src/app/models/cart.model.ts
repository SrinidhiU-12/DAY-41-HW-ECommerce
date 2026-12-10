
export interface CartItemRequest {
  productId: number;
  quantity: number;
}

export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  description: string;
  imageUrl: string | null;
  unitPrice: number;
  quantity: number;
  subtotal: number;
  stockQuantity: number;
}

export interface Cart {
  cartId: number;
  items: CartItem[];
  totalItems: number;
  cartTotal: number;
}
