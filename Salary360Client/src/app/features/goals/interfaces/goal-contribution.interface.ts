import { ContributionKind } from '../enums/contribution-kind.enum';

export interface GoalContribution {
  id: string;
  kind: ContributionKind;
  amount: number;
  year: number;
  month: number;
  note: string | null;
  createdAtUtc: string;
}