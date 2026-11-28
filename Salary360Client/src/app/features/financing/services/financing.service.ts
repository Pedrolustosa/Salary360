import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';
import { withoutErrorToast } from '../../../core/api/api-error';
import { environment } from '../../../../environments/environment';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { AddFinancingExtraPaymentRequest } from '../interfaces/add-financing-extra-payment-request.interface';
import { ContractFinancingPlanRequest } from '../interfaces/contract-financing-plan-request.interface';
import { DeleteFinancingPlanResult } from '../interfaces/delete-financing-plan-result.interface';
import { DownPaymentFunding } from '../interfaces/down-payment-funding.interface';
import { FinancingAssetProfile } from '../interfaces/financing-asset-profile.interface';
import { FinancingComparisonQuery } from '../interfaces/financing-comparison-query.interface';
import { FinancingExtraPayment } from '../interfaces/financing-extra-payment.interface';
import { FinancingOverview } from '../interfaces/financing-overview.interface';
import { FinancingPlanComparison } from '../interfaces/financing-plan-comparison.interface';
import { FinancingPlanDetail } from '../interfaces/financing-plan-detail.interface';
import { FinancingPlanListItem } from '../interfaces/financing-plan-list-item.interface';
import { FinancingProposalSummary } from '../interfaces/financing-proposal-summary.interface';
import { FinancingScheduleQuery } from '../interfaces/financing-schedule-query.interface';
import { FinancingStatus } from '../interfaces/financing-status.interface';
import { PagedFinancingSchedule } from '../interfaces/paged-financing-schedule.interface';
import { SaveFinancingPlanRequest } from '../interfaces/save-financing-plan-request.interface';
import { SimulateFinancingRequest } from '../interfaces/simulate-financing-request.interface';
import { SimulationResult } from '../interfaces/simulation-result.interface';
import { SyncFinancingExpenses } from '../interfaces/sync-financing-expenses.interface';
import { UpsertFinancingProposalRequest } from '../interfaces/upsert-financing-proposal-request.interface';

