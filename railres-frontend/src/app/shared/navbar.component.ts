import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, CommonModule],
  templateUrl: './navbar.component.html'
})
export class NavbarComponent implements OnInit {
  role: string | null = null;
  menuOpen = false;

  constructor(public auth: AuthService) {}

  ngOnInit() { this.auth.role$.subscribe((r: string | null) => this.role = r); }

  logout() { this.auth.logout(); this.menuOpen = false; }
}
