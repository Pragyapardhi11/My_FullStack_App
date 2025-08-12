import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.css']
})
export class PaymentComponent implements OnInit {
  amount: number = 0;
  paymentMethod: string = '';
  upiId: string = '';
  cardNumber: string = '';
  expiryDate: string = '';
  cvv: string = '';
  bookingId: string = '';
  userId: string = '';
  showSuccessModal: boolean = false;
  private paymentUrl = 'http://localhost:5152/api/payment/process';

  constructor(private http: HttpClient, private router: Router) {}

  ngOnInit() {
    const bookingJson = sessionStorage.getItem('pendingBooking');
    const userJson = sessionStorage.getItem('user');

    if (!bookingJson || !userJson) {
      alert('Missing booking or user data.');
      this.router.navigate(['/user/search-flights']);
      return;
    }

    const booking = JSON.parse(bookingJson);
    const user = JSON.parse(userJson);

    this.bookingId = booking.bookingId;
    this.amount = booking.totalAmount;
    this.userId = user.id;
  }

  processPayment() {
    if (!this.paymentMethod) {
      alert('❌ Please select a payment method.');
      return;
    }

    if (this.paymentMethod === 'UPI') {
      if (!this.upiId || !this.upiId.includes('@')) {
        alert('❌ Please enter a valid UPI ID.');
        return;
      }
    }

    if (this.paymentMethod === 'Credit Card') {
      const expiryValid = /^\d{4}-\d{2}$/.test(this.expiryDate); // YYYY-MM format
      if (!this.cardNumber || this.cardNumber.length !== 16 || !this.cvv || this.cvv.length !== 3 || !expiryValid) {
        alert('❌ Please enter valid card details.');
        return;
      }
    }

    const payload = {
      bookingId: this.bookingId,
      userId: this.userId,
      paymentMethod: this.paymentMethod,
      upiId: this.paymentMethod === 'UPI' ? this.upiId : null,
      cardNumber: this.paymentMethod === 'Credit Card' ? this.cardNumber : null,
      expiryDate: this.paymentMethod === 'Credit Card' ? this.expiryDate : null,
      cvv: this.paymentMethod === 'Credit Card' ? this.cvv : null
    };

    this.http.post(this.paymentUrl, payload).subscribe({
      next: (res: any) => {
        sessionStorage.removeItem('pendingBooking');
        this.bookingId = res.bookingId;
        this.showSuccessModal = true; // Show modal
      },
      error: (err) => {
        alert(err.error?.message || '❌ Payment failed. Please try again.');
      }
    });
  }

  closeModal() {
    this.showSuccessModal = false;
    this.router.navigate(['/user/booking-details', this.bookingId]);
  }
}
