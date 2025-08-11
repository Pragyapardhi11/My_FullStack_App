import { Routes } from '@angular/router';

import { AboutComponent } from './public/about/about.component';
import { ContactComponent } from './public/contact/contact.component';
import { HomeComponent } from './public/home/home.component';
import { LoginComponent } from './public/login/login.component';
import { RegisterComponent } from './public/register/register.component';

// Import user components
import { BookFlightComponent } from './user/book-flight/book-flight.component';
import { NotificationsComponent } from './user/notifications/notifications.component';
import { PaymentComponent } from './user/payment/payment.component';
import { SearchFlightsComponent } from './user/search-flights/search-flights.component';
import { ViewBookingsComponent } from './user/view-bookings/view-bookings.component';

// Import admin components

import { AddAircraftComponent } from './admin/add-aircraft/add-aircraft.component';
import { AddFlightComponent } from './admin/add-flight/add-flight.component';
import { DashboardComponent } from './admin/dashboard/dashboard.component';
import { FlightRevenueComponent } from './admin/flight-revenue/flight-revenue.component';
import { ViewAircraftComponent } from './admin/view-aircraft/view-aircraft.component';
import { ViewFlightsComponent } from './admin/view-flights/view-flights.component';
import { GetallbookingsComponent } from './admin/getallbookings/getallbookings.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'about', component: AboutComponent },
  { path: 'contact', component: ContactComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },

  // User routes
  { path: 'user/search-flights', component: SearchFlightsComponent },
  { path: 'user/book-flight/:id', component: BookFlightComponent },
  { path: 'user/view-bookings', component: ViewBookingsComponent },
  { path: 'user/payment', component: PaymentComponent },
  { path: 'user/notifications', component: NotificationsComponent },

  // Admin routes with children
  {
    path: 'admin/dashboard',
    component: DashboardComponent,
    children: [
      { path: 'view-flights', component: ViewFlightsComponent },
      { path: 'add-flight', component: AddFlightComponent },
      { path: 'add-aircraft', component: AddAircraftComponent },
      { path: 'view-aircraft', component: ViewAircraftComponent },
      { path: 'flight-revenue', component: FlightRevenueComponent },
      {path:'getallbookings',component:GetallbookingsComponent},
      { path: '', redirectTo: 'view-flights', pathMatch: 'full' },
    ],
  },

  // Fallback
  { path: '**', redirectTo: '', pathMatch: 'full' },
];
