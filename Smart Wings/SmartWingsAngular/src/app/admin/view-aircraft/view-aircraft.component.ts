import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ViewAircraft } from './view-aircraft';
import { HttpClient } from '@angular/common/http';
import { Router,RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-view-aircraft',
  imports: [FormsModule,CommonModule],
  templateUrl: './view-aircraft.component.html',
  styleUrl: './view-aircraft.component.css'
})
export class ViewAircraftComponent {
  aircrafts: ViewAircraft[] = [];

  constructor(private http: HttpClient,private router: Router) {}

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

  editAircraft(airCraftId: string) {
    // Implement edit functionality
    console.log(airCraftId);
    this.router.navigate(['/admin/dashboard/edit-aircraft', airCraftId]);
  }

  deleteAircraft(airCraftId: string) {
    if (confirm("Are you sure you want to delete this aircraft?")) {
      this.http.delete(`http://localhost:5152/api/flights/aircrafts/${airCraftId}`).subscribe(
        () => {
          this.aircrafts = this.aircrafts.filter(a => a.airCraftId !== airCraftId);
        },
        (error: any) => {
          console.error('Error deleting aircraft:', error);
        }
      );
    }
  }

}
