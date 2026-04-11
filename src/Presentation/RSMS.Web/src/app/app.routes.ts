import { Routes } from '@angular/router';

import { authGuard } from './core/auth/guards/auth.guard';
import { roleGuard } from './core/auth/guards/role.guard';
import { MainLayoutComponent } from './layout/main-layout/main-layout.component';

export const routes: Routes = [
  {
    path: 'login',
    loadChildren: () => import('./features/auth/login/login.routes'),
  },
  {
    path: 'forbidden',
    loadComponent: () =>
      import('./features/errors/forbidden.component').then((m) => m.ForbiddenComponent),
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadChildren: () => import('./features/dashboard/dashboard.routes'),
      },
      {
        path: 'products',
        loadChildren: () => import('./features/products/products.routes'),
      },
      {
        path: 'suppliers',
        loadChildren: () => import('./features/suppliers/suppliers.routes'),
      },
      {
        path: 'customers',
        loadChildren: () => import('./features/customers/customers.routes'),
      },
      {
        path: 'warehouses',
        loadChildren: () => import('./features/warehouses/warehouses.routes'),
      },
      {
        path: 'rfid-management',
        loadChildren: () => import('./features/rfid-management/rfid-management.routes'),
      },
      {
        path: 'book-in',
        loadChildren: () => import('./features/book-in/book-in.routes'),
      },
      {
        path: 'book-out',
        loadChildren: () => import('./features/book-out/book-out.routes'),
      },
      {
        path: 'stock-transfer',
        loadChildren: () => import('./features/stock-transfer/stock-transfer.routes'),
      },
      {
        path: 'stock-adjustment',
        loadChildren: () => import('./features/stock-adjustment/stock-adjustment.routes'),
      },
      {
        path: 'stock-count',
        loadChildren: () => import('./features/stock-count/stock-count.routes'),
      },
      {
        path: 'inventory',
        loadChildren: () => import('./features/inventory/inventory.routes'),
      },
      {
        path: 'purchase-orders',
        loadChildren: () => import('./features/purchase-orders/purchase-orders.routes'),
      },
      {
        path: 'reports',
        loadChildren: () => import('./features/reports/reports.routes'),
      },
      {
        path: 'alerts',
        loadChildren: () => import('./features/alerts/alerts.routes'),
      },
      {
        path: 'audit-log',
        canActivate: [roleGuard],
        data: { roles: ['Admin', 'WarehouseManager'] },
        loadChildren: () => import('./features/audit-log/audit-log.routes'),
      },
      {
        path: 'settings',
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
        loadChildren: () => import('./features/settings/settings.routes'),
      },
    ],
  },
  {
    path: '**',
    loadComponent: () =>
      import('./features/errors/not-found.component').then((m) => m.NotFoundComponent),
  },
];
