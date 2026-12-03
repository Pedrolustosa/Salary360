import { Alert } from '../interfaces/alert.interface';

const MODULE_ROUTES: Record<string, string> = {
  salaries: '/salaries',
  allocations: '/allocations',
  expenses: '/expenses',
  goals: '/goals',
  investments: '/investments',
  financing: '/financing',
};

export const ALERT_CODE_ROUTES: Record<string, string> = {
  salary_missing_for_month: '/salaries/new',
  allocation_missing: '/allocations',
  allocation_deficit: '/allocations',
  allocation_surplus: '/allocations',
  expenses_overdue: '/expenses',
  expenses_above_net: '/expenses',
  expense_due_soon: '/expenses',
  goal_behind: '/goals',
  goal_overdue: '/goals',
  goal_pending_contribution: '/goals',
  installment_this_month: '/financing',
  installment_above_limit: '/financing',
  no_investment_contribution: '/investments',
  portfolio_concentration: '/investments',
  investment_valuation_pending: '/investments',
  emergency_reserve_below: '/financial-profile',
  savings_rate_below: '/financial-profile',
};

export function alertRoute(alert: Alert): string | null {
  const fromCode = ALERT_CODE_ROUTES[alert.code];
  if (!fromCode) return null;

  const id = alert.params['id'];
  if (typeof id === 'string' && fromCode === '/goals') return `/goals/${id}`;
  if (typeof id === 'string' && fromCode === '/investments') return `/investments/${id}`;

  if (alert.code === 'salary_missing_for_month') return '/salaries/new';

  const categoryModule = alert.category.toLowerCase();
  return MODULE_ROUTES[categoryModule] ?? fromCode;
}