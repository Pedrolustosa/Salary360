export interface IncomeCommitment {
  netSalary: number | null;
  firstInstallment: number | null;
  commitmentPercent: number | null;
  recommendedLimitPercent: number;
  exceedsRecommended: boolean | null;
}
