using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IFlightRepository _flightRepo;

        public BookingService(IBookingRepository bookingRepo, IFlightRepository flightRepo)
        {
            _bookingRepo = bookingRepo;
            _flightRepo = flightRepo;
        }



        public async Task<BookingDetailsDto> CreateBookingAsync(BookingRequestDto dto)
        {
            //Retrieves full flight details from DB using the selected FlightId
            //We need this to access seat capacity, route, fare info, etc.
            var flight = await _flightRepo.GetFlightByIdAsync(dto.FlightId);
            if (flight == null) return null;


            //Randomly assigns a seat number
            var seat = GenerateSeatNumber(dto.Class, flight.AirCraft);

            //Based on selected class and flight’s internal fare structure
            var fare = CalculateFare(dto.Class, flight);


            //Constructs the actual booking entity with required data
            var booking = new Booking

            {
                BookingId = Guid.NewGuid(),
                UserId = dto.UserId,
                FlightId = dto.FlightId, // when we select the flight id the origin ,destination ,date will already given 
                SeatNumber = seat,
                Class = dto.Class,
                TotalAmount = fare
            };

            //Passes your booking object to the repository 
            //Repo does:
            //Generates BookingReference
            //Assigns BookingDate
            //Sets Status = "Confirmed"
            //Saves to database
            var savedBooking = await _bookingRepo.CreateBookingAsync(booking);

            //Converts saved booking to a readable BookingDetailsDto
            //Sent back to frontend for confirmation

            return MapToDto(savedBooking);
        }



        public async Task<BookingDetailsDto> GetBookingDetailsAsync(string referenceId)
        {
            var booking = await _bookingRepo.GetBookingByReferenceIdAsync(referenceId);
            return booking == null ? null : MapToDto(booking);
        }



        public async Task<bool> RescheduleBookingAsync(string referenceId, DateTime newDate)
        {
            return await _bookingRepo.RescheduleBookingAsync(referenceId, newDate);
        }

        public async Task<bool> CancelBookingAsync(string referenceId)
        {
            return await _bookingRepo.CancelBookingAsync(referenceId);
        }





        //----Helper Methods----





        private string GenerateSeatNumber(string travelClass, AirCraft aircraft)
        {
            int maxSeats = travelClass switch
            {
                "Business" => aircraft.BusinessSeats,
                _ => aircraft.EconomySeats
            };

            int number = new Random().Next(1, maxSeats + 1);
            string prefix = travelClass.StartsWith("B") ? "B" : "E";  // Optional visual prefix

            return $"{prefix}{number:D3}";  // e.g. "B023" or "E119"
        }

        private decimal CalculateFare(string travelClass, Flight flight) =>
            travelClass switch
            {
                "Business" => flight.PriceBusiness,
                _ => flight.PriceEconomy
            };

        private BookingDetailsDto MapToDto(Booking b) => new BookingDetailsDto
        {
            BookingReference = b.BookingReferenceId,
            FlightNumber = b.Flight.FlightNumber,
            Origin = b.Flight.Origin,
            Destination = b.Flight.Destination,
            SeatNumber = b.SeatNumber,
            Class = b.Class,
            TotalAmount = b.TotalAmount,
            Status = b.Status,
            BookingDate = b.BookingDate
        };

    }
}
