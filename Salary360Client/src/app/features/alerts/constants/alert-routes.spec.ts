import { AlertCategory } from '../enums/alert-category.enum';
import { AlertSeverity } from '../enums/alert-severity.enum';
import { AlertStatus } from '../enums/alert-status.enum';
import { Alert } from '../interfaces/alert.interface';
import { ALERT_CODE_ROUTES, alertRoute } from './alert-routes';

describe('alertRoute', () => {
  it('should map every alert code', () => {
    for (const code of Object.keys(ALERT_CODE_ROUTES)) {
      expect(alertRoute(sample(code))).toBeTruthy();
    }
  });

  it('should open the goal and the investment when an id is present', () => {
    expect(alertRoute(sample('goal_behind', { id: 'goal-1' }))).toBe('/goals/goal-1');
    expect(alertRoute(sample('investment_valuation_pending', { id: 'inv-1' }))).toBe('/investments/inv-1');
    expect(alertRoute(sample('salary_missing_for_month'))).toBe('/salaries/new');
    expect(alertRoute(sample('unknown_code'))).toBeNull();
  });

  function sample(code: string, params: Record<string, unknown> = {}): Alert {
    return {
      id: '1',
      code,
      category: AlertCategory.Expenses,
      severity: AlertSeverity.Warning,
      status: AlertStatus.Active,
      params,
      competenceYear: 2026,
      competenceMonth: 12,
      createdAtUtc: '2026-12-03T12:00:00Z',
      updatedAtUtc: '2026-12-03T12:00:00Z',
      readAtUtc: null,
      snoozedUntilUtc: null,
      dismissedAtUtc: null,
      resolvedAtUtc: null,
      isUnread: true,
    };
  }
});
