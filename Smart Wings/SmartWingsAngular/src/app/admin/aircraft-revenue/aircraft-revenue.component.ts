import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-aircraft-revenue',
  imports: [FormsModule, CommonModule],
  templateUrl: './aircraft-revenue.component.html',
  styleUrls: ['./aircraft-revenue.component.css'],
})
export class AircraftRevenueComponent {
  aircraftModel: string = '';
  revenue: number | null = null;
  errorMessage: string = '';
  loading: boolean = false;
  
  constructor(private http: HttpClient) {}

  getRevenue() {
    this.errorMessage = '';
    this.revenue = null;

    if (!this.aircraftModel.trim()) {
      this.errorMessage = 'Please enter an aircraft model.';
      return;
    }

    this.loading = true;
    const url = `http://localhost:5152/api/Dashboard/revenue/${this.aircraftModel.trim()}`;

    this.http
      .get<number>(url, { responseType: 'text' as 'json' }) // force to treat response as text then parse number
      .subscribe({
        next: (res) => {
          this.revenue = parseFloat(res as unknown as string);
          this.loading = false;
        },
        error: (err) => {
          this.errorMessage = 'Failed to fetch revenue. Please try again.';
          this.loading = false;
        },
      });
  }
}
