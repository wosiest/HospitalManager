import { Routes } from '@angular/router';
import { SpecialtyList } from './specialties/specialty-list/specialty-list';

export const routes: Routes = [
  { path: 'specialties', component: SpecialtyList },
  { path: '', redirectTo: 'specialties', pathMatch: 'full' },
];
