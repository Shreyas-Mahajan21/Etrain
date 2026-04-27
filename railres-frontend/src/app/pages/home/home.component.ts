import { Component, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TrainService } from '../../core/services/train.service';
import { TrainOutput } from '../../core/models/models';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './home.component.html'
})
export class HomeComponent {
  search = { source: '', destination: '', date: '' };
  results: TrainOutput[] = [];
  loading = false;
  searched = false;
  error = '';
  today = new Date().toISOString().split('T')[0];

  constructor(
    private trainService: TrainService, 
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    this.search.date = this.today;
  }

  doSearch() {
    this.error = '';
    if (!this.search.source.trim()) { this.error = 'Please enter source station.'; return; }
    if (!this.search.destination.trim()) { this.error = 'Please enter destination station.'; return; }
    if (this.search.source.toLowerCase() === this.search.destination.toLowerCase()) { this.error = 'Source and destination cannot be the same.'; return; }
    if (!this.search.date) { this.error = 'Please select a travel date.'; return; }
    
    this.loading = true; 
    this.searched = false;
    this.results = [];
    
    this.trainService.search(this.search.source, this.search.destination, this.search.date).subscribe({
      next: (res) => { 
        this.results = res; 
        this.searched = true; 
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (e: any) => { 
        this.error = e.error?.message || e.error || e.message || 'Search failed. Is the backend running?'; 
        this.loading = false;
        this.searched = true;
        this.cdr.detectChanges();
      }
    });
  }

  book(train: TrainOutput) {
    this.router.navigate(['/book'], {
      state: { train, date: this.search.date, from: this.search.source, to: this.search.destination }
    });
  }
}
