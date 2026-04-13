export interface RfidTag {
  id: number;
  epc: string;
  tid?: string;
  productId?: number;
  productName?: string;
  productSku?: string;
  serialNumber?: string;
  batchNumber?: string;
  tagType: TagType;
  status: TagStatus;
  assignedAt?: string;
  deactivatedAt?: string;
  expiryDate?: string;
  createdAt: string;
}

export interface RfidReader {
  id: number;
  warehouseId: number;
  warehouseName?: string;
  zoneId?: number;
  zoneCode?: string;
  readerType: ReaderType;
  serialNumber: string;
  manufacturer?: string;
  model?: string;
  ipAddress?: string;
  port?: number;
  antennaCount: number;
  status: ReaderStatus;
  lastHeartbeat?: string;
  createdAt: string;
}

export interface TagRead {
  id: number;
  epc: string;
  readerId?: number;
  readerSerialNumber?: string;
  tagId?: number;
  antennaPort?: number;
  rssi?: number;
  scannedAt: string;
}

export interface TagLocation {
  epc: string;
  readerId?: number;
  readerSerialNumber?: string;
  warehouseName?: string;
  zoneName?: string;
  lastSeenAt?: string;
  rssi?: number;
}

export interface ReaderStatusInfo {
  id: number;
  serialNumber: string;
  status: ReaderStatus;
  lastHeartbeat?: string;
  isStale: boolean;
}

export interface PingResult {
  id: number;
  serialNumber: string;
  isOnline: boolean;
  heartbeatRecordedAt: string;
}

export interface BulkRegisterResult {
  registeredCount: number;
  skippedCount: number;
  skippedEPCs: string[];
}

export interface IngestResult {
  acceptedCount: number;
  totalCount: number;
}

// Requests
export interface RegisterTagRequest {
  epc: string;
  tid?: string;
  tagType: TagType;
  expiryDate?: string;
}

export interface BulkRegisterTagsRequest {
  tags: { epc: string; tid?: string; tagType: TagType }[];
}

export interface AssignTagRequest {
  epc: string;
  productId: number;
  serialNumber?: string;
  batchNumber?: string;
}

export interface DeactivateTagRequest {
  epc: string;
}

export interface CreateReaderRequest {
  warehouseId: number;
  zoneId?: number;
  readerType: ReaderType;
  serialNumber: string;
  manufacturer?: string;
  model?: string;
  ipAddress?: string;
  port?: number;
  antennaCount: number;
}

export interface UpdateReaderRequest {
  zoneId?: number;
  readerType: ReaderType;
  manufacturer?: string;
  model?: string;
  ipAddress?: string;
  port?: number;
  antennaCount: number;
}

// Enums
export enum TagType {
  Passive = 0,
  Active = 1,
  SemiPassive = 2,
}

export enum TagStatus {
  Unassigned = 0,
  Active = 1,
  Deactivated = 2,
  Damaged = 3,
  Lost = 4,
  Recycled = 5,
}

export enum ReaderType {
  FixedPortal = 0,
  Handheld = 1,
  Conveyor = 2,
  DockDoor = 3,
  Ceiling = 4,
}

export enum ReaderStatus {
  Online = 0,
  Offline = 1,
  Maintenance = 2,
  Error = 3,
}

export const TAG_TYPE_LABELS: Record<number, string> = {
  [TagType.Passive]: 'Passive',
  [TagType.Active]: 'Active',
  [TagType.SemiPassive]: 'Semi-Passive',
};

export const TAG_STATUS_LABELS: Record<number, string> = {
  [TagStatus.Unassigned]: 'Unassigned',
  [TagStatus.Active]: 'Active',
  [TagStatus.Deactivated]: 'Deactivated',
  [TagStatus.Damaged]: 'Damaged',
  [TagStatus.Lost]: 'Lost',
  [TagStatus.Recycled]: 'Recycled',
};

export const READER_TYPE_LABELS: Record<number, string> = {
  [ReaderType.FixedPortal]: 'Fixed Portal',
  [ReaderType.Handheld]: 'Handheld',
  [ReaderType.Conveyor]: 'Conveyor',
  [ReaderType.DockDoor]: 'Dock Door',
  [ReaderType.Ceiling]: 'Ceiling',
};

export const READER_STATUS_LABELS: Record<number, string> = {
  [ReaderStatus.Online]: 'Online',
  [ReaderStatus.Offline]: 'Offline',
  [ReaderStatus.Maintenance]: 'Maintenance',
  [ReaderStatus.Error]: 'Error',
};
