import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./pages/home/home.component').then(m => m.HomeComponent) },
  { path: 'login', loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent) },
  { path: 'register', loadComponent: () => import('./pages/register/register.component').then(m => m.RegisterComponent) },
  { path: 'pnr', loadComponent: () => import('./pages/pnr-status/pnr-status.component').then(m => m.PnrStatusComponent) },
  { path: 'book', loadComponent: () => import('./pages/book/book.component').then(m => m.BookComponent), canActivate: [AuthGuard], data: { role: 'Passenger' } },
  { path: 'my-bookings', loadComponent: () => import('./pages/my-bookings/my-bookings.component').then(m => m.MyBookingsComponent), canActivate: [AuthGuard], data: { role: 'Passenger' } },
  { path: 'admin', loadComponent: () => import('./pages/admin/admin.component').then(m => m.AdminComponent), canActivate: [AuthGuard], data: { role: 'Admin' } },
  { path: '**', redirectTo: '' }
];
