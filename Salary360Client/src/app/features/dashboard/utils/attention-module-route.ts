const ROUTES: Record<string, string> = {
  salaries: '/salaries',
  allocations: '/allocations',
  expenses: '/expenses',
  goals: '/goals',
  investments: '/investments',
  financing: '/financing',
};

export function attentionModuleRoute(module: string | null): string | null {
  if (!module) return null;
  return ROUTES[module] ?? null;
}