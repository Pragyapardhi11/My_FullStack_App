import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent {
  email = '';
  password = '';

  private loginUrl = 'http://localhost:5152/api/auth/login';

  constructor(private http: HttpClient, private router: Router) {}

  login() {
    if (!this.email || !this.password) {
      alert('Please enter email and password');
      return;
    }

    this.http
      .post<any>(this.loginUrl, { email: this.email, password: this.password })
      .subscribe({
        next: (res) => {
          // Save token and user info in sessionStorage
          sessionStorage.setItem('token', res.token);
          sessionStorage.setItem('user', JSON.stringify(res.user));
          sessionStorage.setItem('userId', res.user.id); // Store userId separately for easy access

          // Redirect based on role
          if (res.user.role === 'Admin') {
            this.router.navigate(['/admin/dashboard']);
          } else {
            this.router.navigate(['/user/dashboard']);
          }
        },
        error: (err) => {
          alert('Login failed: Invalid email or password');
          console.error(err);
        },
      });
  }
}
