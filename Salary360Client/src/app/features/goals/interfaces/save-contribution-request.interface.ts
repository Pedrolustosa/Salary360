import { ContributionKind } from '../enums/contribution-kind.enum';

export interface SaveContributionRequest {
  kind: ContributionKind;
  amount: number;
  year: number;
  month: number;
  note: string | null;
}