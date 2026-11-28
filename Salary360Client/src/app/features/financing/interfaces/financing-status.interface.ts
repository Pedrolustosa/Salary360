export interface FinancingStatus {
  paidInstallments: number;
  remainingInstallments: number;
  outstandingBalance: number;
  nextInstallmentAmount: number | null;
  nextInstallmentYear: number | null;
  nextInstallmentMonth: number | null;
  totalPaid: number;
  remainingInterest: number;
  estimatedEndYear: number | null;
  estimatedEndMonth: number | null;
  extrasInterestSaved: number | null;
}
