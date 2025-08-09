import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FlightRevenueComponent } from './flight-revenue.component';

describe('FlightRevenueComponent', () => {
  let component: FlightRevenueComponent;
  let fixture: ComponentFixture<FlightRevenueComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FlightRevenueComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FlightRevenueComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
