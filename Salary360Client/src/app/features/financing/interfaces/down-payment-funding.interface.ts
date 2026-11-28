import { GoalPace } from '../../goals/enums/goal-pace.enum';

export interface DownPaymentFunding {
  goalId: string | null;
  goalName: string | null;
  downPayment: number;
  savedAmount: number;
  gap: number;
  hasGoal: boolean;
  pace: GoalPace | null;
  paceCoversDeadline: boolean;
}
