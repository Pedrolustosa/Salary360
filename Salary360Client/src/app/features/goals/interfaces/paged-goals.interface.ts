import { GoalListItem } from './goal-list-item.interface';

export interface PagedGoals {
  items: GoalListItem[];
  page: number;
  pageSize: number;
  totalCount: number;
}