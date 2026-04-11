import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Stock Adjustment', description: 'Adjust stock for damages, expiry, theft, and corrections.', icon: 'tune', phase: 'Phase 5' },
  },
] satisfies Routes;
