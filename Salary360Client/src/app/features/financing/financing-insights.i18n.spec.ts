import enUs from '../../../../public/i18n/en-US.json';
import esEs from '../../../../public/i18n/es-ES.json';
import ptBr from '../../../../public/i18n/pt-BR.json';

const INSIGHT_KEYS = [
  'sac_cheaper_total',
  'price_cheaper_total',
  'price_lower_first_installment',
  'sac_crossover_month',
  'installment_above_limit',
  'extra_saves_interest',
  'down_payment_gap',
  'best_proposal_by_cet',
  'proposals_not_comparable',
] as const;

describe('financing insight i18n keys', () => {
  const locales = [
    { name: 'pt-BR', json: ptBr },
    { name: 'en-US', json: enUs },
    { name: 'es-ES', json: esEs },
  ] as const;

  for (const locale of locales) {
    it(`should include all insight keys in ${locale.name}`, () => {
      for (const key of INSIGHT_KEYS) {
        expect(locale.json.financing.insights[key as keyof typeof locale.json.financing.insights]).toBeTruthy();
      }
    });
  }
});
