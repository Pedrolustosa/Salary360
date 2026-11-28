import { ContributionKind } from '../enums/contribution-kind.enum';

export interface ListContributionsQuery {
  kind?: ContributionKind | null;
  page?: number;
  pageSize?: number;
}