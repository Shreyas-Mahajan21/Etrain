import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BookingService } from '../../core/services/booking.service';
import { ReservationOutput } from '../../core/models/models';

@Component({
  selector: 'app-my-bookings',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './my-bookings.component.html'
})
export class MyBookingsComponent implements OnInit {
  reservations: ReservationOutput[] = [];
  loading = true;
  cancelMsg = '';
  expanded: number | null = null;

  constructor(private bookingSvc: BookingService, private cdr: ChangeDetectorRef, private router: Router) {}

  ngOnInit() {
    this.bookingSvc.getMyReservations().subscribe({
      next: (res: any) => { 
        const allReservations = Array.isArray(res) ? res : [];
        this.reservations = allReservations.filter(r => r.status !== 'Pending');
        if (this.reservations.length > 0) {
          this.expanded = this.reservations[0].reservationId;
        }
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (e: any) => { 
        this.reservations = [];
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  toggle(id: number) { this.expanded = this.expanded === id ? null : id; }

  isJourneyCompleted(travelDate: string): boolean {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const journey = new Date(travelDate);
    journey.setHours(0, 0, 0, 0);
    return journey < today;
  }

  canCancel(reservation: ReservationOutput): boolean {
    return reservation.status === 'Confirmed' && !this.isJourneyCompleted(reservation.travelDate);
  }

  cancel(pnr: string) {
    if (!confirm(`Cancel ticket ${pnr}?`)) return;
    this.bookingSvc.cancel(pnr).subscribe({
      next: () => { 
        this.cancelMsg = `Ticket ${pnr} cancelled.`; 
        this.ngOnInit();
        this.cdr.detectChanges();
      },
      error: (e: any) => { 
        this.cancelMsg = e.error || 'Cancellation failed.';
        this.cdr.detectChanges();
      }
    });
  }

  statusClass(s: string) {
    return { 'badge-confirmed': s === 'Confirmed', 'badge-pending': s === 'Pending', 'badge-cancelled': s === 'Cancelled' };
  }
}
