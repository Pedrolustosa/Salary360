export type RateInputKind = 'Monthly' | 'Annual';

export interface RateInputValue {
  percent: number | null;
  kind: RateInputKind;
}
