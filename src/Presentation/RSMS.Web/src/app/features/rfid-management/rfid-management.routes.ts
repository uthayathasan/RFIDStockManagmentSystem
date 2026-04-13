import { Routes } from '@angular/router';

export default [
  {
    path: '',
    pathMatch: 'full' as const,
    redirectTo: 'tags',
  },
  {
    path: 'tags',
    loadComponent: () =>
      import('./components/tag-list/tag-list.component').then((m) => m.TagListComponent),
  },
  {
    path: 'tags/register',
    loadComponent: () =>
      import('./components/tag-register/tag-register.component').then((m) => m.TagRegisterComponent),
  },
  {
    path: 'readers',
    loadComponent: () =>
      import('./components/reader-list/reader-list.component').then((m) => m.ReaderListComponent),
  },
  {
    path: 'readers/new',
    loadComponent: () =>
      import('./components/reader-form/reader-form.component').then((m) => m.ReaderFormComponent),
  },
  {
    path: 'readers/health',
    loadComponent: () =>
      import('./components/reader-health-dashboard/reader-health-dashboard.component').then(
        (m) => m.ReaderHealthDashboardComponent,
      ),
  },
  {
    path: 'readers/:id',
    loadComponent: () =>
      import('./components/reader-detail/reader-detail.component').then((m) => m.ReaderDetailComponent),
  },
  {
    path: 'readers/:id/edit',
    loadComponent: () =>
      import('./components/reader-form/reader-form.component').then((m) => m.ReaderFormComponent),
  },
  {
    path: 'reads',
    loadComponent: () =>
      import('./components/tag-read-log/tag-read-log.component').then((m) => m.TagReadLogComponent),
  },
] satisfies Routes;
