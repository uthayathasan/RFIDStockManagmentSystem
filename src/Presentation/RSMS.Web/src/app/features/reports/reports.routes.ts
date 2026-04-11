import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Reports', description: 'Stock, movement, supplier, and variance reports.', icon: 'analytics', phase: 'Phase 6' },
  },
] satisfies Routes;
