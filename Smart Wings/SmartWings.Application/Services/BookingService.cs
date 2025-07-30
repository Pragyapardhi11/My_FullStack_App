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
        private readonly IBookingRepository _bookingRepo; // Booking data access
        private readonly IFlightRepository _flightRepo;   // Flight data access

        public BookingService(IBookingRepository bookingRepo, IFlightRepository flightRepo)
        {
            _bookingRepo = bookingRepo;
            _flightRepo = flightRepo;
        }

        public async Task<BookingDetailsDto> CreateBookingAsync(BookingRequestDto dto)
        {
            try
            {
                // Retrieve the selected flight's full details from the DB
                var flight = await _flightRepo.GetFlightByIdAsync(dto.FlightId);
                if (flight == null) return null; // Flight doesn't exist

                // Randomly assign seat number based on class and aircraft info
                var seat = GenerateSeatNumber(dto.Class, flight.AirCraft);

                // Determine fare for selected class
                var fare = CalculateFare(dto.Class, flight);

                // Construct booking object
                var booking = new Booking
                {
                    BookingId = Guid.NewGuid(), // Generate unique ID
                    UserId = dto.UserId,
                    FlightId = dto.FlightId,
                    SeatNumber = seat,
                    Class = dto.Class,
                    TotalAmount = fare
                };

                // Save booking via repository (which sets date, status, reference ID)
                var savedBooking = await _bookingRepo.CreateBookingAsync(booking);

                // Map entity to DTO and return it
                return MapToDto(savedBooking);
            }
            catch (Exception)
            {
                // Log exception if needed
                throw;
            }
        }

        public async Task<BookingDetailsDto> GetBookingDetailsAsync(string referenceId)
        {
            try
            {
                var booking = await _bookingRepo.GetBookingByReferenceIdAsync(referenceId);
                return booking == null ? null : MapToDto(booking); // Null if not found
            }
            catch (Exception)
            {
                // Log exception if needed
                throw;
            }
        }

        public async Task<bool> CancelBookingAsync(string referenceId)
        {
            try
            {
                return await _bookingRepo.CancelBookingAsync(referenceId);
            }
            catch (Exception)
            {
                // Log exception if needed
                throw;
            }
        }

        public async Task<bool> RescheduleBookingAsync(string referenceId, DateTime newDate)
        {
            try
            {
                return await _bookingRepo.RescheduleBookingAsync(referenceId, newDate);
            }
            catch (Exception)
            {
                // Log exception if needed
                throw;
            }
        }

        // ------------------------ Helper Methods ------------------------

        // Generates a random seat number based on travel class and aircraft.
        private string GenerateSeatNumber(string travelClass, AirCraft aircraft)
        {
            int maxSeats = travelClass switch
            {
                "Business" => aircraft.BusinessSeats,
                _ => aircraft.EconomySeats
            };

            int number = new Random().Next(1, maxSeats + 1); // Random seat within class capacity
            string prefix = travelClass.StartsWith("B") ? "B" : "E"; // Add prefix to visually differentiate

            return $"{prefix}{number:D3}"; // Format: "B023" or "E104"
        }

        // Calculates the fare for the selected class from flight data.
        private decimal CalculateFare(string travelClass, Flight flight) =>
            travelClass switch
            {
                "Business" => flight.PriceBusiness,
                _ => flight.PriceEconomy
            };

        // Maps Booking entity to BookingDetailsDto.
        private BookingDetailsDto MapToDto(Booking b) => new BookingDetailsDto
        {
            Userid=b.UserId,
            BookingId=b.BookingId,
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
