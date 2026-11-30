import enUs from '../../../../public/i18n/en-US.json';
import esEs from '../../../../public/i18n/es-ES.json';
import ptBr from '../../../../public/i18n/pt-BR.json';

const INSIGHT_KEYS = [
  'negative_month_return',
  'portfolio_concentration',
  'single_class_portfolio',
  'no_contribution_this_month',
  'contribution_below_planned',
  'contribution_streak',
] as const;

function flattenKeys(value: unknown, prefix = ''): string[] {
  if (value === null || typeof value !== 'object' || Array.isArray(value)) {
    return prefix ? [prefix] : [];
  }
  return Object.entries(value as Record<string, unknown>).flatMap(([key, child]) =>
    flattenKeys(child, prefix ? `${prefix}.${key}` : key),
  );
}

describe('investments i18n keys', () => {
  const locales = [
    { name: 'pt-BR', json: ptBr },
    { name: 'en-US', json: enUs },
    { name: 'es-ES', json: esEs },
  ] as const;

  const referenceKeys = flattenKeys(enUs.investments).sort();

  for (const locale of locales) {
    it(`should keep investments key parity in ${locale.name}`, () => {
      expect(flattenKeys(locale.json.investments).sort()).toEqual(referenceKeys);
    });

    it(`should include all insight keys in ${locale.name}`, () => {
      for (const key of INSIGHT_KEYS) {
        expect(locale.json.investments.insights[key as keyof typeof locale.json.investments.insights]).toBeTruthy();
      }
    });

    it(`should include investments nav and permission labels in ${locale.name}`, () => {
      expect(locale.json.nav.investments).toBeTruthy();
      expect(locale.json.permissions.resources.Investments).toBeTruthy();
    });

    it(`should include real return and inflation keys in ${locale.name}`, () => {
      expect(locale.json.investments.stats.realReturn).toBeTruthy();
      expect(locale.json.investments.inflation.unavailable).toBeTruthy();
    });
  }
});
