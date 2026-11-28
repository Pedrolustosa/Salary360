import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../../../core/api/api-error';
import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { ContributionKind } from '../enums/contribution-kind.enum';
import { GoalListStatus } from '../enums/goal-list-status.enum';
import { GoalType } from '../enums/goal-type.enum';
import { SaveGoalRequest } from '../interfaces/save-goal-request.interface';
import { GoalService } from './goal.service';

describe('GoalService', () => {
  let service: GoalService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/goals`;

  const goalRequest: SaveGoalRequest = {
    name: 'Trip',
    type: GoalType.Travel,
    targetAmount: 5000,
    initialAmount: 0,
    deadlineYear: 2027,
    deadlineMonth: 12,
    colorKey: CategoryColor.Blue,
    iconKey: CategoryIcon.Sparkles,
    notes: null,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(GoalService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('should list goals with filters and skip the error toast', () => {
    service.list({ status: GoalListStatus.Completed, type: GoalType.Travel, page: 2, pageSize: 6 }).subscribe();
    const req = controller.expectOne(`${base}?status=Completed&page=2&pageSize=6&type=Travel`);
    expect(req.request.method).toBe('GET');
    expect(req.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    req.flush({ items: [], page: 2, pageSize: 6, totalCount: 0 });
  });

  it('should list goals with defaults', () => {
    service.list({ status: GoalListStatus.Active }).subscribe();
    const req = controller.expectOne(`${base}?status=Active&page=1&pageSize=12`);
    req.flush({ items: [], page: 1, pageSize: 12, totalCount: 0 });
  });

  it('should load the overview and a goal detail', () => {
    service.overview().subscribe();
    controller.expectOne(`${base}/overview`).flush({});
    service.get('g1').subscribe();
    controller.expectOne(`${base}/g1`).flush({});
  });

  it('should create update delete and archive with changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    service.create(goalRequest).subscribe();
    const create = controller.expectOne(base);
    expect(create.request.method).toBe('POST');
    create.flush({});

    service.update('g1', goalRequest).subscribe();
    const update = controller.expectOne(`${base}/g1`);
    expect(update.request.method).toBe('PUT');
    update.flush({});

    service.setArchived('g1', true).subscribe();
    const archive = controller.expectOne(`${base}/g1/archived`);
    expect(archive.request.method).toBe('PATCH');
    expect(archive.request.body).toEqual({ isArchived: true });
    archive.flush({});

    service.delete('g1').subscribe();
    const remove = controller.expectOne(`${base}/g1`);
    expect(remove.request.method).toBe('DELETE');
    remove.flush({ id: 'g1', unlinkedAllocationLines: 0 });

    expect(changes).toBe(4);
  });

  it('should list contributions with the kind filter', () => {
    service.listContributions('g1', { kind: ContributionKind.Deposit, page: 3, pageSize: 5 }).subscribe();
    const req = controller.expectOne(`${base}/g1/contributions?page=3&pageSize=5&kind=Deposit`);
    expect(req.request.method).toBe('GET');
    req.flush({ items: [], page: 3, pageSize: 5, totalCount: 0 });
  });

  it('should add update and delete contributions with changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));
    const body = { kind: ContributionKind.Deposit, amount: 100, year: 2026, month: 11, note: null };

    service.addContribution('g1', body).subscribe();
    const add = controller.expectOne(`${base}/g1/contributions`);
    expect(add.request.method).toBe('POST');
    add.flush({});

    service.updateContribution('g1', 'c1', body).subscribe();
    const update = controller.expectOne(`${base}/g1/contributions/c1`);
    expect(update.request.method).toBe('PUT');
    update.flush({});

    service.deleteContribution('g1', 'c1').subscribe();
    const remove = controller.expectOne(`${base}/g1/contributions/c1`);
    expect(remove.request.method).toBe('DELETE');
    remove.flush(null);

    expect(changes).toBe(3);
  });
});