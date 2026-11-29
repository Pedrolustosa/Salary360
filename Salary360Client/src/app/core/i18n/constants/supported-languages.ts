import { LanguageCode } from '../enums/language-code.enum';

export const SUPPORTED_LANGUAGES = [
  { code: LanguageCode.PtBr, label: 'Português', flag: 'br' },
  { code: LanguageCode.EnUs, label: 'English', flag: 'us' },
  { code: LanguageCode.EsEs, label: 'Español', flag: 'es' },
] as const;
