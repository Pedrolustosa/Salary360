import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../api/api-error';
import { CategoryColor } from '../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../shared/enums/category-icon.enum';
import { InvestmentClass } from './enums/investment-class.enum';
import { InvestmentListStatus } from './enums/investment-list-status.enum';
import { InvestmentType } from './enums/investment-type.enum';
import { MovementKind } from './enums/movement-kind.enum';
import { SaveInvestmentRequest } from './interfaces/save-investment-request.interface';
import { InvestmentService } from './investment.service';

describe('InvestmentService', () => {
  let service: InvestmentService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/investments`;

  const investmentRequest: SaveInvestmentRequest = {
    name: 'Tesouro Selic',
    type: InvestmentType.Treasury,
    institution: 'Broker',
    colorKey: CategoryColor.Teal,
    iconKey: CategoryIcon.Banknotes,
    notes: null,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(InvestmentService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('should list investments with filters and skip the error toast', () => {
    service
      .list({
        status: InvestmentListStatus.Archived,
        type: InvestmentType.Stocks,
        class: InvestmentClass.VariableIncome,
        page: 2,
        pageSize: 6,
      })
      .subscribe();
    const req = controller.expectOne(
      `${base}?status=Archived&page=2&pageSize=6&type=Stocks&class=VariableIncome`,
    );
    expect(req.request.method).toBe('GET');
    expect(req.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    req.flush({ items: [], page: 2, pageSize: 6, totalCount: 0 });
  });

  it('should list investments with defaults', () => {
    service.list({ status: InvestmentListStatus.Active }).subscribe();
    const req = controller.expectOne(`${base}?status=Active&page=1&pageSize=12`);
    req.flush({ items: [], page: 1, pageSize: 12, totalCount: 0 });
  });

  it('should load overview series projection and detail', () => {
    service.overview().subscribe();
    controller.expectOne(`${base}/overview`).flush({});

    service.series({ fromYear: 2025, fromMonth: 1, toYear: 2025, toMonth: 12 }).subscribe();
    controller.expectOne(`${base}/series?fromYear=2025&fromMonth=1&toYear=2025&toMonth=12`).flush([]);

    service
      .projection({ annualRatePercent: 10, horizonMonths: 12, investmentId: 'i1', monthlyContribution: 100 })
      .subscribe();
    controller
      .expectOne(`${base}/projection?annualRatePercent=10&horizonMonths=12&investmentId=i1&monthlyContribution=100`)
      .flush({});

    service.get('i1').subscribe();
    controller.expectOne(`${base}/i1`).flush({});
  });

  it('should create update delete and archive with changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    service.create(investmentRequest).subscribe();
    const create = controller.expectOne(base);
    expect(create.request.method).toBe('POST');
    create.flush({});

    service.update('i1', investmentRequest).subscribe();
    const update = controller.expectOne(`${base}/i1`);
    expect(update.request.method).toBe('PUT');
    update.flush({});

    service.setArchived('i1', true).subscribe();
    const archive = controller.expectOne(`${base}/i1/archived`);
    expect(archive.request.method).toBe('PATCH');
    expect(archive.request.body).toEqual({ isArchived: true });
    archive.flush({});

    service.delete('i1').subscribe();
    const remove = controller.expectOne(`${base}/i1`);
    expect(remove.request.method).toBe('DELETE');
    remove.flush({ id: 'i1', unlinkedAllocationLines: 0 });

    expect(changes).toBe(4);
  });

  it('should list movements with the kind filter', () => {
    service.listMovements('i1', { kind: MovementKind.Contribution, page: 3, pageSize: 5 }).subscribe();
    const req = controller.expectOne(`${base}/i1/movements?page=3&pageSize=5&kind=Contribution`);
    expect(req.request.method).toBe('GET');
    req.flush({ items: [], page: 3, pageSize: 5, totalCount: 0 });
  });

  it('should add update and delete movements with changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));
    const body = { kind: MovementKind.Contribution, amount: 100, year: 2026, month: 11, note: null };

    service.addMovement('i1', body).subscribe();
    const add = controller.expectOne(`${base}/i1/movements`);
    expect(add.request.method).toBe('POST');
    add.flush({});

    service.updateMovement('i1', 'm1', body).subscribe();
    const update = controller.expectOne(`${base}/i1/movements/m1`);
    expect(update.request.method).toBe('PUT');
    update.flush({});

    service.deleteMovement('i1', 'm1').subscribe();
    const remove = controller.expectOne(`${base}/i1/movements/m1`);
    expect(remove.request.method).toBe('DELETE');
    remove.flush(null);

    expect(changes).toBe(3);
  });

  it('should list set and delete valuations with changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    service.listValuations('i1', { page: 1, pageSize: 10 }).subscribe();
    const list = controller.expectOne(`${base}/i1/valuations?page=1&pageSize=10`);
    expect(list.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    list.flush({ items: [], page: 1, pageSize: 10, totalCount: 0 });

    service.setValuation('i1', { year: 2026, month: 11, marketValue: 1500 }).subscribe();
    const set = controller.expectOne(`${base}/i1/valuations`);
    expect(set.request.method).toBe('PUT');
    set.flush({});

    service.deleteValuation('i1', 'v1').subscribe();
    const remove = controller.expectOne(`${base}/i1/valuations/v1`);
    expect(remove.request.method).toBe('DELETE');
    remove.flush(null);

    expect(changes).toBe(2);
  });
});
