import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ExistsResponseDto, RegistrationCreateDto, RegistrationResponseDto } from '../models/registration.model';

@Injectable({
  providedIn: 'root'
})
export class RegisterService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/register`;

  register(dto: RegistrationCreateDto): Observable<RegistrationResponseDto> {
    return this.http.post<RegistrationResponseDto>(this.baseUrl, dto);
  }

  checkEmailExists(email: string): Observable<ExistsResponseDto> {
    return this.http.get<ExistsResponseDto>(`${this.baseUrl}/check-email`, {
      params: { email }
    });
  }

  checkMobileExists(mobile: string): Observable<ExistsResponseDto> {
    return this.http.get<ExistsResponseDto>(`${this.baseUrl}/check-mobile`, {
      params: { mobile }
    });
  }
}
