import { TranslateService } from '@ngx-translate/core';
import { formatMoney } from '../../../core/format/money';
import { formatPercent } from '../../../core/format/percent';
import { competenceLabel } from '../../../shared/utils/competence-label';

export function formatAlertParams(
  params: Record<string, unknown>,
  locale: string,
  money: (value: number) => string = (value) => formatMoney(value, locale) || String(value),
): Record<string, string | number> {
  const result: Record<string, string | number> = {};
  for (const [key, value] of Object.entries(params)) {
    if (typeof value === 'number') {
      if (key === 'amount' || key === 'total' || key === 'net' || key === 'pending' || key === 'planned') {
        result[key] = money(value) || String(value);
      } else if (key === 'percent') {
        result[key] = formatPercent(value, locale);
      } else if (key === 'month' && typeof params['year'] === 'number') {
        result[key] = competenceLabel(params['year'] as number, value, locale);
      } else {
        result[key] = value;
      }
    } else if (typeof value === 'string') {
      result[key] = value;
    }
  }
  if (typeof params['year'] === 'number' && typeof params['month'] === 'number' && !result['month']) {
    result['month'] = competenceLabel(params['year'] as number, params['month'] as number, locale);
  }
  return result;
}

export function alertMessage(
  translate: TranslateService,
  code: string,
  params: Record<string, unknown>,
  locale: string,
  money?: (value: number) => string,
): string {
  const key = `alerts.codes.${code}`;
  return translate.instant(key, formatAlertParams(params, locale, money));
}