import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Products', description: 'Product catalogue CRUD with categories and stock views.', icon: 'category', phase: 'Phase 2' },
  },
] satisfies Routes;
