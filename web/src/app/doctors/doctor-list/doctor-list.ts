import { Component, inject, signal, computed } from '@angular/core';
import { Translator } from '../../i18n/translator';
import { getErrorMessage } from '../../shared/api-error';
import { Doctor } from '../doctor';
import { DoctorApi } from '../doctor-api';
import { Message } from '../../i18n/message';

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
  protected readonly loadError = signal<Message>('');
  protected readonly saving = signal(false);
  protected readonly actionError = signal<Message>('');
  protected readonly selectedId = signal<number | null>(null);
  protected readonly selected = computed(() =>
    this.doctors().find((doctor) => doctor.id === this.selectedId()),
  );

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

  protected toggleActive(doctor: Doctor) {
    if (this.saving()) return;

    const request = doctor.isActive ? this.api.disable(doctor.id) : this.api.enable(doctor.id);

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

  protected openDetails(doctor: Doctor, dialog: HTMLDialogElement) {
    this.selectedId.set(doctor.id);
    dialog.showModal();
  }
}
