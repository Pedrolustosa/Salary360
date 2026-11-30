import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { of } from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { InvestmentService } from '../../../core/investments/investment.service';
import { ValuationDialog } from './valuation-dialog';

describe('ValuationDialog', () => {
  let fixture: ComponentFixture<ValuationDialog>;

  const now = new Date();
  const investments = {
    setValuation: vi.fn(),
    listValuations: vi.fn(),
  };
  const toastr = { success: vi.fn(), warning: vi.fn() };

  interface Internals {
    form: {
      controls: { marketValue: { value: number | null }; competence: { value: { year: number; month: number } | null } };
    };
    replacedValue(): string | null;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    investments.setValuation.mockReturnValue(of({}));
    investments.listValuations.mockReturnValue(
      of({
        items: [
          {
            id: 'v1',
            year: now.getFullYear(),
            month: now.getMonth() + 1,
            marketValue: 1500,
            createdAtUtc: '',
            updatedAtUtc: '',
          },
        ],
        page: 1,
        pageSize: 50,
        totalCount: 1,
      }),
    );

    await TestBed.configureTestingModule({
      imports: [ValuationDialog],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        LanguageService,
        { provide: InvestmentService, useValue: investments },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ValuationDialog);
    fixture.componentRef.setInput('investmentId', 'i1');
  });

  it('should warn when the selected competence already has a valuation', async () => {
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();
    fixture.detectChanges();

    expect(internals().replacedValue()).not.toBeNull();
    expect(fixture.nativeElement.textContent).toContain('investments.valuation.replaceWarning');
  });

  it('should prefill the suggested market value', async () => {
    fixture.componentRef.setInput('suggestedValue', 1200);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    expect(internals().form.controls.marketValue.value).toBe(1200);
  });
});
