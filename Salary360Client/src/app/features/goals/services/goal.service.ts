import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';
import { withoutErrorToast } from '../../../core/api/api-error';
import { environment } from '../../../../environments/environment';
import { DeleteGoalResult } from '../interfaces/delete-goal-result.interface';
import { GoalContribution } from '../interfaces/goal-contribution.interface';
import { GoalDetail } from '../interfaces/goal-detail.interface';
import { GoalListItem } from '../interfaces/goal-list-item.interface';
import { GoalsOverview } from '../interfaces/goals-overview.interface';
import { ListContributionsQuery } from '../interfaces/list-contributions-query.interface';
import { ListGoalsQuery } from '../interfaces/list-goals-query.interface';
import { PagedGoalContributions } from '../interfaces/paged-goal-contributions.interface';
import { PagedGoals } from '../interfaces/paged-goals.interface';
import { SaveContributionRequest } from '../interfaces/save-contribution-request.interface';
import { SaveGoalRequest } from '../interfaces/save-goal-request.interface';

@Injectable({ providedIn: 'root' })
export class GoalService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/goals`;
  private readonly changedSubject = new Subject<void>();

  readonly changed$: Observable<void> = this.changedSubject.asObservable();

  list(query: ListGoalsQuery): Observable<PagedGoals> {
    let params = new HttpParams()
      .set('status', query.status)
      .set('page', query.page ?? 1)
      .set('pageSize', query.pageSize ?? 12);
    if (query.type) params = params.set('type', query.type);
    return this.http.get<PagedGoals>(this.baseUrl, { params, context: withoutErrorToast() });
  }

  overview(): Observable<GoalsOverview> {
    return this.http.get<GoalsOverview>(`${this.baseUrl}/overview`, { context: withoutErrorToast() });
  }

  get(id: string): Observable<GoalDetail> {
    return this.http.get<GoalDetail>(`${this.baseUrl}/${id}`, { context: withoutErrorToast() });
  }

  create(request: SaveGoalRequest): Observable<GoalListItem> {
    return this.http.post<GoalListItem>(this.baseUrl, request).pipe(tap(() => this.changedSubject.next()));
  }

  update(id: string, request: SaveGoalRequest): Observable<GoalListItem> {
    return this.http.put<GoalListItem>(`${this.baseUrl}/${id}`, request).pipe(tap(() => this.changedSubject.next()));
  }

  delete(id: string): Observable<DeleteGoalResult> {
    return this.http.delete<DeleteGoalResult>(`${this.baseUrl}/${id}`).pipe(tap(() => this.changedSubject.next()));
  }

  setArchived(id: string, isArchived: boolean): Observable<GoalListItem> {
    return this.http
      .patch<GoalListItem>(`${this.baseUrl}/${id}/archived`, { isArchived })
      .pipe(tap(() => this.changedSubject.next()));
  }

  listContributions(goalId: string, query: ListContributionsQuery): Observable<PagedGoalContributions> {
    let params = new HttpParams().set('page', query.page ?? 1).set('pageSize', query.pageSize ?? 10);
    if (query.kind) params = params.set('kind', query.kind);
    return this.http.get<PagedGoalContributions>(`${this.baseUrl}/${goalId}/contributions`, {
      params,
      context: withoutErrorToast(),
    });
  }

  addContribution(goalId: string, request: SaveContributionRequest): Observable<GoalContribution> {
    return this.http
      .post<GoalContribution>(`${this.baseUrl}/${goalId}/contributions`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  updateContribution(
    goalId: string,
    contributionId: string,
    request: SaveContributionRequest,
  ): Observable<GoalContribution> {
    return this.http
      .put<GoalContribution>(`${this.baseUrl}/${goalId}/contributions/${contributionId}`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  deleteContribution(goalId: string, contributionId: string): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/${goalId}/contributions/${contributionId}`)
      .pipe(tap(() => this.changedSubject.next()));
  }
}