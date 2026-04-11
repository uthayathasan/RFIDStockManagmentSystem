import { Routes } from '@angular/router';
import { PlaceholderPageComponent } from '../../shared/components/placeholder-page/placeholder-page.component';

export default [
  {
    path: '',
    component: PlaceholderPageComponent,
    data: { title: 'Stock Count', description: 'Physical inventory cycle counts powered by RFID.', icon: 'fact_check', phase: 'Phase 5' },
  },
] satisfies Routes;
