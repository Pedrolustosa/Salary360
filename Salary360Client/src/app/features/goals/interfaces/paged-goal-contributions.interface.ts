import { GoalContribution } from './goal-contribution.interface';

export interface PagedGoalContributions {
  items: GoalContribution[];
  page: number;
  pageSize: number;
  totalCount: number;
}