import { Component, Inject, PLATFORM_ID } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { isPlatformBrowser } from '@angular/common';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent {
  private isBrowser: boolean;

  constructor(private router: Router, @Inject(PLATFORM_ID) private platformId: Object) {
    this.isBrowser = isPlatformBrowser(this.platformId);
  }

  get isLoggedIn(): boolean {
    if (this.isBrowser) {
      return !!sessionStorage.getItem('token');
    }
    return false; // Or some safe default when not in browser environment
  }

  logout() {
    if (this.isBrowser) {
      sessionStorage.clear();
    }
    this.router.navigate(['/login']);
  }
}
