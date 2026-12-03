import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { Subject, of, throwError } from 'rxjs';
import { ProfileIndicators } from '../../../financial-profile/interfaces/profile-indicators.interface';
import { FinancialProfileService } from '../../../financial-profile/services/financial-profile.service';
import { createProfileIndicators } from '../../testing/dashboard-fixtures';
import { DashboardProfileGoalsCard } from './dashboard-profile-goals-card';

describe('DashboardProfileGoalsCard', () => {
  let fixture: ComponentFixture<DashboardProfileGoalsCard>;
  const api = { indicators: vi.fn<() => ReturnType<FinancialProfileService['indicators']>>() };

  interface Internals {
    text: (status: string | null, state: string) => string;
    load: () => void;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    api.indicators.mockReturnValue(of(createProfileIndicators()));
    await TestBed.configureTestingModule({
      imports: [DashboardProfileGoalsCard],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        { provide: FinancialProfileService, useValue: api },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardProfileGoalsCard);
  });

  it('renders the loading skeleton before the response arrives', () => {
    const pending = new Subject<ProfileIndicators>();
    api.indicators.mockReturnValue(pending.asObservable());
    fixture.detectChanges();
    expect(root().querySelector('app-skeleton')).not.toBeNull();
    pending.complete();
  });

  it('renders indicator rows after a successful load', async () => {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
    const text = root().textContent as string;
    expect(api.indicators).toHaveBeenCalled();
    expect(text).toContain('financialProfile.indicators.reserve');
    expect(text).toContain('financialProfile.indicators.savings');
    expect(text).toContain('financialProfile.indicators.adherence');
    expect(text).toContain('financialProfile.status.Below');
    expect(text).toContain('financialProfile.indicators.ready');
    expect(root().querySelector('a[href="/financial-profile"]')).not.toBeNull();
  });

  it('renders insufficient-data keys when the indicator state requires it', async () => {
    api.indicators.mockReturnValue(
      of(
        createProfileIndicators({
          emergencyReserve: {
            state: 'InsufficientData',
            actual: null,
            target: 6,
            status: null,
          },
          budgetAdherence: {
            state: 'InsufficientData',
            groups: [],
            unclassifiedCategoryIds: [],
          },
        }),
      ),
    );
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(root().textContent).toContain('financialProfile.states.insufficientData');
    expect(internals().text(null, 'InsufficientData')).toBe('financialProfile.states.insufficientData');
    expect(internals().text('OnTarget', 'Ready')).toBe('financialProfile.status.OnTarget');
  });

  it('renders the error retry control and reloads on click', async () => {
    api.indicators.mockReturnValueOnce(throwError(() => new Error('fail')));
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(root().textContent).toContain('financialProfile.states.retry');
    api.indicators.mockReturnValue(of(createProfileIndicators()));
    (root().querySelector('button') as HTMLButtonElement).click();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(api.indicators).toHaveBeenCalledTimes(2);
    expect(root().textContent).toContain('financialProfile.indicators.reserve');
  });
});
