import { AllocationLineType } from '../enums/allocation-line-type.enum';

export interface AllocationLine {
  id: string;
  name: string;
  type: AllocationLineType;
  amount: number;
  order: number;
  goalId: string | null;
  goalName: string | null;
  investmentId: string | null;
  investmentName: string | null;
}