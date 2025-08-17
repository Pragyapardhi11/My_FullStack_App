import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-viewpastbookings',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './viewpastbookings.component.html',
  styleUrl: './viewpastbookings.component.css'
})
export class ViewpastbookingsComponent implements OnInit {
  bookings: any[] = [];
  userId: string = '';
  loading: boolean = false;

  private bookingUrl = 'http://localhost:5152/api/Booking';

  constructor(private http: HttpClient, private router: Router) {}

  ngOnInit(): void {
  const userJson = sessionStorage.getItem('user');
  if (!userJson) {
    console.error('User not found in sessionStorage.');
    return;
  }

  const user = JSON.parse(userJson);
  this.userId = user.userId || user.id;

  if (!this.userId) {
    console.error('User ID is missing - cannot fetch bookings.');
    return;
  }

  this.fetchBookings();
}

  fetchBookings(): void {
    this.loading = true;
    this.http.get<any[]>(`${this.bookingUrl}/user/${this.userId}/bookings`)
      .subscribe({
        next: (data) => {
          this.bookings = data;
          this.loading = false;
        },
        error: (err) => {
          console.error('Error fetching bookings:', err);
          this.loading = false;
        }
      });
  }

canCancel(booking: any): boolean {
  if (booking.status !== 'Confirmed') return false;

  const now = new Date();
  const departure = new Date(booking.departureTime);
  const timeDiffInHours = (departure.getTime() - now.getTime()) / (1000 * 60 * 60);

  // ✅ Allow cancellation only if journey is at least 8 hours away
  return departure > now && timeDiffInHours >= 8;
}



  // cancelBooking(bookingId: string): void {
  //   if (!confirm('Are you sure you want to cancel this booking?')) return;

  //   this.http.delete(`${this.bookingUrl}/${bookingId}`)
  //     .subscribe({
  //       next: () => {
  //         this.bookings = this.bookings.filter(b => b.bookingId !== bookingId);
  //         alert('Booking cancelled successfully.');
  //       },
  //       error: (err) => {
  //         console.error('Error cancelling booking:', err);
  //         alert('Failed to cancel booking. Please try again.');
  //       }
  //     });
  // }

//   cancelBooking(bookingId: string): void {
//   if (!confirm('Are you sure you want to cancel this booking?')) return;

//   this.http.delete(`${this.bookingUrl}/${bookingId}`)
//     .subscribe({
//       next: () => {
//         // ✅ Update status locally
//         const booking = this.bookings.find(b => b.bookingId === bookingId);
//         if (booking) {
//           booking.status = 'Cancelled';
//         }

//         alert('Booking cancelled successfully.');
//       },
//       error: (err) => {
//         console.error('Error cancelling booking:', err);
//         alert('Failed to cancel booking. Please try again.');
//       }
//     });
// }
cancelBooking(referenceId: string): void {
  const confirmed = confirm('Are you sure you want to cancel this booking?');
  if (!confirmed) return;

  this.http.put(`${this.bookingUrl}/cancel/${referenceId}`, null)
    .subscribe({
      next: () => {
        const booking = this.bookings.find(b => b.bookingReference === referenceId);
        if (booking) {
          booking.status = 'Cancelled';
        }
        alert('Booking cancelled successfully.');
      },
      error: (err) => {
        console.error('Cancellation failed:', err);
        alert('Failed to cancel booking. Please try again.');
      }
    });
}

getDisplayStatus(booking: any): string {
  const now = new Date();
  const departure = new Date(booking.departureTime);

  if (departure > now) {
    return booking.status; // 'Confirmed' or 'Cancelled'
  }

  // Past departure
  return booking.status === 'Confirmed' ? 'Visited' : 'Not Visited';
}


}
