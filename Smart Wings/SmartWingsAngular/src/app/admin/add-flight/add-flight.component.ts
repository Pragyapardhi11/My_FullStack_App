import { Component } from '@angular/core';
import { AddFlight, Aircraft } from './add-flight';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-add-flight',
  imports: [FormsModule,CommonModule],
  templateUrl: './add-flight.component.html',
  styleUrl: './add-flight.component.css'
})
export class AddFlightComponent {
  newFlight: AddFlight = {
    flightNumber: '',
    origin: '',
    destination: '',
    departureTime: new Date(),
    arrivalTime: new Date(),
    aircraftId: '',
    status: '',
    priceEconomy: 0,
    priceBusiness: 0
  };

  aircraftList: Aircraft[] = [];

  successMessage: string | null = null;
  errorMessage: string | null = null;

  isAdded :boolean = false;

   private postUrl = 'http://localhost:5152/api/flights';
   private getAircraftUrl = 'http://localhost:5152/api/flights/aircrafts';

  constructor(private http: HttpClient) {}
  
  ngOnInit(){
      this.http.get<Aircraft[]>(this.getAircraftUrl).subscribe(
        (response: Aircraft[]) => {
          this.aircraftList = response;
        },
        (error) => {
          console.error('Error fetching aircraft list:', error);
        }
      );
  }

  addFlight() {
  const flightToSend = {
    ...this.newFlight,
    departureTime: new Date(this.newFlight.departureTime).toISOString(),
    arrivalTime: new Date(this.newFlight.arrivalTime).toISOString()
  };

  console.log(flightToSend);

  this.http.post(this.postUrl, flightToSend).subscribe(
    (response) => {
      this.successMessage = 'Flight added successfully!';
      this.errorMessage = null;
    },
    (error) => {
      console.error('Error adding flight:', error);
      this.errorMessage = 'Failed to add flight. Please try again.';
    }
  );

  this.newFlight = {
    flightNumber: '',
    origin: '',
    destination: '',
    departureTime: new Date(),
    arrivalTime: new Date(),
    aircraftId: '',
    status: '',
    priceEconomy: 0,
    priceBusiness: 0
  };

  this.isAdded = true;
}

}
