import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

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
}

@Component({
  selector: 'app-getallbookings',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './getallbookings.component.html',
  styleUrls: ['./getallbookings.component.css']
})
export class GetallbookingsComponent implements OnInit {
  bookings: Booking[] = [];
  flightNumber: string = '';   // keep null/empty initially
  departureDate?: string;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    // Do nothing initially (no default flight preloaded)
  }

  getAllBookings(): void {
    if (!this.flightNumber.trim()) {
      this.bookings = [];
      return;
    }

    let url = `http://localhost:5152/api/Dashboard/bookings/${this.flightNumber.trim()}`;
    if (this.departureDate) {
      url += `?departureDate=${this.departureDate}`;
    }

    this.http.get<Booking[]>(url).subscribe({
      next: (data) => this.bookings = data,
      error: (err) => {
        console.error('Error fetching bookings', err);
        this.bookings = [];
      }
    });
  }
}
