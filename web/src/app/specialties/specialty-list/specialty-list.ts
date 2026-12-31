import { Component, inject, signal } from '@angular/core';
import { SpecialtyApi } from '../specialty-api';
import { Specialty } from '../specialty';

@Component({
  imports: [],
  selector: 'app-specialty-list',
  styleUrl: './specialty-list.css',
  templateUrl: './specialty-list.html',
})
export class SpecialtyList {
  private readonly api = inject(SpecialtyApi);
  protected readonly specialties = signal<Specialty[]>([]);

  constructor() {
    this.api.getAll().subscribe((list) => this.specialties.set(list));
  }
}
