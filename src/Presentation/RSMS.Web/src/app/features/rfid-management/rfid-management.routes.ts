import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'RFID Management', description: 'Tag registry, reader management, and reader health.', icon: 'sensors', phase: 'Phase 3' },
  },
] satisfies Routes;
