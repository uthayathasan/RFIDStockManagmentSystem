export interface Warehouse {
  id: number;
  code: string;
  name: string;
  address?: string;
  city?: string;
  country?: string;
  capacity: number;
  managerName?: string;
  contactPhone?: string;
  isActive: boolean;
  zoneCount: number;
  createdAt: string;
}

export interface CreateWarehouseRequest {
  code: string;
  name: string;
  address?: string;
  city?: string;
  country?: string;
  capacity: number;
  managerName?: string;
  contactPhone?: string;
}

export interface UpdateWarehouseRequest {
  name: string;
  address?: string;
  city?: string;
  country?: string;
  capacity: number;
  managerName?: string;
  contactPhone?: string;
  isActive: boolean;
}

export interface Zone {
  id: number;
  warehouseId: number;
  zoneCode: string;
  zoneType: number;
  description?: string;
  capacity: number;
  isActive: boolean;
  locationCount: number;
  createdAt: string;
}

export interface CreateZoneRequest {
  zoneCode: string;
  zoneType: number;
  description?: string;
  capacity: number;
}

export interface UpdateZoneRequest {
  zoneCode: string;
  zoneType: number;
  description?: string;
  capacity: number;
  isActive: boolean;
}

export interface Location {
  id: number;
  zoneId: number;
  locationCode: string;
  locationType: number;
  maxCapacity: number;
  isActive: boolean;
  createdAt: string;
}

export interface CreateLocationRequest {
  locationCode: string;
  locationType: number;
  maxCapacity: number;
}

export interface UpdateLocationRequest {
  locationCode: string;
  locationType: number;
  maxCapacity: number;
  isActive: boolean;
}

export const ZONE_TYPE_LABELS: Record<number, string> = {
  0: 'Receiving',
  1: 'Storage',
  2: 'Shipping',
  3: 'Quarantine',
  4: 'Returns',
  5: 'Staging',
  6: 'Pick Face',
};

export const LOCATION_TYPE_LABELS: Record<number, string> = {
  0: 'Rack',
  1: 'Bin',
  2: 'Floor',
  3: 'Pallet',
  4: 'Dock',
};
