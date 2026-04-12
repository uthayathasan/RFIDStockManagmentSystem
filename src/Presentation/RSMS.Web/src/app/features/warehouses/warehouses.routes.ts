import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () =>
      import('./components/warehouse-list/warehouse-list.component').then((m) => m.WarehouseListComponent),
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./components/warehouse-form/warehouse-form.component').then((m) => m.WarehouseFormComponent),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./components/warehouse-detail/warehouse-detail.component').then((m) => m.WarehouseDetailComponent),
  },
  {
    path: ':id/edit',
    loadComponent: () =>
      import('./components/warehouse-form/warehouse-form.component').then((m) => m.WarehouseFormComponent),
  },
] satisfies Routes;
