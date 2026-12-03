import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService, TranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { AttentionSeverity } from '../../enums/attention-severity.enum';
import { DashboardAttention } from '../../interfaces/dashboard-attention.interface';
import { DashboardAttentionCard } from './dashboard-attention-card';

describe('DashboardAttentionCard', () => {
  let fixture: ComponentFixture<DashboardAttentionCard>;

  interface Internals {
    severityClass: (severity: AttentionSeverity) => string;
    message: (item: DashboardAttention['items'][number]) => string;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardAttentionCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardAttentionCard);
    const translate = TestBed.inject(TranslateService);
    translate.setTranslation('pt-BR', {
      dashboard: {
        attention: {
          codes: {
            salary_missing_for_month: 'Sem salário em {{month}}',
            allocation_deficit: 'Falta {{amount}}',
          },
        },
      },
    });
    translate.use('pt-BR');
  });

  it('should show loading', () => {
    fixture.componentRef.setInput('loading', true);
    fixture.detectChanges();
    expect(root().querySelector('app-skeleton')).not.toBeNull();
  });

  it('should show error', () => {
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.states.error');
  });

  it('should show empty', () => {
    fixture.componentRef.setInput('data', { items: [] });
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.attention.empty');
  });

  it('should render severity classes and translated messages', () => {
    const data: DashboardAttention = {
      items: [
        {
          code: 'salary_missing_for_month',
          severity: AttentionSeverity.Critical,
          order: 1,
          params: { year: 2026, month: 11 },
          referenceKey: 'salary_missing_for_month:2026-11',
          category: 'Salary',
          module: 'salaries',
          linkHint: null,
        },
        {
          code: 'allocation_deficit',
          severity: AttentionSeverity.Warning,
          order: 2,
          params: { amount: 250 },
          referenceKey: 'allocation_deficit:2026-11',
          category: 'Allocation',
          module: null,
          linkHint: null,
        },
      ],
    };
    fixture.componentRef.setInput('data', data);
    fixture.componentRef.setInput('competenceYear', 2026);
    fixture.componentRef.setInput('competenceMonth', 11);
    fixture.detectChanges();

    const items = root().querySelectorAll('li');
    expect(items.length).toBe(2);
    expect(items[0].className).toContain('rose');
    expect(items[1].className).toContain('amber');
    expect(internals().message(data.items[1])).toContain('250');
    expect(root().textContent).toContain('dashboard.attention.open');
    expect(root().querySelector('a[href="/salaries"]')).not.toBeNull();
  });

  it('emits retry from the error state', () => {
    const retry = vi.fn();
    fixture.componentInstance.retry.subscribe(retry);
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    (root().querySelector('button') as HTMLButtonElement).click();
    expect(retry).toHaveBeenCalled();
  });

  it('sorts items by order and styles info severity with sky classes', () => {
    const data: DashboardAttention = {
      items: [
        {
          code: 'allocation_deficit',
          severity: AttentionSeverity.Warning,
          order: 2,
          params: { amount: 10 },
          referenceKey: 'allocation_deficit:2026-11',
          category: 'Allocation',
          module: null,
          linkHint: null,
        },
        {
          code: 'salary_missing_for_month',
          severity: AttentionSeverity.Info,
          order: 1,
          params: { year: 2026, month: 11 },
          referenceKey: 'salary_missing_for_month:2026-11',
          category: 'Salary',
          module: 'expenses',
          linkHint: null,
        },
      ],
    };
    fixture.componentRef.setInput('data', data);
    fixture.detectChanges();
    const items = root().querySelectorAll('li');
    expect(items[0].className).toContain('sky');
    expect(items[1].className).toContain('amber');
    expect(root().querySelector('a[href="/expenses"]')).not.toBeNull();
    expect(internals().severityClass(AttentionSeverity.Info)).toContain('sky');
  });
});