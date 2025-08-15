import { Component } from '@angular/core';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

interface Passenger {
  passengerId: string;
  fullName: string;
  age: number;
  gender: string;
  passportNumber: string;
  seatNumber: string;
  seatClass: string;
}

interface Booking {
  bookingId: string;
  flightId: string;
  flightNumber: string;
  origin: string;
  destination: string;
  departureTime: string;
  bookingDate: string;
  userId: string;
  userName: string;
  email: string;
  price: number;
  passengers: Passenger[];
  departureDate?: string;
}

@Component({
  selector: 'app-getallbookings',
  standalone: true,
  imports: [FormsModule, CommonModule, HttpClientModule],
  templateUrl: './getallbookings.component.html',
  styleUrls: ['./getallbookings.component.css'],
})
export class GetallbookingsComponent {
  flightNumber: string = '';
  selectedDate: string = ''; // new date filter
  bookings: Booking[] = [];
  loading: boolean = false;
  totalRevenue: number = 0;

  private apiUrl = 'http://localhost:5152/api/Dashboard/bookings';

  constructor(private http: HttpClient) {}

  fetchBookings() {
    if (!this.flightNumber) {
      return;
    }

    this.loading = true;

    // Build URL with optional date parameter
    let url = `${this.apiUrl}/${this.flightNumber}`;
    if (this.selectedDate) {
      url += `?date=${this.selectedDate}`;
    }

    this.http.get<Booking[]>(url).subscribe({
      next: (data) => {
        this.bookings = data;
        this.calculateTotalRevenue();
        this.loading = false;
      },
      error: (error) => {
        console.error('Error fetching bookings', error);
        this.bookings = [];
        this.totalRevenue = 0;
        this.loading = false;
      },
    });
  }

  private calculateTotalRevenue() {
    this.totalRevenue = this.bookings.reduce((sum, booking) => sum + booking.price, 0);
  }
}
