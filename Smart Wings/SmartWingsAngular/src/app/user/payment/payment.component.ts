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

  // Added for modal handling
  showSuccessModal: boolean = false;

  constructor(private http: HttpClient, private router: Router) {}

  ngOnInit(): void {
    const bookingData = localStorage.getItem('pendingBooking');
    if (bookingData) {
      // TODO: Replace with actual API call to fetch amount from backend
      this.amount = 5000;
    }
  }

  processPayment() {
    // Process payment logic here
    this.showSuccessModal = true; // Show modal after successful payment
  }

  closeModal() {
    this.showSuccessModal = false;
    this.router.navigate(['/user/notifications']);
  }
}
