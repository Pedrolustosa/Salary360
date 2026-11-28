import { GoalListStatus } from '../enums/goal-list-status.enum';
import { GoalType } from '../enums/goal-type.enum';

export interface ListGoalsQuery {
  status: GoalListStatus;
  type?: GoalType | null;
  page?: number;
  pageSize?: number;
}