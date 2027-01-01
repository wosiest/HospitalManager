import { effect, Service, signal } from '@angular/core';
import { Language, TranslationKey, translations } from './translations';
import { Message } from './message';

@Service()
export class Translator {
  readonly language = signal<Language>('en');

  constructor() {
    effect(() => {
      document.documentElement.lang = this.language();
    });
  }

  toggle() {
    this.language.update((current) => (current === 'es' ? 'en' : 'es'));
  }

  t(key: TranslationKey, params: Record<string, string> = {}): string {
    let text: string = translations[this.language()][key];
    for (const [name, value] of Object.entries(params)) {
      text = text.replace(`{${name}}`, () => value);
    }
    return text;
  }

  message(message: Message): string {
    if (typeof message === 'string') return message;
    return this.t(message.key, message.params);
  }
}
