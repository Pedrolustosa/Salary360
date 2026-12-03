import enUs from '../../../../public/i18n/en-US.json';
import esEs from '../../../../public/i18n/es-ES.json';
import ptBr from '../../../../public/i18n/pt-BR.json';
import { ALERT_CODE_ROUTES } from './constants/alert-routes';

describe('alerts i18n', () => {
  it('should have matching alert code keys across locales', () => {
    const codes = Object.keys(ptBr.alerts.codes).sort();
    expect(Object.keys(enUs.alerts.codes).sort()).toEqual(codes);
    expect(Object.keys(esEs.alerts.codes).sort()).toEqual(codes);
    expect(codes).toEqual(Object.keys(ALERT_CODE_ROUTES).sort());
  });

  it('should translate alert error codes and the email notice in every locale', () => {
    const codes = ['invalid_snooze_days', 'invalid_lead_days', 'invalid_language', 'invalid_severity', 'invalid_category', 'alert_not_found', 'evaluate_too_soon'];
    const fieldCodes = ['invalid_snooze_days', 'invalid_lead_days', 'invalid_language', 'invalid_severity', 'invalid_category'];
    for (const locale of [ptBr, enUs, esEs]) {
      for (const code of codes) expect(locale.errors.codes[code as keyof typeof locale.errors.codes]).toEqual(expect.any(String));
      for (const code of fieldCodes) expect(locale.errors.fields[code as keyof typeof locale.errors.fields]).toEqual(expect.any(String));
      expect(locale.alerts.states.allClear).toEqual(expect.any(String));
      expect(locale.alerts.preferences.emailNotice).toEqual(expect.any(String));
    }
  });
});
