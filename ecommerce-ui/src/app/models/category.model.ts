export interface CategoryModel {}

export interface Category {
  categoryId: number;
  categoryName: string;
  description: string | null;
  isActive: boolean;
}
