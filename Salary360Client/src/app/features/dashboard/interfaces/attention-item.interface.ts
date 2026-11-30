import { AttentionSeverity } from '../enums/attention-severity.enum';

export interface AttentionItem {
  code: string;
  severity: AttentionSeverity;
  order: number;
  params: Record<string, unknown>;
  module: string | null;
  linkHint: string | null;
}