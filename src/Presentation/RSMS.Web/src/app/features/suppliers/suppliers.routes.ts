import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () =>
      import('./components/supplier-list/supplier-list.component').then((m) => m.SupplierListComponent),
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./components/supplier-form/supplier-form.component').then((m) => m.SupplierFormComponent),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./components/supplier-detail/supplier-detail.component').then((m) => m.SupplierDetailComponent),
  },
  {
    path: ':id/edit',
    loadComponent: () =>
      import('./components/supplier-form/supplier-form.component').then((m) => m.SupplierFormComponent),
  },
] satisfies Routes;
