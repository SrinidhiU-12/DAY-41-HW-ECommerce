export interface CreateOrderRequest {
  deliveryAddress: string;
  paymentMethod: string;
}

export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  imageUrl: string | null;
  quantity: number;
  unitPrice: number;
  subtotal: number;
}

export interface Order {
  orderId: number;
  userId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  deliveryAddress: string;
  paymentMethod: string;
  paymentStatus: string;
  orderItems: OrderItem[];
}