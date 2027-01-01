import { Routes } from '@angular/router';
import { SpecialtyList } from './specialties/specialty-list/specialty-list';
import { DoctorList } from './doctors/doctor-list/doctor-list';
import { PatientList } from './patients/patient-list/patient-list';

export const routes: Routes = [
  { path: 'specialties', component: SpecialtyList },
  { path: 'doctors', component: DoctorList },
  { path: 'patients', component: PatientList },
  { path: '', redirectTo: 'specialties', pathMatch: 'full' },
];
