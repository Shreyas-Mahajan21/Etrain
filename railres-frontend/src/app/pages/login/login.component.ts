import { Component, AfterViewInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { DotLottie } from '@lottiefiles/dotlottie-web';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule, RouterLink],
  templateUrl: './login.component.html',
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
export class LoginComponent implements AfterViewInit {
  form = { email: '', password: '' };
  error = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  ngAfterViewInit() {
    new DotLottie({
      canvas: document.querySelector('#metro-rail-login') as HTMLCanvasElement,
      src: '/metro-rail.json',
      loop: true,
      autoplay: true,
    });
  }

  submit() {
    this.error = '';
    if (!this.form.email.trim()) { this.error = 'Email is required.'; return; }
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.form.email)) { this.error = 'Please enter a valid email.'; return; }
    if (!this.form.password) { this.error = 'Password is required.'; return; }
    if (this.form.password.length < 6) { this.error = 'Password must be at least 6 characters.'; return; }
    
    this.loading = true;
    this.auth.login(this.form).subscribe({
      next: () => this.router.navigate(['/']),
      error: () => { this.error = 'Invalid email or password.'; this.loading = false; }
    });
  }
}
