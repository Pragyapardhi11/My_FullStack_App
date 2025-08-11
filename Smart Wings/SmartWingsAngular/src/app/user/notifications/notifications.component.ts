import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './notifications.component.html',
  styleUrls: ['./notifications.component.css']
})
export class NotificationsComponent implements OnInit {
  notifications: any[] = [];
  loading = true;
  errorMessage = '';

  private notificationsUrl = '/api/notifications'; // Adjust to match your backend route

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    const userId = sessionStorage.getItem('userId');
    if (!userId) {
      this.errorMessage = 'User not logged in.';
      this.loading = false;
      return;
    }

    this.http.get<any[]>(`${this.notificationsUrl}/user/${userId}`).subscribe({
      next: (data) => {
        this.notifications = data;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = 'Failed to load notifications.';
        this.loading = false;
      }
    });
  }
}
