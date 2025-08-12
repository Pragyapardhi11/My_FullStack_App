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
  styleUrls: ['./book-flight.component.css']
})
export class BookFlightComponent implements OnInit {
  flightId!: string;
  flight: any;
  passengers = [{ fullName: '', age: 0, gender: '', passportNumber: '' }];
  selectedClass = '';
  classOptions = ['Economy', 'Business'];
  private flightUrl = 'http://localhost:5152/api/flights';
  private bookingUrl = 'http://localhost:5152/api/Booking/book';

  constructor(private http: HttpClient, private route: ActivatedRoute, private router: Router) {}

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
    if (this.passengers.length >= 6) {
      alert('Maximum 6 passengers allowed per booking.');
      return;
    }
    this.passengers.push({ fullName: '', age: 0, gender: '', passportNumber: '' });
  }

// proceedToPayment() {
//   const userJson = sessionStorage.getItem('user');
//   const user = userJson ? JSON.parse(userJson) : null;

//   const userId = user?.userId; // ✅ Use 'id' as per login response

//   if (!userId) {
//     alert('Please log in first.');
//     this.router.navigate(['/login']);
//     return;
//   }

//   const bookingData = {
//     userId: userId,
//     flightId: this.flightId,
//     class: this.selectedClass,
//     passengers: this.passengers
//   };

//   sessionStorage.setItem('pendingBooking', JSON.stringify(bookingData));
//   this.router.navigate(['/user/payment']);
// }

// proceedToPayment() {
//   const userJson = sessionStorage.getItem('user');
//   const user = userJson ? JSON.parse(userJson) : null;
//   const userId = user?.userId; // ✅ Use 'id' as per login response

//   if (!userId) {
//     alert('Please log in first.');
//     this.router.navigate(['/login']);
//     return;
//   }

//   if (!this.selectedClass) {
//     alert('Please select a travel class.');
//     return;
//   }

//   const bookingPayload = {
//     userId: userId,
//     flightId: this.flightId,
//     class: this.selectedClass,
//     passengers: this.passengers
//   };

//   // ✅ Call backend to create booking
//   this.http.post(this.bookingUrl, bookingPayload).subscribe({
//     next: (res: any) => {
//       // ✅ Save booking data to sessionStorage
//       sessionStorage.setItem('pendingBooking', JSON.stringify({
//         bookingId: res.bookingId,
//         totalAmount: res.totalAmount,
//         passengers: res.passengers,
//         flightId: res.flightId
//       }));

//       // ✅ Redirect to payment page
//       this.router.navigate(['/user/payment']);
//     },
//     error: err => {
//       alert('❌ Booking failed. Please try again.');
//     }
//   });
// }


proceedToPayment() {
  const userJson = sessionStorage.getItem('user');
  const user = userJson ? JSON.parse(userJson) : null;
  const userId = user?.userId;

  if (!userId) {
    alert('Please log in first.');
    this.router.navigate(['/login']);
    return;
  }

  if (!this.selectedClass) {
    alert('Please select a travel class.');
    return;
  }

  if (!this.passengers || this.passengers.length === 0) {
    alert('Please add at least one passenger before proceeding.');
    return;
  }

  // Optional: Validate passenger fields
  const hasIncompletePassenger = this.passengers.some(p =>
    !p.fullName || !p.age || !p.gender || !p.passportNumber
  );

  if (hasIncompletePassenger) {
    alert('Please fill in all passenger details.');
    return;
  }

  const bookingPayload = {
    userId: userId,
    flightId: this.flightId,
    class: this.selectedClass,
    passengers: this.passengers
  };

  this.http.post(this.bookingUrl, bookingPayload).subscribe({
    next: (res: any) => {
      sessionStorage.setItem('pendingBooking', JSON.stringify({
        bookingId: res.bookingId,
        totalAmount: res.totalAmount,
        passengers: res.passengers,
        flightId: res.flightId
      }));
      this.router.navigate(['/user/payment']);
    },
    error: err => {
      alert('❌ Booking failed. Please try again.');
    }
  });
}


}
