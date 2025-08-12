import { Component } from '@angular/core';
import SearchFlight from '../../search-flight';
import { SearchFlightService } from '../../search-flight.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-view-flights',
  imports: [FormsModule,CommonModule],
  templateUrl: './view-flights.component.html',
  styleUrl: './view-flights.component.css'
})
export class ViewFlightsComponent {
  flights: SearchFlight[] = [];
  isLoading = false;
  errMsg = '';

  origin="";
  destination="";
  departureTime: Date | null = null;

  constructor(private searchFlightService: SearchFlightService) {}

  ngOnInit() {
    this.loadFlights();
  }

  loadFlights() {
    this.isLoading = true;
    this.errMsg = '';

    this.searchFlightService.getFlights(this.origin, this.destination, this.departureTime)
      .subscribe({
        next: (flights) => {
          this.flights = flights;
          this.isLoading = false;
        },
        error: (err) => {
          this.errMsg = 'Error fetching flights';
          this.isLoading = false;
        }
      });
  }
}
