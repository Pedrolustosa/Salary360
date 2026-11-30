import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { of, throwError } from 'rxjs';
import { SERVER_ERROR_KEY } from '../../../core/forms/server-errors';
import { InvestmentService } from '../../../core/investments/investment.service';
import { InvestmentFormDialog } from './investment-form-dialog';

describe('InvestmentFormDialog', () => {
  let fixture: ComponentFixture<InvestmentFormDialog>;

  const investments = { create: vi.fn(), update: vi.fn(), get: vi.fn() };
  const toastr = { success: vi.fn(), warning: vi.fn() };

  interface Internals {
    form: {
      controls: { name: { value: string; errors: Record<string, unknown> | null }; type: { setValue(value: string): void } };
      patchValue(value: Record<string, unknown>): void;
      markAsDirty(): void;
    };
    save(): void;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    investments.create.mockReturnValue(
      of({
        id: 'i1',
        name: 'CDB',
        type: 'FixedIncome',
        class: 'FixedIncome',
        institution: null,
        colorKey: 'Teal',
        iconKey: 'Banknotes',
        isArchived: false,
        netInvested: 0,
        currentValue: 0,
        valueAsOfYear: null,
        valueAsOfMonth: null,
        isEstimatedFromCost: true,
        result: 0,
        returnPercent: null,
        shareOfPortfolioPercent: null,
        plannedThisMonth: 0,
        contributedThisMonth: 0,
        pendingThisMonth: 0,
        notes: null,
        createdAtUtc: '',
        updatedAtUtc: '',
      }),
    );

    await TestBed.configureTestingModule({
      imports: [InvestmentFormDialog],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        { provide: InvestmentService, useValue: investments },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(InvestmentFormDialog);
  });

  it('should apply server errors on the name field', async () => {
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    internals().form.patchValue({ name: 'CDB' });
    internals().form.markAsDirty();
    investments.create.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 400,
            error: { code: 'validation_failed', errors: { name: ['duplicate_investment_name'] } },
          }),
      ),
    );

    internals().save();
    await fixture.whenStable();

    expect(internals().form.controls.name.errors?.[SERVER_ERROR_KEY]).toBe('duplicate_investment_name');
  });

  it('should create an investment with trimmed values', async () => {
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    internals().form.patchValue({
      name: '  CDB Alpha  ',
      type: 'FixedIncome',
      institution: '  Bank  ',
      notes: '',
    });
    internals().save();

    expect(investments.create).toHaveBeenCalledWith(
      expect.objectContaining({
        name: 'CDB Alpha',
        type: 'FixedIncome',
        institution: 'Bank',
        notes: null,
      }),
    );
  });
});
