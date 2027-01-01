import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Patient } from './patient';

@Service()
export class PatientApi {
  private readonly http = inject(HttpClient);
  private readonly url = 'http://localhost:5244/patients';

  getAll(includeInactive: boolean) {
    return this.http.get<Patient[]>(this.url, { params: { includeInactive } });
  }

  enable(id: number) {
    return this.http.patch<Patient>(`${this.url}/${id}/enable`, {});
  }

  disable(id: number) {
    return this.http.patch<Patient>(`${this.url}/${id}/disable`, {});
  }
}
