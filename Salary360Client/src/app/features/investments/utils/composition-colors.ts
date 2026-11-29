const COMPOSITION_COLORS: Record<string, string> = {
  FixedIncome: '#0ea5e9',
  VariableIncome: '#8b5cf6',
  Pension: '#14b8a6',
  Treasury: '#3b82f6',
  Savings: '#22c55e',
  Stocks: '#a855f7',
  RealEstateFunds: '#f59e0b',
  Funds: '#6366f1',
  Crypto: '#ec4899',
  Other: '#94a3b8',
};

const FALLBACK_COLOR = '#cbd5e1';

export function compositionColor(key: string): string {
  return COMPOSITION_COLORS[key] ?? FALLBACK_COLOR;
}