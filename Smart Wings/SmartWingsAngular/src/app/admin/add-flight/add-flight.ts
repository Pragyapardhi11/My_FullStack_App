export interface AddFlight {
  flightNumber: string;
  origin: string;
  destination: string;
  departureTime: Date;
  arrivalTime: Date;
  aircraftId: string;
  status: string;
  priceEconomy: number;
  priceBusiness: number;
}

export interface Aircraft {
  airCraftId: string;
  model: string;
  totalSeats: number;
  economySeats: number;
  businessSeats: number;
}