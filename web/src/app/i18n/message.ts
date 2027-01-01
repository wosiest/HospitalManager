import { TranslationKey } from './translations';

export type Message = string | { key: TranslationKey; params?: Record<string, string> };