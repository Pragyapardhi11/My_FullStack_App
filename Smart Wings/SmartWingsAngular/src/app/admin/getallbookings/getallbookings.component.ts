import { Component } from '@angular/core';
import { HttpClient, HttpParams, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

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
}

@Component({
  selector: 'app-getallbookings',
  standalone: true,
  imports: [FormsModule, CommonModule, HttpClientModule],  // add HttpClientModule here
  templateUrl: './getallbookings.component.html',
  styleUrls: ['./getallbookings.component.css'],
})
export class GetallbookingsComponent {
  flightNumber: string = '';
  departureDate?: string;

  bookings: Booking[] = [];
  loading: boolean = false;

  // Your actual backend URL
  private apiUrl = 'http://localhost:5152/api/Dashboard/bookings';

  constructor(private http: HttpClient) {}

  fetchBookings() {
    if (!this.flightNumber) {
      return;
    }

    this.loading = true;

    let params = new HttpParams().set('flightNumber', this.flightNumber);

    if (this.departureDate) {
      const isoDate = new Date(this.departureDate).toISOString();
      params = params.set('departureDate', isoDate);
    }

    this.http.get<Booking[]>(this.apiUrl, { params }).subscribe({
      next: (data) => {
        this.bookings = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error fetching bookings', error);
        this.bookings = [];
        this.loading = false;
      },
    });
  }
}
