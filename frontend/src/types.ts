export interface DashboardSummary {
  totalProducts: number
  totalWarehouses: number
  totalShelves: number
  totalStockEntries: number
  totalStockExits: number
  stockLocationsCount: number
  productStockTotals?: ProductStockTotal[]
}

export interface ProductStockTotal {
  productId: number
  totalQuantity: number
}

export interface Product {
  id: number
  companyId: string
  name: string
  productCode: string
  description?: string
  unit: string
  createdAt: string
}

export interface Warehouse {
  id: number
  companyId: string
  name: string
  code: string
  address?: string
  createdAt: string
}

export interface Shelf {
  id: number
  companyId: string
  warehouseId: number
  warehouseName: string
  code: string
  zoneName: string
  createdAt: string
}

export interface StockMovement {
  id: number
  companyId: string
  productId: number
  productName: string
  productCode: string
  shelfId: number
  warehouseName: string
  shelfCode: string
  quantity: number
  movementType: number
  movementTypeText: string
  movementDate: string
  referenceNo?: string
  note?: string
  createdAt: string
}

export interface StockBalance {
  id: number
  companyId: string
  productId: number
  productName: string
  productCode: string
  shelfId: number
  shelfCode: string
  zoneName: string
  quantity: number
  updatedAt: string
}

export interface PaginatedResult<T> {
  success: boolean
  data: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}
