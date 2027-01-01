import { Component, inject, signal } from '@angular/core';
import { Translator } from '../../i18n/translator';
import { getErrorMessage } from '../../shared/api-error';
import { Patient } from '../patient';
import { PatientApi } from '../patient-api';
import { Message } from '../../i18n/message';

@Component({
  imports: [],
  selector: 'app-patient-list',
  styleUrl: './patient-list.css',
  templateUrl: './patient-list.html',
})
export class PatientList {
  private readonly api = inject(PatientApi);
  protected readonly i18n = inject(Translator);

  protected readonly patients = signal<Patient[]>([]);
  protected readonly loading = signal(true);
  protected readonly loadError = signal<Message>('');
  protected readonly saving = signal(false);
  protected readonly actionError = signal<Message>('');

  constructor() {
    this.load();
  }

  protected load() {
    this.api.getAll(true).subscribe({
      next: (list) => {
        this.patients.set(list);
        this.loadError.set('');
        this.loading.set(false);
      },
      error: (error) => {
        this.loadError.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected toggleActive(patient: Patient) {
    if (this.saving()) return;

    const request = patient.isActive ? this.api.disable(patient.id) : this.api.enable(patient.id);

    this.saving.set(true);
    this.actionError.set('');
    request.subscribe({
      next: () => {
        this.saving.set(false);
        this.load();
      },
      error: (error) => {
        this.actionError.set(getErrorMessage(error));
        this.saving.set(false);
      },
    });
  }
}
