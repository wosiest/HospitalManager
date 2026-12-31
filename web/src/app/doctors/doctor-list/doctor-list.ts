import { Component, inject, signal } from '@angular/core';
import { Translator } from '../../i18n/translator';
import { getErrorMessage } from '../../shared/api-error';
import { Doctor } from '../doctor';
import { DoctorApi } from '../doctor-api';

@Component({
  imports: [],
  selector: 'app-doctor-list',
  styleUrl: './doctor-list.css',
  templateUrl: './doctor-list.html',
})
export class DoctorList {
  private readonly api = inject(DoctorApi);
  protected readonly i18n = inject(Translator);

  protected readonly doctors = signal<Doctor[]>([]);
  protected readonly loading = signal(true);
  protected readonly loadError = signal('');

  constructor() {
    this.load();
  }

  protected load() {
    this.api.getAll(true).subscribe({
      next: (list) => {
        this.doctors.set(list);
        this.loadError.set('');
        this.loading.set(false);
      },
      error: (error) => {
        this.loadError.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }
}
