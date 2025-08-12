import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ViewAircraft } from './view-aircraft';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-view-aircraft',
  imports: [FormsModule,CommonModule],
  templateUrl: './view-aircraft.component.html',
  styleUrl: './view-aircraft.component.css'
})
export class ViewAircraftComponent {
  aircrafts: ViewAircraft[] = [];

  constructor(private http: HttpClient) {}

  ngOnInit(){
    this.loadAircrafts();
  }

  private loadAircrafts() {
    this.http.get<ViewAircraft[]>('http://localhost:5152/api/flights/aircrafts').subscribe(
      (data: ViewAircraft[]) => {
        this.aircrafts = data;
      },
      (error: any) => {
        console.error('Error fetching aircrafts:', error);
      }
    );
  }

  editAircraft(aircraft: ViewAircraft) {
    // Implement edit functionality
  }

  deleteAircraft(aircraftId: string) {
    this.http.delete(`http://localhost:5152/api/flights/aircrafts/${aircraftId}`).subscribe(
      () => {
        this.aircrafts = this.aircrafts.filter(a => a.aircraftId !== aircraftId);
      },
      (error: any) => {
        console.error('Error deleting aircraft:', error);
      }
    );
  }

}
