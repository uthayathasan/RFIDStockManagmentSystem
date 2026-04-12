export interface Product {
  id: number;
  sku: string;
  name: string;
  description?: string;
  categoryId?: number;
  categoryName?: string;
  subCategory?: string;
  brand?: string;
  unitOfMeasure?: string;
  unitPrice: number;
  costPrice: number;
  weight?: number;
  dimensionLength?: number;
  dimensionWidth?: number;
  dimensionHeight?: number;
  dimensionUnit?: string;
  reorderLevel: number;
  reorderQuantity: number;
  leadTimeDays?: number;
  isActive: boolean;
  imageUrl?: string;
  barcode?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateProductRequest {
  sku: string;
  name: string;
  description?: string;
  categoryId?: number;
  subCategory?: string;
  brand?: string;
  unitOfMeasure?: string;
  unitPrice: number;
  costPrice: number;
  weight?: number;
  dimensionLength?: number;
  dimensionWidth?: number;
  dimensionHeight?: number;
  dimensionUnit?: string;
  reorderLevel: number;
  reorderQuantity: number;
  leadTimeDays?: number;
  imageUrl?: string;
  barcode?: string;
}

export interface UpdateProductRequest {
  name: string;
  description?: string;
  categoryId?: number;
  subCategory?: string;
  brand?: string;
  unitOfMeasure?: string;
  unitPrice: number;
  costPrice: number;
  weight?: number;
  dimensionLength?: number;
  dimensionWidth?: number;
  dimensionHeight?: number;
  dimensionUnit?: string;
  reorderLevel: number;
  reorderQuantity: number;
  leadTimeDays?: number;
  isActive: boolean;
  imageUrl?: string;
  barcode?: string;
}

export interface ProductStockLevel {
  warehouseId: number;
  warehouseName: string;
  zoneName?: string;
  locationCode?: string;
  quantityOnHand: number;
  quantityReserved: number;
  quantityAvailable: number;
  lastCountedAt?: string;
}

export interface ProductCategory {
  id: number;
  code: string;
  name: string;
  parentCategoryId?: number;
  parentCategoryName?: string;
  productCount: number;
  subCategories: ProductCategory[];
}
