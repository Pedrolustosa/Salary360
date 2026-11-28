import { AllocationLine } from './allocation-line.interface';

export interface SalaryAllocation {
  id: string;
  year: number;
  month: number;
  totalReserve: number;
  totalInvestment: number;
  totalAllocated: number;
  lines: AllocationLine[];
  createdAtUtc: string;
  updatedAtUtc: string;
}