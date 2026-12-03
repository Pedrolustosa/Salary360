import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { environment } from '../../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../../../core/api/api-error';
import { LanguageService } from '../../../core/i18n/language.service';
import { FinancialProfileService } from './financial-profile.service';

describe('FinancialProfileService', () => {
  let service: FinancialProfileService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/profile`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideTranslateService({ fallbackLang: 'pt-BR' }), LanguageService],
    });
    service = TestBed.inject(FinancialProfileService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('should load the profile without an error toast and expose defaults', () => {
    service.load().subscribe();
    const request = controller.expectOne(base);
    expect(request.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    request.flush(profile());
    expect(service.dashboardMonths()).toBe(3);
    expect(service.horizonMonths()).toBe(18);
    expect(service.annualRate()).toBe(7.5);
    expect(service.needsPercent()).toBe(40);
  });

  it('should save and reset', () => {
    service.save({} as never).subscribe();
    controller.expectOne(base).flush(profile());
    service.reset().subscribe();
    const deleted = controller.expectOne(base);
    expect(deleted.request.method).toBe('DELETE');
    deleted.flush(null);
    expect(service.profile()).toBeNull();
    expect(service.dashboardMonths()).toBe(6);
  });
});

function profile() {
  return {
    isDefault: false,
    emergencyReserveMonths: 6,
    targetSavingsRatePercent: 20,
    allocationModel: 'Custom',
    needsPercent: 40,
    wantsPercent: 40,
    futurePercent: 20,
    salaryPayday: 5,
    defaultSimulatorHorizonMonths: 18,
    defaultInvestmentAnnualRatePercent: 7.5,
    privacyMode: true,
    defaultDashboardMonths: 3,
    notes: null,
    emergencyGoalId: null,
    categoryGroups: [],
    updatedAtUtc: '2026-12-03T00:00:00Z',
  };
}
