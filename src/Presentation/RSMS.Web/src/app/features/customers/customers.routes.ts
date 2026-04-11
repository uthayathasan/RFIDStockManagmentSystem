import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Customers', description: 'Customer directory with credit limits and order history.', icon: 'business_center', phase: 'Phase 2' },
  },
] satisfies Routes;
