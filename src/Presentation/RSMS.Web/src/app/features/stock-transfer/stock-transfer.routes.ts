import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Stock Transfer', description: 'Move stock between warehouses and zones with RFID verification.', icon: 'compare_arrows', phase: 'Phase 4' },
  },
] satisfies Routes;
