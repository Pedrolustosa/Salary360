import { AttentionSeverity } from '../enums/attention-severity.enum';

export type AlertCategory =
  | 'Salary'
  | 'Allocation'
  | 'Expenses'
  | 'Goals'
  | 'Financing'
  | 'Investments';

export interface AttentionItem {
  code: string;
  severity: AttentionSeverity;
  order: number;
  params: Record<string, unknown>;
  referenceKey: string;
  category: AlertCategory;
  module: string | null;
  linkHint: string | null;
}