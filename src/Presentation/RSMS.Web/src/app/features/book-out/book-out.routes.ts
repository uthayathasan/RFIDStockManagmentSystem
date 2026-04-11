import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Book Out', description: 'Goods issue with picking, packing, and shipping.', icon: 'logout', phase: 'Phase 4' },
  },
] satisfies Routes;
