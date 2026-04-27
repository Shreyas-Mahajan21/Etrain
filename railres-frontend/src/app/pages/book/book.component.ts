import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TrainService } from '../../core/services/train.service';
import { BookingService, PaymentService } from '../../core/services/booking.service';
import { PassengerDto, ReservationOutput, TrainOutput } from '../../core/models/models';

@Component({
  selector: 'app-book',
  standalone: true,
  imports: [FormsModule, CommonModule, RouterLink],
  templateUrl: './book.component.html'
})
export class BookComponent implements OnInit {
  train!: TrainOutput;
  date = ''; fromStation = ''; toStation = '';
  coachType = '';
  passengers: PassengerDto[] = [{ name: '', gender: 'Male', age: 0 }];
  fare: number | null = null;
  fareLoading = false;
  booking = false;
  error = '';
  booked: ReservationOutput | null = null;
  paying = false;
  paid = false;
  payError = '';

  coachTypes = ['AC', '2A', '3A', 'Sleeper', 'General', 'CC', 'EC'];
  genders = ['Male', 'Female', 'Other'];

  get availableCoachTypes(): string[] {
    return this.train?.coaches?.map(c => c.type) ?? [];
  }

  constructor(
    private router: Router, 
    private trainSvc: TrainService,
    private bookingSvc: BookingService, 
    private paymentSvc: PaymentService,
    private cdr: ChangeDetectorRef
  ) {
    const nav = this.router.getCurrentNavigation();
    const state = nav?.extras?.state as any;
    if (!state?.train) { this.router.navigate(['/']); return; }
    this.train = state.train;
    this.date = state.date;
    this.fromStation = state.from;
    this.toStation = state.to;
  }

  ngOnInit() {}

  get stations(): string[] {
    const stops = this.train?.route?.map(r => r.stationName) ?? [];
    const allStations = [this.train?.source, ...stops, this.train?.destination].filter(Boolean) as string[];
    return [...new Set(allStations)];
  }

  loadFare() {
    if (!this.coachType || !this.fromStation || !this.toStation) return;
    if (this.fromStation === this.toStation) { this.error = 'Source and destination cannot be the same.'; return; }
    this.error = '';
    this.fareLoading = true; this.fare = null;
    this.trainSvc.getFare(this.train.trainId, this.fromStation, this.toStation, this.coachType).subscribe({
      next: (r) => { this.fare = r.fare * this.passengers.length; this.fareLoading = false; },
      error: () => { this.fareLoading = false; }
    });
  }

  addPassenger() { if (this.passengers.length < 6) this.passengers.push({ name: '', gender: 'Male', age: 0 }); }
  removePassenger(i: number) { if (this.passengers.length > 1) this.passengers.splice(i, 1); }

  submit() {
    this.error = '';
    if (!this.fromStation.trim()) { this.error = 'Please select from station.'; return; }
    if (!this.toStation.trim()) { this.error = 'Please select to station.'; return; }
    if (this.fromStation === this.toStation) { this.error = 'Source and destination cannot be the same.'; return; }
    if (!this.coachType) { this.error = 'Please select a coach type.'; return; }
    if (this.passengers.some(p => !p.name.trim())) { this.error = 'All passenger names are required.'; return; }
    if (this.passengers.some(p => p.age < 1 || p.age > 125)) { this.error = 'Passenger age must be between 1 and 125.'; return; }
    if (this.passengers.some(p => !p.gender)) { this.error = 'All passenger genders are required.'; return; }
    
    this.booking = true;
    this.bookingSvc.book({
      trainId: this.train.trainId, travelDate: this.date,
      fromStation: this.fromStation, toStation: this.toStation,
      coachType: this.coachType, passengers: this.passengers
    }).subscribe({
      next: (res) => { 
        this.booked = res; 
        this.booking = false;
        this.cdr.detectChanges();
      },
      error: (e: any) => { 
        this.error = e.error || 'Booking failed.'; 
        this.booking = false;
        this.cdr.detectChanges();
      }
    });
  }

  pay() {
    if (!this.booked) return;
    this.paying = true; this.payError = '';
    this.paymentSvc.pay({
      reservationId: this.booked.reservationId,
      amount: this.booked.totalAmount,
      pnr: this.booked.pnr
    }).subscribe({
      next: () => { 
        this.paid = true; 
        this.paying = false;
        this.cdr.detectChanges();
      },
      error: (e: any) => { 
        this.payError = e.error?.message || e.error || 'Payment failed.';
        
        if (this.booked) {
          this.bookingSvc.deletePending(this.booked.pnr).subscribe({
            next: () => {
              this.payError += ' Booking has been deleted.';
              this.paying = false;
              this.booked = null;
              this.cdr.detectChanges();
            },
            error: () => {
              this.paying = false;
              this.cdr.detectChanges();
            }
          });
        } else {
          this.paying = false;
          this.cdr.detectChanges();
        }
      }
    });
  }

  confirmCancel() {
    const confirmed = confirm('Are you sure you want to cancel this booking? This action cannot be undone.');
    if (confirmed) {
      this.router.navigate(['/']);
    }
  }
}
