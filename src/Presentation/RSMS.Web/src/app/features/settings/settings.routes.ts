import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Settings', description: 'Users, roles, and system configuration.', icon: 'settings', phase: 'Phase 7' },
  },
  {
    path: 'profile',
    component: PlaceholderPageComponent,
    data: { title: 'My Profile', description: 'Update your personal details and password.', icon: 'person', phase: 'Phase 7' },
  },
] satisfies Routes;
