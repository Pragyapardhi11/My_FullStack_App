import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-book-flight',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule,
  ],
  templateUrl: './book-flight.component.html',
  styleUrls: ['./book-flight.component.css']
})
export class BookFlightComponent implements OnInit {
  flightId!: string;
  flight: any;
  passengers: any[] = [{ fullName: '', age: 0, gender: '', passportNumber: '' }];
  selectedClass: string = '';
  classOptions: string[] = ['Economy', 'Business', 'First'];

  private flightUrl = '/api/flight'; // Base API URL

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
      next: res => this.flight = res,
      error: err => alert('Failed to load flight details')
    });
  }

  addPassenger() {
    this.passengers.push({ fullName: '', age: 0, gender: '', passportNumber: '' });
  }

  proceedToPayment() {
    const userId = sessionStorage.getItem('userId');
    if (!userId) {
      alert('User not logged in.');
      this.router.navigate(['/login']);
      return;
    }

    const bookingData = {
      userId: userId,
      flightId: this.flightId,
      class: this.selectedClass,
      passengers: this.passengers
    };

    sessionStorage.setItem('pendingBooking', JSON.stringify(bookingData));
    this.router.navigate(['/user/payment']);
  }
}
