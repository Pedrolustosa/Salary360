import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';
import { withoutErrorToast } from '../../../core/api/api-error';
import { environment } from '../../../../environments/environment';
import { CopyAllocationRequest } from '../interfaces/copy-allocation-request.interface';
import { CopyAllocationResult } from '../interfaces/copy-allocation-result.interface';
import { SalaryAllocation } from '../interfaces/salary-allocation.interface';
import { SaveAllocationRequest } from '../interfaces/save-allocation-request.interface';

@Injectable({ providedIn: 'root' })
export class AllocationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/allocations`;
  private readonly changedSubject = new Subject<void>();

  readonly changed$: Observable<void> = this.changedSubject.asObservable();

  get(year: number, month: number): Observable<SalaryAllocation | null> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<SalaryAllocation | null>(this.baseUrl, { params, context: withoutErrorToast() });
  }

  save(request: SaveAllocationRequest): Observable<SalaryAllocation> {
    return this.http.put<SalaryAllocation>(this.baseUrl, request).pipe(tap(() => this.changedSubject.next()));
  }

  copy(request: CopyAllocationRequest): Observable<CopyAllocationResult> {
    return this.http
      .post<CopyAllocationResult>(`${this.baseUrl}/copy`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }
}