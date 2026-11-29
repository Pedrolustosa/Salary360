import { AllocationLineType } from '../enums/allocation-line-type.enum';

export interface AllocationLineInput {
  name: string;
  type: AllocationLineType;
  amount: number;
  goalId: string | null;
  investmentId: string | null;
}