@Injectable({ providedIn: 'root' })
export class FinancingService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/financing`;
  private readonly changedSubject = new Subject<void>();

  private readonly draftRequest = signal<SimulateFinancingRequest | null>(null);
  private readonly draftResult = signal<SimulationResult | null>(null);

  readonly changed$: Observable<void> = this.changedSubject.asObservable();
  readonly draft = this.draftRequest.asReadonly();
  readonly draftSimulation = this.draftResult.asReadonly();

  simulate(request: SimulateFinancingRequest): Observable<SimulationResult> {
    return this.http.post<SimulationResult>(`${this.baseUrl}/simulate`, request, {
      context: withoutErrorToast(),
    });
  }

  listAssetProfiles(): Observable<FinancingAssetProfile[]> {
    return this.http.get<FinancingAssetProfile[]>(`${this.baseUrl}/asset-profiles`, {
      context: withoutErrorToast(),
    });
  }

  overview(): Observable<FinancingOverview> {
    return this.http.get<FinancingOverview>(`${this.baseUrl}/overview`, {
      context: withoutErrorToast(),
    });
  }

  listPlans(status?: FinancingPlanStatus | null): Observable<FinancingPlanListItem[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.http.get<FinancingPlanListItem[]>(`${this.baseUrl}/plans`, {
      params,
      context: withoutErrorToast(),
    });
  }

  getPlan(id: string): Observable<FinancingPlanDetail> {
    return this.http.get<FinancingPlanDetail>(`${this.baseUrl}/plans/${id}`, {
      context: withoutErrorToast(),
    });
  }

  createPlan(request: SaveFinancingPlanRequest): Observable<FinancingPlanListItem> {
    return this.http
      .post<FinancingPlanListItem>(`${this.baseUrl}/plans`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  updatePlan(id: string, request: SaveFinancingPlanRequest): Observable<FinancingPlanListItem> {
    return this.http
      .put<FinancingPlanListItem>(`${this.baseUrl}/plans/${id}`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  deletePlan(id: string): Observable<DeleteFinancingPlanResult> {
    return this.http
      .delete<DeleteFinancingPlanResult>(`${this.baseUrl}/plans/${id}`)
      .pipe(tap(() => this.changedSubject.next()));
  }

  addProposal(planId: string, request: UpsertFinancingProposalRequest): Observable<FinancingProposalSummary> {
    return this.http
      .post<FinancingProposalSummary>(`${this.baseUrl}/plans/${planId}/proposals`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  updateProposal(
    planId: string,
    proposalId: string,
    request: UpsertFinancingProposalRequest,
  ): Observable<FinancingProposalSummary> {
    return this.http
      .put<FinancingProposalSummary>(`${this.baseUrl}/plans/${planId}/proposals/${proposalId}`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  deleteProposal(planId: string, proposalId: string): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/plans/${planId}/proposals/${proposalId}`)
      .pipe(tap(() => this.changedSubject.next()));
  }

  comparison(planId: string, query: FinancingComparisonQuery = {}): Observable<FinancingPlanComparison> {
    let params = new HttpParams();
    if (query.minPercent !== undefined) params = params.set('minPercent', query.minPercent);
    if (query.maxPercent !== undefined) params = params.set('maxPercent', query.maxPercent);
    if (query.stepPercent !== undefined) params = params.set('stepPercent', query.stepPercent);
    return this.http.get<FinancingPlanComparison>(`${this.baseUrl}/plans/${planId}/comparison`, {
      params,
      context: withoutErrorToast(),
    });
  }

  downPaymentFunding(planId: string): Observable<DownPaymentFunding> {
    return this.http.get<DownPaymentFunding>(`${this.baseUrl}/plans/${planId}/down-payment-funding`, {
      context: withoutErrorToast(),
    });
  }

  contract(planId: string, request: ContractFinancingPlanRequest): Observable<FinancingPlanDetail> {
    return this.http
      .post<FinancingPlanDetail>(`${this.baseUrl}/plans/${planId}/contract`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  cancelContract(planId: string): Observable<FinancingPlanDetail> {
    return this.http
      .delete<FinancingPlanDetail>(`${this.baseUrl}/plans/${planId}/contract`)
      .pipe(tap(() => this.changedSubject.next()));
  }

  schedule(planId: string, query: FinancingScheduleQuery = {}): Observable<PagedFinancingSchedule> {
    let params = new HttpParams()
      .set('page', query.page ?? 1)
      .set('pageSize', query.pageSize ?? 120);
    if (query.proposalId) params = params.set('proposalId', query.proposalId);
    return this.http.get<PagedFinancingSchedule>(`${this.baseUrl}/plans/${planId}/schedule`, {
      params,
      context: withoutErrorToast(),
    });
  }

  status(planId: string): Observable<FinancingStatus> {
    return this.http.get<FinancingStatus>(`${this.baseUrl}/plans/${planId}/status`, {
      context: withoutErrorToast(),
    });
  }

  addExtraPayment(planId: string, request: AddFinancingExtraPaymentRequest): Observable<FinancingExtraPayment> {
    return this.http
      .post<FinancingExtraPayment>(`${this.baseUrl}/plans/${planId}/extra-payments`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  deleteExtraPayment(planId: string, extraPaymentId: string): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/plans/${planId}/extra-payments/${extraPaymentId}`)
      .pipe(tap(() => this.changedSubject.next()));
  }

  syncExpenses(planId: string): Observable<SyncFinancingExpenses> {
    return this.http
      .post<SyncFinancingExpenses>(`${this.baseUrl}/plans/${planId}/sync-expenses`, {})
      .pipe(tap(() => this.changedSubject.next()));
  }

  storeDraft(request: SimulateFinancingRequest, result: SimulationResult | null): void {
    this.draftRequest.set(request);
    this.draftResult.set(result);
  }

  clearDraft(): void {
    this.draftRequest.set(null);
    this.draftResult.set(null);
  }
}
