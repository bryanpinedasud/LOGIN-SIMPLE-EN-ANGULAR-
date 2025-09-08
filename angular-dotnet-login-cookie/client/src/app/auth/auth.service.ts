import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, tap } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = 'https://localhost:7163/api/auth';
  private user$ = new BehaviorSubject<string | null>(null);

  constructor(private http: HttpClient) {}

  get user() {
    return this.user$.asObservable();
  }

  csrf() {
    return this.http.get(`${this.api}/csrf`, { withCredentials: true });
  }

  login(username: string, password: string) {
    return this.http.post<any>(
      `${this.api}/login`,
      { username, password },
      { withCredentials: true }
    ).pipe(tap(res => this.user$.next(res.username)));
  }

  me() {
    return this.http.get<any>(`${this.api}/me`, { withCredentials: true })
      .pipe(tap(res => this.user$.next(res.username)));
  }

  logout() {
    return this.http.post(`${this.api}/logout`, {}, { withCredentials: true })
      .pipe(tap(() => this.user$.next(null)));
  }
}
