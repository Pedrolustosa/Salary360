import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { withoutErrorToast } from '../../../core/api/api-error';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';
import { environment } from '../../../../environments/environment';
import { FinancialProfile } from '../interfaces/financial-profile.interface';
import { ProfileIndicators } from '../interfaces/profile-indicators.interface';
import { UpsertFinancialProfileRequest } from '../interfaces/upsert-financial-profile-request.interface';

@Injectable({ providedIn: 'root' })
export class FinancialProfileService {
  private readonly http = inject(HttpClient);
  private readonly privacy = inject(PrivacyModeService);
  private readonly baseUrl = `${environment.apiUrl}/profile`;

  readonly profile = signal<FinancialProfile | null>(null);
  readonly loaded = signal(false);

  readonly dashboardMonths = computed(() => this.profile()?.defaultDashboardMonths ?? 6);
  readonly horizonMonths = computed(() => this.profile()?.defaultSimulatorHorizonMonths ?? 12);
  readonly annualRate = computed(() => this.profile()?.defaultInvestmentAnnualRatePercent ?? null);
  readonly needsPercent = computed(() => this.profile()?.needsPercent ?? 50);
  readonly wantsPercent = computed(() => this.profile()?.wantsPercent ?? 30);
  readonly futurePercent = computed(() => this.profile()?.futurePercent ?? 20);

  load(): Observable<FinancialProfile> {
    return this.http.get<FinancialProfile>(this.baseUrl, { context: withoutErrorToast() }).pipe(
      tap((profile) => this.remember(profile)),
    );
  }

  indicators(year?: number, month?: number): Observable<ProfileIndicators> {
    let params = new HttpParams();
    if (year) params = params.set('year', year);
    if (month) params = params.set('month', month);
    return this.http.get<ProfileIndicators>(`${this.baseUrl}/indicators`, { params, context: withoutErrorToast() });
  }

  save(request: UpsertFinancialProfileRequest): Observable<FinancialProfile> {
    return this.http.put<FinancialProfile>(this.baseUrl, request).pipe(tap((profile) => this.remember(profile)));
  }

  reset(): Observable<void> {
    return this.http.delete<void>(this.baseUrl).pipe(
      tap(() => {
        this.profile.set(null);
        this.privacy.commit(false);
      }),
    );
  }

  private remember(profile: FinancialProfile): void {
    this.profile.set(profile);
    this.loaded.set(true);
    this.privacy.commit(profile.privacyMode);
  }
}
