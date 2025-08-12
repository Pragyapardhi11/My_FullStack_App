import { CommonModule, DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import SearchFlight from '../../search-flight';
import { SearchFlightService } from '../../search-flight.service';

@Component({
  selector: 'app-search-flights',
  imports: [CommonModule, FormsModule, DatePipe],
  templateUrl: './search-flights.component.html',
  styleUrl: './search-flights.component.css',
})
export class SearchFlightsComponent {
  // This component is responsible for searching flights
  origin: string = '';
  destination: string = '';
  departureTime: Date | null = null;

  flights: SearchFlight[] = [];
  isLoading = false;
  errMsg = '';

  constructor(
    private searchFlightService: SearchFlightService,
    private router: Router
  ) {}

  searchFlights() {
    this.isLoading = true;
    this.errMsg = '';

    this.searchFlightService
      .getFlights(this.origin, this.destination, this.departureTime)
      .subscribe({
        next: (flights) => {
          this.flights = flights;
          this.isLoading = false;
        },
        error: (err) => {
          this.errMsg = 'Error fetching flights';
          this.isLoading = false;
        },
      });
  }
  bookFlight(flightId: string) {
    this.router.navigate(['/user/dashboard/book-flight', flightId]);
  }
}
