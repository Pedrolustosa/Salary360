import { IconName } from '../../../shared/icon-paths';
import { InvestmentType } from '../../../core/investments/enums/investment-type.enum';

const INVESTMENT_TYPE_ICONS: Record<InvestmentType, IconName> = {
  [InvestmentType.FixedIncome]: 'banknotes',
  [InvestmentType.Treasury]: 'building-library',
  [InvestmentType.Savings]: 'archive-box',
  [InvestmentType.Stocks]: 'arrow-trending-up',
  [InvestmentType.RealEstateFunds]: 'home',
  [InvestmentType.Funds]: 'chart-bar',
  [InvestmentType.Crypto]: 'sparkles',
  [InvestmentType.Pension]: 'shield-check',
  [InvestmentType.Other]: 'ellipsis-horizontal',
};

export function investmentTypeIcon(type: InvestmentType | string | null | undefined): IconName {
  return INVESTMENT_TYPE_ICONS[type as InvestmentType] ?? 'ellipsis-horizontal';
}