import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Warehouses', description: 'Warehouses, zones, and locations management.', icon: 'warehouse', phase: 'Phase 2' },
  },
] satisfies Routes;
