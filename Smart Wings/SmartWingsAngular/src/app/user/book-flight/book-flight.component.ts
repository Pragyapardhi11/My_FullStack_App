import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-book-flight',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './book-flight.component.html',
  styleUrls: ['./book-flight.component.css'],
})
export class BookFlightComponent implements OnInit {
  flightId!: string;
  flight: any;
  passengers = [{ fullName: '', age: 0, gender: '', passportNumber: '' }];
  selectedClass = '';
  classOptions = ['Economy', 'Business'];
  private flightUrl = 'http://localhost:5152/api/flights';
  private bookingUrl = 'http://localhost:5152/api/bookings';

  constructor(
    private http: HttpClient,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.flightId = this.route.snapshot.paramMap.get('id')!;
    this.loadFlightDetails();
  }

  loadFlightDetails() {
    this.http.get(`${this.flightUrl}/${this.flightId}`).subscribe({
      next: (res) => (this.flight = res),
      error: (err) => alert('Failed to load flight details'),
    });
  }

  addPassenger() {
    if (this.passengers.length >= 6) {
      alert('Maximum 6 passengers allowed per booking.');
      return;
    }
    this.passengers.push({
      fullName: '',
      age: 0,
      gender: '',
      passportNumber: '',
    });
  }

  proceedToPayment() {
    const userJson = sessionStorage.getItem('user');
    const user = userJson ? JSON.parse(userJson) : null;

    const userId = user?.userId; // match the API response property

    if (!userId) {
      alert('Please log in first.');
      this.router.navigate(['/login']);
      return;
    }

    const bookingData = {
      userId: userId,
      flightId: this.flightId,
      class: this.selectedClass,
      passengers: this.passengers,
    };

    sessionStorage.setItem('pendingBooking', JSON.stringify(bookingData));
    this.router.navigate(['/user/payment']);
  }
}
