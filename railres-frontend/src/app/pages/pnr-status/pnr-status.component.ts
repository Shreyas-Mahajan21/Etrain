import { Component, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { BookingService } from '../../core/services/booking.service';
import { ReservationOutput } from '../../core/models/models';

@Component({
  selector: 'app-pnr-status',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './pnr-status.component.html'
})
export class PnrStatusComponent {
  pnr = '';
  result: ReservationOutput | null = null;
  loading = false;
  error = '';

  constructor(private bookingSvc: BookingService, private cdr: ChangeDetectorRef) {}

  check() {
    this.error = '';
    if (!this.pnr.trim()) { this.error = 'Please enter a PNR.'; return; }
    if (this.pnr.trim().length !== 8) { this.error = 'PNR must be 8 characters.'; return; }
    if (!/^[A-Z0-9]{8}$/.test(this.pnr.toUpperCase())) { this.error = 'PNR must contain only letters and numbers.'; return; }
    
    this.loading = true; 
    this.result = null;
    this.bookingSvc.getByPNR(this.pnr.toUpperCase()).subscribe({
      next: (res) => { 
        this.result = res; 
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (e) => { 
        this.error = 'PNR not found.'; 
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  statusClass(s: string) {
    return { 'badge-confirmed': s === 'Confirmed', 'badge-pending': s === 'Pending', 'badge-cancelled': s === 'Cancelled' };
  }
}
