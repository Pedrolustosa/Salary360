import { PortfolioCompositionSlice } from './portfolio-composition-slice.interface';
import { PortfolioHoldingShare } from './portfolio-holding-share.interface';
import { PortfolioInsight } from './portfolio-insight.interface';

export interface PortfolioOverview {
  investmentCount: number;
  totalNetInvested: number;
  totalCurrentValue: number;
  totalResult: number;
  returnPercent: number | null;
  isEstimatedFromCost: boolean;
  byClass: PortfolioCompositionSlice[];
  byType: PortfolioCompositionSlice[];
  holdings: PortfolioHoldingShare[];
  contributedThisMonth: number;
  plannedThisMonth: number;
  realReturnPercent: number | null;
  inflationAvailable: boolean;
  insights: PortfolioInsight[];
}