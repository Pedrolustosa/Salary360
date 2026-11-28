import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { of } from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { ContributionKind } from '../enums/contribution-kind.enum';
import { GoalService } from '../services/goal.service';
import { ContributionDialog } from './contribution-dialog';

describe('ContributionDialog', () => {
  let fixture: ComponentFixture<ContributionDialog>;

  const goals = { addContribution: vi.fn(), updateContribution: vi.fn() };
  const toastr = { success: vi.fn(), warning: vi.fn() };

  interface Internals {
    form: {
      getRawValue(): { kind: ContributionKind; amount: number | null; note: string };
      controls: { amount: { value: number | null } };
    };
    save(): void;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    goals.addContribution.mockReturnValue(of({}));

    await TestBed.configureTestingModule({
      imports: [ContributionDialog],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        LanguageService,
        { provide: GoalService, useValue: goals },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ContributionDialog);
    fixture.componentRef.setInput('goalId', 'g1');
  });

  it('should prefill the amount with the pending amount', async () => {
    fixture.componentRef.setInput('pendingAmount', 250);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    expect(internals().form.controls.amount.value).toBe(250);
    expect(internals().form.getRawValue().kind).toBe(ContributionKind.Deposit);
  });

  it('should leave the amount empty without a pending amount', async () => {
    fixture.componentRef.setInput('pendingAmount', 0);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    expect(internals().form.controls.amount.value).toBeNull();
  });

  it('should submit the prefilled deposit', async () => {
    fixture.componentRef.setInput('pendingAmount', 250);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    internals().save();

    expect(goals.addContribution).toHaveBeenCalledWith(
      'g1',
      expect.objectContaining({ kind: ContributionKind.Deposit, amount: 250, note: null }),
    );
  });
});