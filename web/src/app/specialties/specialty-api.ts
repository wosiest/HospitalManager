import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Specialty } from './specialty';

@Service()
export class SpecialtyApi {
  private readonly http = inject(HttpClient);

  getAll() {
    return this.http.get<Specialty[]>('http://localhost:5244/specialties');
  }
}
