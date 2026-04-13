export interface NavItem {
  label: string;
  icon: string;
  route: string;
  roles?: string[];
}

export interface NavSection {
  title?: string;
  items: NavItem[];
}

export const NAV_SECTIONS: NavSection[] = [
  {
    items: [
      { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    ],
  },
  {
    title: 'Operations',
    items: [
      { label: 'Book In', icon: 'login', route: '/book-in' },
      { label: 'Book Out', icon: 'logout', route: '/book-out' },
      { label: 'Stock Transfer', icon: 'compare_arrows', route: '/stock-transfer' },
      { label: 'Stock Adjustment', icon: 'tune', route: '/stock-adjustment' },
      { label: 'Stock Count', icon: 'fact_check', route: '/stock-count' },
      { label: 'Inventory', icon: 'inventory_2', route: '/inventory' },
    ],
  },
  {
    title: 'Master Data',
    items: [
      { label: 'Products', icon: 'category', route: '/products' },
      { label: 'Suppliers', icon: 'local_shipping', route: '/suppliers' },
      { label: 'Customers', icon: 'business_center', route: '/customers' },
      { label: 'Warehouses', icon: 'warehouse', route: '/warehouses' },
      { label: 'Purchase Orders', icon: 'receipt_long', route: '/purchase-orders' },
    ],
  },
  {
    title: 'RFID & Insights',
    items: [
      { label: 'RFID Tags', icon: 'nfc', route: '/rfid-management/tags' },
      { label: 'RFID Readers', icon: 'sensors', route: '/rfid-management/readers' },
      { label: 'Reader Health', icon: 'monitor_heart', route: '/rfid-management/readers/health' },
      { label: 'Tag Read Log', icon: 'rss_feed', route: '/rfid-management/reads' },
      { label: 'Reports', icon: 'analytics', route: '/reports' },
      { label: 'Alerts', icon: 'notifications', route: '/alerts' },
      { label: 'Audit Log', icon: 'history', route: '/audit-log', roles: ['Admin', 'WarehouseManager'] },
    ],
  },
  {
    title: 'Administration',
    items: [
      { label: 'Settings', icon: 'settings', route: '/settings', roles: ['Admin'] },
    ],
  },
];
