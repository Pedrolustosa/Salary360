import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../../../core/api/api-error';
import { DashboardService } from './dashboard.service';

describe('DashboardService', () => {
  let service: DashboardService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/dashboard`;
  const allocations = `${environment.apiUrl}/allocations`;
  const goals = `${environment.apiUrl}/goals`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(DashboardService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  function expectSkipToast(req: { request: { context: { get(token: unknown): boolean } } }): void {
    expect(req.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
  }

  it('should load availability summary cash flow and expenses with skip toast', () => {
    service.availability(2026, 11).subscribe();
    const availability = controller.expectOne(`${base}/availability?year=2026&month=11`);
    expect(availability.request.method).toBe('GET');
    expectSkipToast(availability);
    availability.flush({ hasSalary: true });

    service.summary(2026, 11).subscribe();
    const summary = controller.expectOne(`${base}/summary?year=2026&month=11`);
    expectSkipToast(summary);
    summary.flush({});

    service.cashFlow(2026, 11, 12).subscribe();
    const cashFlow = controller.expectOne(`${base}/cash-flow?endYear=2026&endMonth=11&months=12`);
    expectSkipToast(cashFlow);
    cashFlow.flush({ points: [] });

    service.expensesByCategory(2026, 11, 5).subscribe();
    const categories = controller.expectOne(`${base}/expenses-by-category?year=2026&month=11&top=5`);
    expectSkipToast(categories);
    categories.flush({ slices: [] });
  });

  it('should load goals financing investments and upcoming', () => {
    service.goals(3).subscribe();
    const goalsReq = controller.expectOne(`${base}/goals?limit=3`);
    expectSkipToast(goalsReq);
    goalsReq.flush({ items: [] });

    service.financing().subscribe();
    const financing = controller.expectOne(`${base}/financing`);
    expectSkipToast(financing);
    financing.flush({ plans: [] });

    service.investments().subscribe();
    const investments = controller.expectOne(`${base}/investments`);
    expectSkipToast(investments);
    investments.flush({ items: [] });

    service.upcoming(15).subscribe();
    const upcoming = controller.expectOne(`${base}/upcoming?days=15`);
    expectSkipToast(upcoming);
    upcoming.flush({ items: [] });
  });

  it('should load attention and map allocation totals', () => {
    service.attention(2026, 11).subscribe();
    const attention = controller.expectOne(`${base}/attention?year=2026&month=11`);
    expectSkipToast(attention);
    attention.flush({ items: [] });

    let totals: unknown = 'unset';
    service.allocationTotals(2026, 11).subscribe((value) => (totals = value));
    const allocation = controller.expectOne(`${allocations}?year=2026&month=11`);
    expectSkipToast(allocation);
    allocation.flush({ totalReserve: 100, totalInvestment: 50, totalAllocated: 150, extra: true });
    expect(totals).toEqual({ totalReserve: 100, totalInvestment: 50, totalAllocated: 150 });

    let empty: unknown = 'unset';
    service.allocationTotals(2025, 1).subscribe((value) => (empty = value));
    const none = controller.expectOne(`${allocations}?year=2025&month=1`);
    none.flush(null);
    expect(empty).toBeNull();
  });

  it('should map goals overview', () => {
    let overview: unknown = 'unset';
    service.goalsOverview().subscribe((value) => (overview = value));
    const req = controller.expectOne(`${goals}/overview`);
    expectSkipToast(req);
    req.flush({ totalSaved: 1200, extra: true });
    expect(overview).toEqual({ totalSaved: 1200 });
  });
});