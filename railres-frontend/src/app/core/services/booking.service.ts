import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { PaymentRequest, ReservationDto, ReservationOutput } from '../models/models';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private base = '/reservation';

  constructor(private http: HttpClient) {}

  book(dto: ReservationDto) { return this.http.post<ReservationOutput>(this.base, dto); }
  getByPNR(pnr: string) { return this.http.get<ReservationOutput>(`${this.base}/${pnr}`); }
  cancel(pnr: string) { return this.http.post(`${this.base}/cancel/${pnr}`, {}); }
  deletePending(pnr: string) { return this.http.post(`${this.base}/delete-pending/${pnr}`, {}); }
  getMyReservations() { return this.http.get<ReservationOutput[]>(`${this.base}/my`); }
  getAll() { return this.http.get<ReservationOutput[]>(this.base); }
}

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private base = '/payment';

  constructor(private http: HttpClient) {}

  pay(dto: PaymentRequest) { return this.http.post(this.base, dto); }
  getAll() { return this.http.get<any[]>(this.base); }
}
