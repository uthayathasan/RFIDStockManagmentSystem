import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Purchase Orders', description: 'Create, approve, and receive purchase orders.', icon: 'receipt_long', phase: 'Phase 5' },
  },
] satisfies Routes;
