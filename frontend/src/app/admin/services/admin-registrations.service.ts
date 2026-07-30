import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, forkJoin, of } from 'rxjs';
import { switchMap } from 'rxjs/operators';

import { environment } from '../../../environments/environment';
import { RegistrationDetail, RegistrationListItem } from '../models/admin.models';

@Injectable({ providedIn: 'root' })
export class AdminRegistrationsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/registrations`;

  getAll(): Observable<RegistrationListItem[]> {
    return this.http.get<RegistrationListItem[]>(this.baseUrl);
  }

  getById(id: number): Observable<RegistrationDetail> {
    return this.http.get<RegistrationDetail>(`${this.baseUrl}/${id}`);
  }

  /**
   * Fetches the full detail record for every registration. Used to build the
   * Excel export, which includes all fields rather than just the grid columns.
   */
  getAllDetails(): Observable<RegistrationDetail[]> {
    return this.getAll().pipe(
      switchMap((items) =>
        items.length === 0
          ? of([])
          : forkJoin(items.map((item) => this.getById(item.registrationId)))
      )
    );
  }
}
