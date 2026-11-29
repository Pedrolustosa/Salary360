import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { withoutErrorToast } from '../api/api-error';
import { DeleteInvestmentResult } from './interfaces/delete-investment-result.interface';
import { InvestmentDetail } from './interfaces/investment-detail.interface';
import { InvestmentListItem } from './interfaces/investment-list-item.interface';
import { InvestmentMovement } from './interfaces/investment-movement.interface';
import { InvestmentProjection } from './interfaces/investment-projection.interface';
import { InvestmentValuation } from './interfaces/investment-valuation.interface';
import { ListInvestmentsQuery } from './interfaces/list-investments-query.interface';
import { ListMovementsQuery } from './interfaces/list-movements-query.interface';
import { ListValuationsQuery } from './interfaces/list-valuations-query.interface';
import { PagedInvestmentMovements } from './interfaces/paged-investment-movements.interface';
import { PagedInvestmentValuations } from './interfaces/paged-investment-valuations.interface';
import { PagedInvestments } from './interfaces/paged-investments.interface';
import { PortfolioOverview } from './interfaces/portfolio-overview.interface';
import { PortfolioSeriesPoint } from './interfaces/portfolio-series-point.interface';
import { PortfolioSeriesQuery } from './interfaces/portfolio-series-query.interface';
import { ProjectionQuery } from './interfaces/projection-query.interface';
import { SaveInvestmentRequest } from './interfaces/save-investment-request.interface';
import { SaveMovementRequest } from './interfaces/save-movement-request.interface';
import { SaveValuationRequest } from './interfaces/save-valuation-request.interface';

@Injectable({ providedIn: 'root' })
export class InvestmentService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/investments`;
  private readonly changedSubject = new Subject<void>();

  readonly changed$: Observable<void> = this.changedSubject.asObservable();

  list(query: ListInvestmentsQuery): Observable<PagedInvestments> {
    let params = new HttpParams()
      .set('status', query.status)
      .set('page', query.page ?? 1)
      .set('pageSize', query.pageSize ?? 12);
    if (query.type) params = params.set('type', query.type);
    if (query.class) params = params.set('class', query.class);
    return this.http.get<PagedInvestments>(this.baseUrl, { params, context: withoutErrorToast() });
  }

  overview(): Observable<PortfolioOverview> {
    return this.http.get<PortfolioOverview>(`${this.baseUrl}/overview`, { context: withoutErrorToast() });
  }

  series(query: PortfolioSeriesQuery): Observable<PortfolioSeriesPoint[]> {
    const params = new HttpParams()
      .set('fromYear', query.fromYear)
      .set('fromMonth', query.fromMonth)
      .set('toYear', query.toYear)
      .set('toMonth', query.toMonth);
    return this.http.get<PortfolioSeriesPoint[]>(`${this.baseUrl}/series`, { params, context: withoutErrorToast() });
  }

  projection(query: ProjectionQuery): Observable<InvestmentProjection> {
    let params = new HttpParams()
      .set('annualRatePercent', query.annualRatePercent)
      .set('horizonMonths', query.horizonMonths);
    if (query.investmentId) params = params.set('investmentId', query.investmentId);
    if (query.monthlyContribution !== null && query.monthlyContribution !== undefined) {
      params = params.set('monthlyContribution', query.monthlyContribution);
    }
    return this.http.get<InvestmentProjection>(`${this.baseUrl}/projection`, {
      params,
      context: withoutErrorToast(),
    });
  }

  get(id: string): Observable<InvestmentDetail> {
    return this.http.get<InvestmentDetail>(`${this.baseUrl}/${id}`, { context: withoutErrorToast() });
  }

  create(request: SaveInvestmentRequest): Observable<InvestmentListItem> {
    return this.http.post<InvestmentListItem>(this.baseUrl, request).pipe(tap(() => this.changedSubject.next()));
  }

  update(id: string, request: SaveInvestmentRequest): Observable<InvestmentListItem> {
    return this.http
      .put<InvestmentListItem>(`${this.baseUrl}/${id}`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  delete(id: string): Observable<DeleteInvestmentResult> {
    return this.http.delete<DeleteInvestmentResult>(`${this.baseUrl}/${id}`).pipe(tap(() => this.changedSubject.next()));
  }

  setArchived(id: string, isArchived: boolean): Observable<InvestmentListItem> {
    return this.http
      .patch<InvestmentListItem>(`${this.baseUrl}/${id}/archived`, { isArchived })
      .pipe(tap(() => this.changedSubject.next()));
  }

  listMovements(investmentId: string, query: ListMovementsQuery): Observable<PagedInvestmentMovements> {
    let params = new HttpParams().set('page', query.page ?? 1).set('pageSize', query.pageSize ?? 10);
    if (query.kind) params = params.set('kind', query.kind);
    return this.http.get<PagedInvestmentMovements>(`${this.baseUrl}/${investmentId}/movements`, {
      params,
      context: withoutErrorToast(),
    });
  }

  addMovement(investmentId: string, request: SaveMovementRequest): Observable<InvestmentMovement> {
    return this.http
      .post<InvestmentMovement>(`${this.baseUrl}/${investmentId}/movements`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  updateMovement(
    investmentId: string,
    movementId: string,
    request: SaveMovementRequest,
  ): Observable<InvestmentMovement> {
    return this.http
      .put<InvestmentMovement>(`${this.baseUrl}/${investmentId}/movements/${movementId}`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  deleteMovement(investmentId: string, movementId: string): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/${investmentId}/movements/${movementId}`)
      .pipe(tap(() => this.changedSubject.next()));
  }

  listValuations(investmentId: string, query: ListValuationsQuery): Observable<PagedInvestmentValuations> {
    const params = new HttpParams().set('page', query.page ?? 1).set('pageSize', query.pageSize ?? 10);
    return this.http.get<PagedInvestmentValuations>(`${this.baseUrl}/${investmentId}/valuations`, {
      params,
      context: withoutErrorToast(),
    });
  }

  setValuation(investmentId: string, request: SaveValuationRequest): Observable<InvestmentValuation> {
    return this.http
      .put<InvestmentValuation>(`${this.baseUrl}/${investmentId}/valuations`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  deleteValuation(investmentId: string, valuationId: string): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/${investmentId}/valuations/${valuationId}`)
      .pipe(tap(() => this.changedSubject.next()));
  }
}
