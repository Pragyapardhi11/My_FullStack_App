export default interface SearchFlight {
    flightId : string;
    flightNumber : string;
    origin : string;
    destination : string;
    departureTime : Date;
    arrivalTime : Date;
    status : string;
    priceEconomy : number;
    priceBusiness : number;
}
