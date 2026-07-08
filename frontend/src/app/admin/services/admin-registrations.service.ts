import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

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
}
