import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest, UserInfo } from '../models/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private base = '/auth';
  private _role = new BehaviorSubject<string | null>(this.getRole());
  role$ = this._role.asObservable();

  constructor(private http: HttpClient, private router: Router) {}

  login(req: LoginRequest) {
    return this.http.post<AuthResponse>(`${this.base}/login`, req).pipe(
      tap(res => {
        localStorage.setItem('token', res.token);
        localStorage.setItem('role', res.role);
        this._role.next(res.role);
      })
    );
  }

  register(req: RegisterRequest) {
    return this.http.post(`${this.base}/register`, req);
  }

  registerAdmin(req: RegisterRequest) {
    return this.http.post(`${this.base}/registerAdmin`, req);
  }

  me() {
    return this.http.get<UserInfo>(`${this.base}/me`);
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    this._role.next(null);
    this.router.navigate(['/login']);
  }

  getToken() { return localStorage.getItem('token'); }
  getRole() { return localStorage.getItem('role'); }
  isLoggedIn() { return !!this.getToken(); }
  isAdmin() { return this.getRole() === 'Admin'; }
  isPassenger() { return this.getRole() === 'Passenger'; }
}
