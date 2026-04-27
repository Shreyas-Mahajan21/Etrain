import { Component, AfterViewInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { DotLottie } from '@lottiefiles/dotlottie-web';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, CommonModule, RouterLink],
  templateUrl: './register.component.html',
  styles: [`
    button {
      -webkit-tap-highlight-color: transparent !important;
      outline: none !important;
    }
    button:focus {
      outline: none !important;
    }
    button:active {
      outline: none !important;
    }
  `]
})
export class RegisterComponent implements AfterViewInit {
  form = { name: '', email: '', password: '', confirmPassword: '' };
  error = ''; success = ''; loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  ngAfterViewInit() {
    new DotLottie({
      canvas: document.querySelector('#metro-rail-register') as HTMLCanvasElement,
      src: '/metro-rail.json',
      loop: true,
      autoplay: true,
    });
  }

  submit() {
    this.error = ''; this.success = '';
    if (!this.form.name.trim()) { this.error = 'Full name is required.'; return; }
    if (this.form.name.trim().length < 2) { this.error = 'Name must be at least 2 characters.'; return; }
    if (!this.form.email.trim()) { this.error = 'Email is required.'; return; }
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.form.email)) { this.error = 'Please enter a valid email.'; return; }
    if (!this.form.password) { this.error = 'Password is required.'; return; }
    if (this.form.password.length < 6) { this.error = 'Password must be at least 6 characters.'; return; }
    if (!/[A-Z]/.test(this.form.password)) { this.error = 'Password must contain an uppercase letter.'; return; }
    if (!/[a-z]/.test(this.form.password)) { this.error = 'Password must contain a lowercase letter.'; return; }
    if (!/[0-9]/.test(this.form.password)) { this.error = 'Password must contain a number.'; return; }
    if (!/[!@#$%^&*]/.test(this.form.password)) { this.error = 'Password must contain a special character (!@#$%^&*).'; return; }
    if (!this.form.confirmPassword) { this.error = 'Please confirm your password.'; return; }
    if (this.form.password !== this.form.confirmPassword) { this.error = 'Passwords do not match.'; return; }
    
    this.loading = true;
    this.auth.register(this.form).subscribe({
      next: () => { 
        this.success = 'Registered! Redirecting...'; 
        this.loading = false;
        setTimeout(() => this.router.navigate(['/login']), 1500); 
      },
      error: (e: any) => { 
        this.error = e.error?.message || e.error || e.message || 'Registration failed.'; 
        this.loading = false; 
      }
    });
  }
}
