import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { of } from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { MovementKind } from '../../../core/investments/enums/movement-kind.enum';
import { InvestmentService } from '../../../core/investments/investment.service';
import { MovementDialog } from './movement-dialog';

describe('MovementDialog', () => {
  let fixture: ComponentFixture<MovementDialog>;

  const investments = { addMovement: vi.fn(), updateMovement: vi.fn() };
  const toastr = { success: vi.fn(), warning: vi.fn() };

  interface Internals {
    form: {
      getRawValue(): { kind: MovementKind; amount: number | null; note: string };
      controls: { amount: { value: number | null } };
    };
    save(): void;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    investments.addMovement.mockReturnValue(of({}));

    await TestBed.configureTestingModule({
      imports: [MovementDialog],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        LanguageService,
        { provide: InvestmentService, useValue: investments },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(MovementDialog);
    fixture.componentRef.setInput('investmentId', 'i1');
  });

  it('should prefill the amount with the pending amount', async () => {
    fixture.componentRef.setInput('pendingAmount', 250);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    expect(internals().form.controls.amount.value).toBe(250);
    expect(internals().form.getRawValue().kind).toBe(MovementKind.Contribution);
  });

  it('should leave the amount empty without a pending amount', async () => {
    fixture.componentRef.setInput('pendingAmount', 0);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    expect(internals().form.controls.amount.value).toBeNull();
  });

  it('should submit the prefilled contribution', async () => {
    fixture.componentRef.setInput('pendingAmount', 250);
    fixture.componentRef.setInput('open', true);
    await fixture.whenStable();

    internals().save();

    expect(investments.addMovement).toHaveBeenCalledWith(
      'i1',
      expect.objectContaining({ kind: MovementKind.Contribution, amount: 250, note: null }),
    );
  });
});
