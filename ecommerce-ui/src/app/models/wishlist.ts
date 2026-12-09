export interface WishlistItem {
  wishlistId: number;
  productId: number;
  productName: string;
  description: string;
  imageUrl: string | null;
  price: number;
  categoryId: number;
  categoryName: string;
  addedAt: string;
}