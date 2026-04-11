import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Inventory', description: 'Current stock levels across warehouses and zones.', icon: 'inventory_2', phase: 'Phase 4' },
  },
] satisfies Routes;
