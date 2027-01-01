import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { getErrorMessage } from '../../shared/api-error';
import { Translator } from '../../i18n/translator';
import { Specialty } from '../specialty';
import { SpecialtyApi } from '../specialty-api';
import { Message } from '../../i18n/message';

const MIN_LENGTH = 3;
const MAX_LENGTH = 100;

@Component({
  imports: [FormsModule],
  selector: 'app-specialty-list',
  styleUrl: './specialty-list.css',
  templateUrl: './specialty-list.html',
})
export class SpecialtyList {
  private readonly api = inject(SpecialtyApi);
  protected readonly i18n = inject(Translator);

  // List and search
  protected readonly specialties = signal<Specialty[]>([]);
  protected readonly loading = signal(true);
  protected readonly loadError = signal<Message>('');
  protected readonly search = signal('');
  protected readonly filtered = computed(() => {
    const text = this.search().trim().toLowerCase();
    return this.specialties().filter((s) => s.name.toLowerCase().includes(text));
  });

  // Create panel
  protected readonly panelOpen = signal(false);
  protected readonly newName = signal('');
  protected readonly createError = signal<Message>('');

  // Edit inside a card
  protected readonly editingId = signal<number | null>(null);
  protected readonly editName = signal('');
  protected readonly editError = signal<Message>('');

  // Delete
  protected readonly toDelete = signal<Specialty | null>(null);
  protected readonly deleteError = signal<{ id: number; message: Message } | null>(null);

  // True while a change is being saved, to avoid double clicks
  protected readonly saving = signal(false);

  constructor() {
    this.load();
  }

  protected load() {
    this.api.getAll().subscribe({
      next: (list) => {
        this.specialties.set(list);
        this.loadError.set('');
        this.loading.set(false);
      },
      error: (error) => {
        this.loadError.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected openPanel() {
    this.panelOpen.set(true);
  }

  protected closePanel() {
    this.panelOpen.set(false);
    this.newName.set('');
    this.createError.set('');
  }

  protected create() {
    const name = this.newName().trim();
    this.createError.set(this.validate(name));
    if (this.createError() || this.saving()) return;

    this.saving.set(true);
    this.api.create(name).subscribe({
      next: () => {
        this.saving.set(false);
        this.search.set('');
        this.closePanel();
        this.load();
      },
      error: (error) => {
        this.saving.set(false);
        this.createError.set(getErrorMessage(error));
      },
    });
  }

  protected startEdit(specialty: Specialty) {
    this.editingId.set(specialty.id);
    this.editName.set(specialty.name);
    this.editError.set('');
    this.deleteError.set(null);
  }

  protected cancelEdit() {
    this.editingId.set(null);
  }

  protected saveEdit(id: number) {
    const name = this.editName().trim();
    this.editError.set(this.validate(name));
    if (this.editError() || this.saving()) return;

    this.saving.set(true);
    this.api.update(id, name).subscribe({
      next: () => {
        this.saving.set(false);
        this.cancelEdit();
        this.load();
      },
      error: (error) => {
        this.saving.set(false);
        this.editError.set(getErrorMessage(error));
      },
    });
  }

  protected askDelete(specialty: Specialty, dialog: HTMLDialogElement) {
    this.toDelete.set(specialty);
    this.deleteError.set(null);
    dialog.showModal();
  }

  protected confirmDelete(dialog: HTMLDialogElement) {
    const specialty = this.toDelete();
    dialog.close();
    if (!specialty || this.saving()) return;

    this.saving.set(true);
    this.api.delete(specialty.id).subscribe({
      next: () => {
        this.saving.set(false);
        this.load();
      },
      error: (error) => {
        this.saving.set(false);
        this.deleteError.set({ id: specialty.id, message: getErrorMessage(error) });
      },
    });
  }

  private validate(name: string): Message {
    return name.length < MIN_LENGTH || name.length > MAX_LENGTH
      ? {
          key: 'common.errorLength',
          params: { min: MIN_LENGTH.toString(), max: MAX_LENGTH.toString() },
        }
      : '';
  }
}
