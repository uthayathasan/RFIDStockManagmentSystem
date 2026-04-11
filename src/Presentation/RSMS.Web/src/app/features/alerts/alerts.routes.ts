import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Alerts', description: 'Low stock, expiring batches, reader offline, and audit alerts.', icon: 'notifications', phase: 'Phase 6' },
  },
] satisfies Routes;
