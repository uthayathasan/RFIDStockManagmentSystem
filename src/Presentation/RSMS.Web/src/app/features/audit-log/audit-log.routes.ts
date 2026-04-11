import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Audit Log', description: 'Read-only audit trail of every change in the system.', icon: 'history', phase: 'Phase 6' },
  },
] satisfies Routes;
