export enum AppRole {
  Admin = 'Admin',
  WarehouseManager = 'WarehouseManager',
  Supervisor = 'Supervisor',
  Operator = 'Operator',
  Viewer = 'Viewer',
}

export enum ZoneType {
  Receiving = 'Receiving',
  Storage = 'Storage',
  Shipping = 'Shipping',
  Quarantine = 'Quarantine',
  Returns = 'Returns',
  Staging = 'Staging',
  PickFace = 'PickFace',
}

export enum BookInStatus {
  Draft = 'Draft',
  Pending = 'Pending',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled',
}

export enum BookOutStatus {
  Draft = 'Draft',
  Pending = 'Pending',
  Picking = 'Picking',
  Packing = 'Packing',
  ReadyToShip = 'ReadyToShip',
  Shipped = 'Shipped',
  Delivered = 'Delivered',
  Cancelled = 'Cancelled',
}

export enum TransferStatus {
  Draft = 'Draft',
  Pending = 'Pending',
  Approved = 'Approved',
  InTransit = 'InTransit',
  Completed = 'Completed',
  Cancelled = 'Cancelled',
}

export enum AlertSeverity {
  Info = 'Info',
  Warning = 'Warning',
  Critical = 'Critical',
}
