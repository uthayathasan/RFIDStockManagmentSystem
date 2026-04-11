import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Book In', description: 'Goods receipt with live RFID scanning workflow.', icon: 'login', phase: 'Phase 4' },
  },
] satisfies Routes;
