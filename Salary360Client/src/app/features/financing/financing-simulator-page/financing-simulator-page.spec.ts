import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService, TranslateService } from '@ngx-translate/core';
import { Observable, Subject, of, throwError } from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { AmortizationSystem } from '../enums/amortization-system.enum';
import { FinancingService } from '../services/financing.service';
import { FinancingSimulatorPage } from './financing-simulator-page';

describe('FinancingSimulatorPage', () => {
  let fixture: ComponentFixture<FinancingSimulatorPage>;

  const financing = {
    listAssetProfiles: vi.fn(() => of([])),
    simulate: vi.fn((): Observable<unknown> => of(null)),
    storeDraft: vi.fn(),
  };

  const successResult = {
    assetValue: 500000,
    downPayment: 100000,
    financedAmount: 400000,
    upfrontCosts: 0,
    systems: [
      {
        system: AmortizationSystem.Sac,
        financedAmount: 400000,
        upfrontCosts: 0,
        firstInstallment: 4500,
        lastInstallment: 1200,
        termMonths: 360,
        totalInterest: 200000,
        totalInsurance: 0,
        totalFees: 0,
        totalPaid: 600000,
        cetMonthly: 0.8,
        cetAnnual: 10,
        interestSaved: null,
        schedule: {
          schedule: [
            {
              number: 1,
              year: 2026,
              month: 1,
              amortization: 1000,
              interest: 3500,
              insurance: 0,
              fee: 0,
              extraAmount: 0,
              totalInstallment: 4500,
              closingBalance: 399000,
            },
          ],
          baselineSchedule: null,
          totalInterest: 200000,
          totalInsurance: 0,
          totalFees: 0,
          totalPaid: 600000,
          interestSaved: null,
        },
      },
    ],
    comparison: null,
    insights: [{ code: 'down_payment_gap', params: { percent: 20, suggested: 20 } }],
    incomeCommitment: {
      netSalary: 10000,
      firstInstallment: 4500,
      commitmentPercent: 45,
      recommendedLimitPercent: 30,
      exceedsRecommended: true,
    },
  };

  function pageSignals(): {
    assetValue: { set: (value: number) => void };
    downPayment: { set: (value: number) => void };
    termMonths: { set: (value: number) => void };
    rate: { set: (value: { percent: number; kind: string }) => void };
  } {
    return fixture.componentInstance as unknown as {
      assetValue: { set: (value: number) => void };
      downPayment: { set: (value: number) => void };
      termMonths: { set: (value: number) => void };
      rate: { set: (value: { percent: number; kind: string }) => void };
    };
  }

  async function fillRequiredFields(): Promise<void> {
    const page = pageSignals();
    page.assetValue.set(500000);
    page.downPayment.set(100000);
    page.termMonths.set(360);
    page.rate.set({ percent: 9.5, kind: 'Annual' });
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(350);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    financing.listAssetProfiles.mockReturnValue(of([]));
    financing.simulate.mockReturnValue(of(successResult));

    await TestBed.configureTestingModule({
      imports: [FinancingSimulatorPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: FinancingService, useValue: financing },
      ],
    }).compileComponents();

    const translate = TestBed.inject(TranslateService);
    translate.setTranslation('pt-BR', {
      financing: {
        results: { cetNote: 'Estimativa; pode diferir do CET oficial.' },
        insights: { down_payment_gap: 'Entrada {{percent}}%' },
        states: {
          error: 'Erro',
          retry: 'Retry',
          emptySimulator: 'Preencha valor, prazo e taxa para ver a simulação.',
        },
        system: { Sac: 'SAC', Price: 'Price' },
        charts: { balance: 'Saldo', installment: 'Parcelas', baseline: 'baseline', title: 'Charts' },
        incomeCommitment: {
          title: 'Income',
          netSalary: 'Net',
          firstInstallment: 'First',
          commitment: 'Commitment',
          limit: 'Limit',
          exceeds: 'Exceeds',
        },
      },
      shared: {
        amountPercent: { amount: 'R$', percent: '%', mode: 'mode' },
        duration: { months: 'Meses', years: 'Anos', mode: 'mode' },
        rate: { monthly: 'Mensal', annual: 'Anual', kind: 'kind' },
      },
    });
    await translate.use('pt-BR');
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should show empty state before required fields are filled', async () => {
    fixture = TestBed.createComponent(FinancingSimulatorPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(350);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Preencha valor, prazo e taxa');
  });

  it('should show success with CET note always visible', async () => {
    fixture = TestBed.createComponent(FinancingSimulatorPage);
    fixture.detectChanges();
    await fillRequiredFields();
    expect(fixture.nativeElement.textContent).toContain('Estimativa; pode diferir do CET oficial.');
    expect(financing.simulate).toHaveBeenCalled();
  });

  it('should show error with retry', async () => {
    financing.simulate.mockReturnValue(throwError(() => new Error('fail')));
    fixture = TestBed.createComponent(FinancingSimulatorPage);
    fixture.detectChanges();
    await fillRequiredFields();
    expect(fixture.nativeElement.textContent).toContain('Erro');
    expect(fixture.nativeElement.textContent).toContain('Retry');
  });

  it('should cancel previous request via switchMap when form changes', async () => {
    const first$ = new Subject<unknown>();
    const second$ = new Subject<unknown>();
    financing.simulate
      .mockReturnValueOnce(first$.asObservable())
      .mockReturnValueOnce(second$.asObservable());

    fixture = TestBed.createComponent(FinancingSimulatorPage);
    fixture.detectChanges();
    await fillRequiredFields();
    expect(financing.simulate).toHaveBeenCalledTimes(1);

    pageSignals().assetValue.set(510000);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(350);
    expect(financing.simulate).toHaveBeenCalledTimes(2);

    first$.next(successResult);
    first$.complete();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).not.toContain('Estimativa; pode diferir do CET oficial.');

    second$.next(successResult);
    second$.complete();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Estimativa; pode diferir do CET oficial.');
  });
});
