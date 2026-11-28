import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../../../core/api/api-error';
import { AmortizationSystem } from '../enums/amortization-system.enum';
import { FinancedAssetType } from '../enums/financed-asset-type.enum';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { SimulateFinancingRequest } from '../interfaces/simulate-financing-request.interface';
import { FinancingService } from './financing.service';

describe('FinancingService', () => {
  let service: FinancingService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/financing`;

  const request: SimulateFinancingRequest = {
    assetType: FinancedAssetType.Property,
    assetValue: 500000,
    downPayment: 100000,
    termMonths: 360,
    systems: [AmortizationSystem.Sac, AmortizationSystem.Price],
    rateKind: RateKind.Annual,
    ratePercent: 9.5,
    insurancePercentPerMonth: 0.05,
    monthlyFee: 25,
    includeIncomeCommitment: true,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(FinancingService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('should simulate financing and skip the error toast', () => {
    service.simulate(request).subscribe();
    const req = controller.expectOne(`${base}/simulate`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    expect(req.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    req.flush({
      assetValue: 500000,
      downPayment: 100000,
      financedAmount: 400000,
      upfrontCosts: 0,
      systems: [],
      comparison: null,
      insights: [],
      incomeCommitment: null,
    });
  });

  it('should list asset profiles and skip the error toast', () => {
    service.listAssetProfiles().subscribe();
    const req = controller.expectOne(`${base}/asset-profiles`);
    expect(req.request.method).toBe('GET');
    expect(req.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    req.flush([]);
  });

  it('should store and clear a draft', () => {
    const result = {
      assetValue: 500000,
      downPayment: 100000,
      financedAmount: 400000,
      upfrontCosts: 0,
      systems: [],
      comparison: null,
      insights: [],
      incomeCommitment: null,
    };
    service.storeDraft(request, result);
    expect(service.draft()).toEqual(request);
    expect(service.draftSimulation()).toEqual(result);
    service.clearDraft();
    expect(service.draft()).toBeNull();
    expect(service.draftSimulation()).toBeNull();
  });

  it('should list plans and load overview without error toast', () => {
    service.listPlans().subscribe();
    const listReq = controller.expectOne(`${base}/plans`);
    expect(listReq.request.method).toBe('GET');
    expect(listReq.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    listReq.flush([]);

    service.overview().subscribe();
    const overviewReq = controller.expectOne(`${base}/overview`);
    expect(overviewReq.request.method).toBe('GET');
    expect(overviewReq.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    overviewReq.flush({
      totalOutstandingBalance: 0,
      nextInstallmentsTotal: 0,
      percentOfNetSalary: null,
      netSalary: null,
      contractedPlansCount: 0,
    });
  });

  it('should create a plan and emit changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    const payload = {
      name: 'Apt',
      assetType: FinancedAssetType.Property,
      assetValue: 500000,
      downPayment: 100000,
      termMonths: 360,
      downPaymentGoalId: null,
      notes: null,
    };

    service.createPlan(payload).subscribe();
    const req = controller.expectOne(`${base}/plans`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    expect(req.request.context.get(SKIP_ERROR_TOAST)).not.toBe(true);
    req.flush({
      id: 'p1',
      name: 'Apt',
      assetType: FinancedAssetType.Property,
      assetValue: 500000,
      downPayment: 100000,
      termMonths: 360,
      status: FinancingPlanStatus.Planning,
      proposalCount: 0,
      contractedProposalId: null,
      downPaymentGoalId: null,
      updatedAtUtc: '2026-01-01T00:00:00Z',
    });
    expect(changes).toBe(1);
  });

  it('should contract a plan and sync expenses with changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    service
      .contract('p1', {
        proposalId: 'pr1',
        firstInstallmentYear: 2026,
        firstInstallmentMonth: 3,
      })
      .subscribe();
    const contractReq = controller.expectOne(`${base}/plans/p1/contract`);
    expect(contractReq.request.method).toBe('POST');
    contractReq.flush({
      id: 'p1',
      name: 'Apt',
      assetType: FinancedAssetType.Property,
      assetValue: 500000,
      downPayment: 100000,
      termMonths: 360,
      downPaymentGoalId: null,
      notes: null,
      status: FinancingPlanStatus.Contracted,
      contractedProposalId: 'pr1',
      firstInstallmentYear: 2026,
      firstInstallmentMonth: 3,
      proposals: [],
      extraPayments: [],
      createdAtUtc: '2026-01-01T00:00:00Z',
      updatedAtUtc: '2026-01-01T00:00:00Z',
    });

    service.syncExpenses('p1').subscribe();
    const syncReq = controller.expectOne(`${base}/plans/p1/sync-expenses`);
    expect(syncReq.request.method).toBe('POST');
    syncReq.flush({ created: 2, updated: 1, ignored: 0 });

    expect(changes).toBe(2);
  });
});
