import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: {
      title: 'Dashboard',
      description: 'KPIs, charts, and live RFID activity will appear here in Phase 6.',
      icon: 'dashboard',
      phase: 'Phase 6',
    },
  },
] satisfies Routes;
