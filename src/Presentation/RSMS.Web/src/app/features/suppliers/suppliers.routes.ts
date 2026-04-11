import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Suppliers', description: 'Supplier directory with performance metrics.', icon: 'local_shipping', phase: 'Phase 2' },
  },
] satisfies Routes;
