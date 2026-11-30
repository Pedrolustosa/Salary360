import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { withoutErrorToast } from '../../../core/api/api-error';
import { environment } from '../../../../environments/environment';
import { DashboardAllocationTotals } from '../interfaces/dashboard-allocation-totals.interface';
import { DashboardAttention } from '../interfaces/dashboard-attention.interface';
import { DashboardAvailability } from '../interfaces/dashboard-availability.interface';
import { DashboardCashFlow } from '../interfaces/dashboard-cash-flow.interface';
import { DashboardExpensesByCategory } from '../interfaces/dashboard-expenses-by-category.interface';
import { DashboardFinancing } from '../interfaces/dashboard-financing.interface';
import { DashboardGoals } from '../interfaces/dashboard-goals.interface';
import { DashboardGoalsOverview } from '../interfaces/dashboard-goals-overview.interface';
import { DashboardInvestments } from '../interfaces/dashboard-investments.interface';
import { DashboardSummary } from '../interfaces/dashboard-summary.interface';
import { DashboardUpcoming } from '../interfaces/dashboard-upcoming.interface';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/dashboard`;
  private readonly allocationsUrl = `${environment.apiUrl}/allocations`;
  private readonly goalsUrl = `${environment.apiUrl}/goals`;

  availability(year: number, month: number): Observable<DashboardAvailability> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<DashboardAvailability>(`${this.baseUrl}/availability`, {
      params,
      context: withoutErrorToast(),
    });
  }

  summary(year: number, month: number): Observable<DashboardSummary> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<DashboardSummary>(`${this.baseUrl}/summary`, {
      params,
      context: withoutErrorToast(),
    });
  }

  cashFlow(endYear: number, endMonth: number, months = 12): Observable<DashboardCashFlow> {
    const params = new HttpParams()
      .set('endYear', endYear)
      .set('endMonth', endMonth)
      .set('months', months);
    return this.http.get<DashboardCashFlow>(`${this.baseUrl}/cash-flow`, {
      params,
      context: withoutErrorToast(),
    });
  }

  expensesByCategory(year: number, month: number, top = 5): Observable<DashboardExpensesByCategory> {
    const params = new HttpParams().set('year', year).set('month', month).set('top', top);
    return this.http.get<DashboardExpensesByCategory>(`${this.baseUrl}/expenses-by-category`, {
      params,
      context: withoutErrorToast(),
    });
  }

  goals(limit = 3): Observable<DashboardGoals> {
    const params = new HttpParams().set('limit', limit);
    return this.http.get<DashboardGoals>(`${this.baseUrl}/goals`, {
      params,
      context: withoutErrorToast(),
    });
  }

  financing(): Observable<DashboardFinancing> {
    return this.http.get<DashboardFinancing>(`${this.baseUrl}/financing`, { context: withoutErrorToast() });
  }

  investments(): Observable<DashboardInvestments> {
    return this.http.get<DashboardInvestments>(`${this.baseUrl}/investments`, { context: withoutErrorToast() });
  }

  upcoming(days = 15): Observable<DashboardUpcoming> {
    const params = new HttpParams().set('days', days);
    return this.http.get<DashboardUpcoming>(`${this.baseUrl}/upcoming`, {
      params,
      context: withoutErrorToast(),
    });
  }

  attention(year: number, month: number): Observable<DashboardAttention> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<DashboardAttention>(`${this.baseUrl}/attention`, {
      params,
      context: withoutErrorToast(),
    });
  }

  allocationTotals(year: number, month: number): Observable<DashboardAllocationTotals | null> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http
      .get<DashboardAllocationTotals | null>(this.allocationsUrl, { params, context: withoutErrorToast() })
      .pipe(
        map((value) =>
          value
            ? {
                totalReserve: value.totalReserve,
                totalInvestment: value.totalInvestment,
                totalAllocated: value.totalAllocated,
              }
            : null,
        ),
      );
  }

  goalsOverview(): Observable<DashboardGoalsOverview> {
    return this.http
      .get<{ totalSaved: number }>(`${this.goalsUrl}/overview`, { context: withoutErrorToast() })
      .pipe(map((value) => ({ totalSaved: value.totalSaved })));
  }
}