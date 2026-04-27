import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TrainService } from '../../core/services/train.service';
import { BookingService, PaymentService } from '../../core/services/booking.service';
import { AuthService } from '../../core/services/auth.service';
import { TrainOutput, ReservationOutput } from '../../core/models/models';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './admin.component.html'
})
export class AdminComponent implements OnInit {
  tab: 'trains' | 'reservations' | 'payments' | 'addTrain' | 'addAdmin' | 'schedule' | 'availability' = 'trains';
  trains: TrainOutput[] = [];
  reservations: ReservationOutput[] = [];
  payments: any[] = [];
  scheduleData: any[] = [];
  loading = false;
  msg = ''; error = '';

  // Train Management
  newTrain: any = { 
    trainName: '', source: '', destination: '', 
    departureTime: '', arrivalTime: '', runningDays: 'Daily', baseFarePerKm: 1 
  };
  selectedTrainId: number | null = null;
  routes: any[] = [];
  coaches: any[] = [];
  routesSaved = false;
  coachesSaved = false;
  savingRoutes = false;
  savingCoaches = false;
  
  // Schedule
  scheduleDate = new Date().toISOString().split('T')[0];
  scheduleStation = '';

  // Availability
  availabilityDate = new Date().toISOString().split('T')[0];
  availabilityData: any[] = [];

  newAdmin = { name: '', email: '', password: '', confirmPassword: '' };

