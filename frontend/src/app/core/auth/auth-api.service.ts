import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { apiBaseUrl } from '../config/api-base-url';
import { AuthSession, LoginRequest } from './auth.models';

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private readonly httpClient = inject(HttpClient);

  login(request: LoginRequest): Observable<AuthSession> {
    return this.httpClient.post<AuthSession>(`${apiBaseUrl}/auth/login`, request);
  }
}