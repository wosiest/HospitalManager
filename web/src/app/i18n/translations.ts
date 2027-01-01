import { doctorTranslations } from '../doctors/doctor-translations';
import { specialtyTranslations } from '../specialties/specialty-translations';
import { commonTranslations } from './common-translations';

const en = {
  ...commonTranslations.en,
  ...specialtyTranslations.en,
  ...doctorTranslations.en,
};

export type TranslationKey = keyof typeof en;

const es: Record<TranslationKey, string> = {
  ...commonTranslations.es,
  ...specialtyTranslations.es,
  ...doctorTranslations.es,
};

export const translations = { en, es };
export type Language = keyof typeof translations;
