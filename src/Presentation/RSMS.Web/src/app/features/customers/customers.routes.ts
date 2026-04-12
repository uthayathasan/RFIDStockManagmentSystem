import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () =>
      import('./components/customer-list/customer-list.component').then((m) => m.CustomerListComponent),
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./components/customer-form/customer-form.component').then((m) => m.CustomerFormComponent),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./components/customer-detail/customer-detail.component').then((m) => m.CustomerDetailComponent),
  },
  {
    path: ':id/edit',
    loadComponent: () =>
      import('./components/customer-form/customer-form.component').then((m) => m.CustomerFormComponent),
  },
] satisfies Routes;
