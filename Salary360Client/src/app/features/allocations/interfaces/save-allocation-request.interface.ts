import { AllocationLineInput } from './allocation-line-input.interface';

export interface SaveAllocationRequest {
  year: number;
  month: number;
  lines: AllocationLineInput[];
}