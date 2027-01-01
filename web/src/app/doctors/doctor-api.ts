import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Doctor } from './doctor';

@Service()
export class DoctorApi {
  private readonly http = inject(HttpClient);
  private readonly url = 'http://localhost:5244/doctors';

  getAll(includeInactive: boolean) {
    return this.http.get<Doctor[]>(this.url, { params: { includeInactive } });
  }

  enable(id: number) {
    return this.http.patch<Doctor>(`${this.url}/${id}/enable`, {});
  }

  disable(id: number) {
    return this.http.patch<Doctor>(`${this.url}/${id}/disable`, {});
  }
}
