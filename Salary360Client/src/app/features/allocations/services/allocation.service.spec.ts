import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { AllocationLineType } from '../enums/allocation-line-type.enum';
import { AllocationService } from './allocation.service';

describe('AllocationService', () => {
  let service: AllocationService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/allocations`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(AllocationService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('should get the allocation for a competence', () => {
    let result: unknown = 'unset';
    service.get(2026, 11).subscribe((value) => (result = value));
    const req = controller.expectOne(`${base}?year=2026&month=11`);
    expect(req.request.method).toBe('GET');
    req.flush(null);
    expect(result).toBeNull();
  });

  it('should save and emit changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    service
      .save({
        year: 2026,
        month: 11,
        lines: [{ name: 'Reserve', type: AllocationLineType.Reserve, amount: 100, goalId: null, investmentId: null }],
      })
      .subscribe();
    const req = controller.expectOne(base);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body.lines.length).toBe(1);
    req.flush({});

    expect(changes).toBe(1);
  });

  it('should copy between competences and emit changed$', () => {
    let changes = 0;
    service.changed$.subscribe(() => (changes += 1));

    service.copy({ fromYear: 2026, fromMonth: 10, toYear: 2026, toMonth: 11 }).subscribe();
    const req = controller.expectOne(`${base}/copy`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ fromYear: 2026, fromMonth: 10, toYear: 2026, toMonth: 11 });
    req.flush({ copiedLines: 2, droppedGoalLinks: 0 });

    expect(changes).toBe(1);
  });
});