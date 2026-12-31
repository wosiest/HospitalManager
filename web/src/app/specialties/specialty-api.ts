import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Specialty } from './specialty';

@Service()
export class SpecialtyApi {
  private readonly http = inject(HttpClient);
  private readonly url = 'http://localhost:5244/specialties';

  getAll() {
    return this.http.get<Specialty[]>(this.url);
  }

  create(name: string) {
    return this.http.post<Specialty>(this.url, { name });
  }

  update(id: number, name: string) {
    return this.http.put<Specialty>(`${this.url}/${id}`, { name });
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