  constructor(
    private trainSvc: TrainService, 
    private bookingSvc: BookingService,
    private paymentSvc: PaymentService, 
    private authSvc: AuthService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() { this.loadTrains(); }

  setTab(t: typeof this.tab) {
    this.tab = t; this.msg = ''; this.error = '';
    if (t === 'trains') this.loadTrains();
    if (t === 'reservations') this.loadReservations();
    if (t === 'payments') this.loadPayments();
    if (t === 'schedule') this.loadSchedule();
    if (t === 'availability') this.loadAvailability();
  }

  loadTrains() {
    this.loading = true;
    console.log('Loading trains...');
    this.trainSvc.getAll().subscribe({ 
      next: r => { 
        console.log('Trains loaded:', r);
        this.trains = r; 
        this.loading = false;
        this.cdr.detectChanges();
      }, 
      error: (e) => {
        console.error('Trains error:', e);
        this.error = 'Failed to load trains';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadReservations() {
    this.loading = true;
    console.log('Loading reservations...');
    this.bookingSvc.getAll().subscribe({ 
      next: r => { 
        console.log('Reservations loaded:', r);
        this.reservations = r; 
        this.loading = false;
        this.cdr.detectChanges();
      }, 
      error: (e) => {
        console.error('Reservations error:', e);
        this.error = 'Failed to load reservations';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadPayments() {
    this.loading = true;
    console.log('Loading payments...');
    this.paymentSvc.getAll().subscribe({ 
      next: r => { 
        console.log('Payments loaded:', r);
        this.payments = r; 
        this.loading = false;
        this.cdr.detectChanges();
      }, 
      error: (e) => {
        console.error('Payments error:', e);
        this.error = 'Failed to load payments';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadSchedule() {
    this.loading = true;
    const params: any = { date: this.scheduleDate };
    if (this.scheduleStation) params.station = this.scheduleStation;
    
    this.trainSvc.getSchedule(this.scheduleDate, this.scheduleStation || undefined).subscribe({
      next: r => {
        this.scheduleData = r;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (e) => {
        this.error = 'Failed to load schedule';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadAvailability() {
    this.loading = true;
    this.availabilityData = [];
    
    this.trainSvc.getAll().subscribe({
      next: (trains) => {
        this.availabilityData = trains.map(train => {
          const coachAvailability = train.coaches.map(coach => {
            const totalSeats = coach.seatCount;
            return {
              type: coach.type,
              totalSeats: totalSeats,
              bookedSeats: 0,
              availableSeats: totalSeats
            };
          });
          return {
            trainId: train.trainId,
            trainName: train.trainName,
            source: train.source,
            destination: train.destination,
            coaches: coachAvailability
          };
        });
        
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (e) => {
        this.error = 'Failed to load availability';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  deleteTrain(id: number) {
    if (!confirm('Delete this train? This will also delete all routes and coaches.')) return;
    this.loading = true;
    this.msg = '';
    this.error = '';
    console.log('Deleting train:', id);
    this.trainSvc.deleteTrain(id).subscribe({
      next: () => { 
        console.log('Train deleted successfully');
        this.msg = 'Train deleted successfully!'; 
        this.loading = false;
        this.loadTrains();
        this.cdr.detectChanges();
      },
      error: (e) => { 
        console.error('Delete error:', e);
        this.error = 'Failed to delete train';
        this.loading = false;
        this.loadTrains();
        this.cdr.detectChanges();
      }
    });
  }

  submitTrain() {
    this.error = '';
    if (!this.newTrain.trainName.trim()) { this.error = 'Train name is required.'; return; }
    if (!this.newTrain.source.trim()) { this.error = 'Source station is required.'; return; }
    if (!this.newTrain.destination.trim()) { this.error = 'Destination station is required.'; return; }
    if (this.newTrain.source.toLowerCase() === this.newTrain.destination.toLowerCase()) { this.error = 'Source and destination cannot be the same.'; return; }
    if (!this.newTrain.departureTime) { this.error = 'Departure time is required.'; return; }
    if (!this.newTrain.arrivalTime) { this.error = 'Arrival time is required.'; return; }
    if (!this.newTrain.runningDays.trim()) { this.error = 'Running days are required.'; return; }
    if (this.newTrain.baseFarePerKm <= 0) { this.error = 'Base fare must be greater than 0.'; return; }
    
    const dto = { 
      ...this.newTrain, 
      departureTime: this.newTrain.departureTime + ':00', 
      arrivalTime: this.newTrain.arrivalTime + ':00' 
    };
    this.loading = true;
    this.trainSvc.addTrain(dto).subscribe({
      next: (res: any) => { 
        this.msg = 'Train added! Now add routes and coaches.';
        this.selectedTrainId = res.trainId;
        this.initializeRoutes();
        this.initializeCoaches();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (e: any) => {
        this.error = e.error?.title || e.error?.message || 'Failed to add train.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  initializeRoutes() {
    this.routes = [
      { stationName: this.newTrain.source, arrivalTime: this.newTrain.departureTime, departureTime: this.newTrain.departureTime, stopOrder: 1 },
      { stationName: '', arrivalTime: '', departureTime: '', stopOrder: 2 },
      { stationName: this.newTrain.destination, arrivalTime: this.newTrain.arrivalTime, departureTime: this.newTrain.arrivalTime, stopOrder: 3 }
    ];
  }

  initializeCoaches() {
    this.coaches = [
      { coachType: 'AC', seatCount: 50, priceMultiplier: 2.5 },
      { coachType: 'Sleeper', seatCount: 72, priceMultiplier: 1.0 }
    ];
  }

  addRoute() {
    this.routes.push({ stationName: '', arrivalTime: '', departureTime: '', stopOrder: this.routes.length + 1 });
  }

  removeRoute(index: number) {
    if (this.routes.length > 2) {
      this.routes.splice(index, 1);
      this.routes.forEach((r, i) => r.stopOrder = i + 1);
    }
  }

  addCoach() {
    this.coaches.push({ coachType: '', seatCount: 0, priceMultiplier: 1.0 });
  }

  removeCoach(index: number) {
    if (this.coaches.length > 1) {
      this.coaches.splice(index, 1);
    }
  }

  submitRoutes() {
    if (!this.selectedTrainId || this.savingRoutes) return;
    
    this.error = '';
    const invalidRoute = this.routes.find(r => !r.stationName?.trim() || !r.arrivalTime || !r.departureTime);
    if (invalidRoute) { this.error = 'Please fill all route details'; return; }
    
    const duplicateStation = this.routes.filter(r => r.stationName).map(r => r.stationName.toLowerCase()).some((s, i, arr) => arr.indexOf(s) !== i);
    if (duplicateStation) { this.error = 'Duplicate stations in route'; return; }

    this.savingRoutes = true;
    this.msg = '';
    const routesDto = this.routes.map(r => ({
      stationName: r.stationName,
      arrivalTime: r.arrivalTime.includes(':00') ? r.arrivalTime : r.arrivalTime + ':00',
      departureTime: r.departureTime.includes(':00') ? r.departureTime : r.departureTime + ':00',
      stopOrder: r.stopOrder
    }));

    const apiCall = this.routesSaved 
      ? this.trainSvc.updateRoutes(this.selectedTrainId, routesDto)
      : this.trainSvc.addRoutes(this.selectedTrainId, routesDto);

    apiCall.subscribe({
      next: (response: any) => {
        this.msg = this.routesSaved ? 'Routes updated successfully!' : 'Routes added successfully! Now add coaches.';
        this.routesSaved = true;
        this.savingRoutes = false;
        this.cdr.detectChanges();
      },
      error: (e) => {
        this.error = typeof e.error === 'string' ? e.error : (e.error?.message || 'Failed to save routes');
        this.savingRoutes = false;
        this.cdr.detectChanges();
      }
    });
  }

  submitCoaches() {
    if (!this.selectedTrainId || this.savingCoaches) return;
    
    this.error = '';
    const invalidCoach = this.coaches.find(c => !c.coachType || c.seatCount <= 0 || c.priceMultiplier <= 0);
    if (invalidCoach) { this.error = 'Please fill all coach details correctly'; return; }
    
    const duplicateCoach = this.coaches.map(c => c.coachType).some((t, i, arr) => arr.indexOf(t) !== i);
    if (duplicateCoach) { this.error = 'Duplicate coach types'; return; }

    this.savingCoaches = true;
    this.msg = '';

    const apiCall = this.coachesSaved
      ? this.trainSvc.updateCoaches(this.selectedTrainId, this.coaches)
      : this.trainSvc.addCoaches(this.selectedTrainId, this.coaches);

    apiCall.subscribe({
      next: (response: any) => {
        this.msg = this.coachesSaved ? 'Coaches updated successfully!' : 'Coaches added successfully! Train setup complete.';
        this.coachesSaved = true;
        this.savingCoaches = false;
        
        setTimeout(() => {
          this.tab = 'trains';
          this.loadTrains();
          this.resetForm();
          this.cdr.detectChanges();
        }, 2000);
        
        this.cdr.detectChanges();
      },
      error: (e) => {
        this.error = typeof e.error === 'string' ? e.error : (e.error?.message || 'Failed to save coaches');
        this.savingCoaches = false;
        this.cdr.detectChanges();
      }
    });
  }

  editTrain(train: TrainOutput) {
    console.log('Editing train - Full train object:', train);
    console.log('BaseFarePerKm from backend:', train.baseFarePerKm);
    console.log('Coaches from backend:', train.coaches);
    
    this.selectedTrainId = train.trainId;
    this.newTrain = {
      trainName: train.trainName,
      source: train.source,
      destination: train.destination,
      departureTime: train.departureTime,
      arrivalTime: train.arrivalTime,
      runningDays: train.runningDays,
      baseFarePerKm: train.baseFarePerKm || 2.5
    };
    
    console.log('newTrain.baseFarePerKm set to:', this.newTrain.baseFarePerKm);
    
    this.routes = train.route.map((r, i) => ({
      stationName: r.stationName,
      arrivalTime: r.arrivalTime,
      departureTime: r.departureTime,
      stopOrder: i + 1
    }));
    
    this.coaches = train.coaches.map(c => {
      console.log('Coach:', c, 'PriceMultiplier:', (c as any).priceMultiplier);
      return {
        coachType: c.type,
        seatCount: c.seatCount,
        priceMultiplier: (c as any).priceMultiplier || 1.5
      };
    });
    
    console.log('Final coaches array:', this.coaches);
    
    this.routesSaved = train.route.length > 0;
    this.coachesSaved = train.coaches.length > 0;
    this.tab = 'addTrain';
    this.cdr.detectChanges();
  }

  updateTrain() {
    if (!this.selectedTrainId) return;
    
    this.loading = true;
    this.error = '';
    this.msg = '';
    
    // Ensure times are in HH:mm:ss format
    let depTime = this.newTrain.departureTime;
    let arrTime = this.newTrain.arrivalTime;
    
    if (!depTime.includes(':00')) {
      depTime = depTime + ':00';
    }
    if (!arrTime.includes(':00')) {
      arrTime = arrTime + ':00';
    }
    
    const dto = {
      trainName: this.newTrain.trainName,
      source: this.newTrain.source,
      destination: this.newTrain.destination,
      departureTime: depTime,
      arrivalTime: arrTime,
      runningDays: this.newTrain.runningDays,
      baseFarePerKm: parseFloat(this.newTrain.baseFarePerKm)
    };

    console.log('Updating train with data:', dto);

    this.trainSvc.updateTrain(this.selectedTrainId, dto).subscribe({
      next: (response: any) => {
        console.log('Update response:', response);
        // Check if response is a string or object
        if (typeof response === 'string') {
          this.msg = response;
        } else if (response && response.text) {
          this.msg = response.text;
        } else {
          this.msg = 'Train updated successfully!';
        }
        this.loading = false;
        this.loadTrains(); // Refresh the trains list
        this.cdr.detectChanges();
      },
      error: (e) => {
        console.error('Update train error:', e);
        console.error('Error details:', e.error);
        
        // Parse error properly
        if (typeof e.error === 'string') {
          this.error = e.error;
        } else if (e.error && e.error.message) {
          this.error = e.error.message;
        } else if (e.error && e.error.title) {
          this.error = e.error.title;
        } else if (e.message) {
          this.error = e.message;
        } else {
          this.error = 'Failed to update train. Please check console for details.';
        }
        
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  resetForm() {
    this.selectedTrainId = null;
    this.routes = [];
    this.coaches = [];
    this.routesSaved = false;
    this.coachesSaved = false;
    this.savingRoutes = false;
    this.savingCoaches = false;
    this.newTrain = { trainName: '', source: '', destination: '', departureTime: '', arrivalTime: '', runningDays: 'Daily', baseFarePerKm: 1 };
  }

  cancelEdit() {
    this.resetForm();
    this.tab = 'trains';
  }

  submitAdmin() {
    this.error = '';
    if (!this.newAdmin.name.trim()) { this.error = 'Admin name is required.'; return; }
    if (this.newAdmin.name.trim().length < 2) { this.error = 'Name must be at least 2 characters.'; return; }
    if (!this.newAdmin.email.trim()) { this.error = 'Email is required.'; return; }
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.newAdmin.email)) { this.error = 'Please enter a valid email.'; return; }
    if (!this.newAdmin.password) { this.error = 'Password is required.'; return; }
    if (this.newAdmin.password.length < 8) { this.error = 'Password must be at least 8 characters.'; return; }
    if (!/[A-Z]/.test(this.newAdmin.password)) { this.error = 'Password must contain an uppercase letter.'; return; }
    if (!/[a-z]/.test(this.newAdmin.password)) { this.error = 'Password must contain a lowercase letter.'; return; }
    if (!/[0-9]/.test(this.newAdmin.password)) { this.error = 'Password must contain a number.'; return; }
    if (!/[!@#$%^&*]/.test(this.newAdmin.password)) { this.error = 'Password must contain a special character (!@#$%^&*).'; return; }
    if (!this.newAdmin.confirmPassword) { this.error = 'Please confirm your password.'; return; }
    if (this.newAdmin.password !== this.newAdmin.confirmPassword) { this.error = 'Passwords do not match.'; return; }
    
    this.authSvc.registerAdmin(this.newAdmin as any).subscribe({
      next: () => { 
        this.msg = 'Admin registered successfully!'; 
        this.newAdmin = { name: '', email: '', password: '', confirmPassword: '' };
        this.cdr.detectChanges();
      },
      error: (e: any) => {
        this.error = e.error || 'Failed to register admin.';
        this.cdr.detectChanges();
      }
    });
  }

  statusClass(s: string) {
    return { 'badge-confirmed': s === 'Confirmed', 'badge-pending': s === 'Pending', 'badge-cancelled': s === 'Cancelled' };
  }
}
