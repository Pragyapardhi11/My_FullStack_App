import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent {
  // Login properties
  email = '';
  password = '';
  isLoading = false;
  loginErrorMessage = '';

  // Registration properties
  showRegister = false;
  username = '';
  registerEmail = '';
  registerPassword = '';
  confirmPassword = '';
  role = 'User';
  isRegistering = false;
  errorMessage = '';
  successMessage = '';

  private loginUrl = `${environment.apiBaseUrl}/auth/login`;
  private registerUrl = `${environment.apiBaseUrl}/auth/register`;

  constructor(private http: HttpClient, private router: Router) {}

  login() {
    if (!this.email || !this.password) {
      this.loginErrorMessage = 'Please enter email and password';
      return;
    }

    this.isLoading = true;
    this.loginErrorMessage = '';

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
          this.loginErrorMessage = 'Login failed: Invalid email or password';
          console.error(err);
        },
        complete: () => {
          this.isLoading = false;
        }
      });
  }

  register() {
    if (!this.username || !this.registerEmail || !this.registerPassword || !this.confirmPassword) {
      this.errorMessage = 'Please fill all the fields';
      return;
    }

    if (this.registerPassword !== this.confirmPassword) {
      this.errorMessage = 'Passwords do not match';
      return;
    }

    this.isRegistering = true;
    this.errorMessage = '';
    this.successMessage = '';

    const body = {
      username: this.username,
      email: this.registerEmail,
      password: this.registerPassword,
      role: this.role
    };

    this.http.post<any>(this.registerUrl, body).subscribe({
      next: (res) => {
        this.successMessage = 'Registration successful! You can now login.';
        // Clear registration form
        this.username = '';
        this.registerEmail = '';
        this.registerPassword = '';
        this.confirmPassword = '';
        this.role = 'User';
        
        // Switch back to login form after a delay
        setTimeout(() => {
          this.showRegister = false;
          this.successMessage = '';
        }, 2000);
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Registration failed';
        console.error(err);
      },
      complete: () => {
        this.isRegistering = false;
      }
    });
  }

  toggleRegister() {
    console.log('toggleRegister called, current showRegister:', this.showRegister);
    this.showRegister = !this.showRegister;
    console.log('toggleRegister new showRegister:', this.showRegister);
    // Clear all error messages when toggling
    this.loginErrorMessage = '';
    this.errorMessage = '';
    this.successMessage = '';
  }
}
