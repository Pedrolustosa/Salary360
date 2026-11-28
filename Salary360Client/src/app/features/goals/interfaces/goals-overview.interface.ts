import { GoalPace } from '../enums/goal-pace.enum';

export interface GoalsOverview {
  totalTarget: number;
  totalSaved: number;
  overallProgress: number;
  requiredMonthlyTotal: number;
  plannedThisMonthTotal: number;
  paceCounts: Partial<Record<GoalPace, number>>;
  netAmount: number | null;
  requiredPercentOfNet: number | null;
}