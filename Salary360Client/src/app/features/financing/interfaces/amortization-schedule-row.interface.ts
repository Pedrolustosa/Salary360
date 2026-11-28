export interface AmortizationScheduleRow {
  number: number;
  year: number | null;
  month: number | null;
  amortization: number;
  interest: number;
  insurance: number;
  fee: number;
  extraAmount: number;
  totalInstallment: number;
  closingBalance: number;
}
