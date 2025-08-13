using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IFlightRepository _flightRepo;

        private const int MaxPassengersPerBooking = 6;

        public BookingService(
            IBookingRepository bookingRepo,
            IFlightRepository flightRepo)
        {
            _bookingRepo = bookingRepo;
            _flightRepo = flightRepo;
        }

        public async Task<BookingDetailsDto> CreateBookingAsync(BookingRequestDto dto)
        {
            try
            {
                var flight = await _flightRepo.GetFlightByIdAsync(dto.FlightId);
                if (flight == null) return null;

                // Validate passenger count
                if (dto.Passengers == null || dto.Passengers.Count is < 1 or > MaxPassengersPerBooking)
                {
                    throw new ArgumentOutOfRangeException(nameof(dto.Passengers),
                        $"You can book between 1 and {MaxPassengersPerBooking} passengers.");
                }

                // Check seat availability
                var availableSeats = await _bookingRepo.GetAvailableSeatsAsync(dto.FlightId, dto.Class, dto.Passengers.Count);
                if (availableSeats.Count < dto.Passengers.Count)
                {
                    throw new InvalidOperationException(
                        $"Only {availableSeats.Count} seats available for travel class '{dto.Class}'. " +
                        $"Cannot accommodate {dto.Passengers.Count} passengers.");
                }

                // Assign seats
                var assignedSeats = availableSeats.Take(dto.Passengers.Count).ToList();
                var passengers = dto.Passengers.Select((p, index) => new Passenger
                {
                    FullName = p.FullName,
                    Age = p.Age,
                    Gender = p.Gender,
                    PassportNumber = p.PassportNumber,
                    //SeatNumber = assignedSeats[index].SeatNumber,
                    SeatId = assignedSeats[index].SeatId,
                    SeatNumber = assignedSeats[index].SeatNumber // optional, for display
                }).ToList();

                // Calculate total fare
                var farePerPassenger = CalculateFare(dto.Class, flight);
                var totalFare = farePerPassenger * passengers.Count;

                // Create booking
                var booking = new Booking
                {
                    BookingId = Guid.NewGuid(),
                    BookingReferenceId = GenerateReferenceId(),
                    UserId = dto.UserId,
                    FlightId = dto.FlightId,
                    Class = dto.Class,
                    TotalAmount = totalFare,
                    Status = "Confirmed",
                    BookingDate = DateTime.UtcNow,
                    PassengerCount = passengers.Count,
                    Passengers = passengers
                };

                var savedBooking = await _bookingRepo.CreateBookingAsync(booking);
                await _bookingRepo.MarkSeatsAsBookedAsync(assignedSeats.Select(s => s.SeatId).ToList());

                return MapToDto(savedBooking, flight);
            }
            catch (Exception)
            {
                throw; // Optionally log and wrap exception
            }
        }

        public async Task<BookingDetailsDto> GetBookingDetailsAsync(string referenceId)
        {
            var booking = await _bookingRepo.GetBookingByReferenceIdAsync(referenceId);
            if (booking == null) return null;

            var flight = await _flightRepo.GetFlightByIdAsync(booking.FlightId);
            return MapToDto(booking, flight);
        }

        public async Task<bool> CancelBookingAsync(string referenceId)
        {
            return await _bookingRepo.CancelBookingAsync(referenceId);
        }

        public async Task<bool> RescheduleBookingAsync(string referenceId, DateTime newDate)
        {
            return await _bookingRepo.RescheduleBookingAsync(referenceId, newDate);
        }

        public async Task<BookingDetailsDto> GetBookingByIdAsync(Guid bookingId)
        {
            var booking = await _bookingRepo.GetBookingByIdAsync(bookingId);
            if (booking == null) return null;

            return new BookingDetailsDto
            {
                BookingId = booking.BookingId,
                BookingReference = booking.BookingReferenceId,
                FlightNumber = booking.Flight.FlightNumber,
                Origin = booking.Flight.Origin,
                Destination = booking.Flight.Destination,
                Class = booking.Class,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                BookingDate = booking.BookingDate,
                PassengerCount = booking.Passengers?.Count ?? 0,
                Passengers = booking.Passengers?.Select(p => new PassengerDetailsDto
                {
                    FullName = p.FullName,
                    Age = p.Age,
                    Gender = p.Gender,
                    PassportNumber = p.PassportNumber,
                    SeatNumber = p.SeatNumber
                }).ToList()
            };
        }


        public async Task<List<BookingDetailsDto>> GetAllBookingsByUserIdAsync(Guid userId)
        {
            var bookings = await _bookingRepo.GetAllBookingsByUserIdAsync(userId);
            var bookingDtos = new List<BookingDetailsDto>();

            foreach (var booking in bookings)
            {
                var flight = await _flightRepo.GetFlightByIdAsync(booking.FlightId);
                if (flight == null) continue;

                bookingDtos.Add(new BookingDetailsDto
                {
                    BookingId = booking.BookingId,
                    BookingReference = booking.BookingReferenceId,
                    Userid = booking.UserId,
                    FlightNumber = flight.FlightNumber,
                    Origin = flight.Origin,
                    Destination = flight.Destination,
                    Class = booking.Class,
                    TotalAmount = booking.TotalAmount,
                    Status = booking.Status,
                    BookingDate = booking.BookingDate,
                    DepartureTime = flight.DepartureTime,
                    ArrivalTime = flight.ArrivalTime,
                    PassengerCount = booking.Passengers?.Count ?? 0,
                    Passengers = booking.Passengers?.Select(p => new PassengerDetailsDto
                    {
                        FullName = p.FullName,
                        Age = p.Age,
                        Gender = p.Gender,
                        PassportNumber = p.PassportNumber,
                        SeatNumber = p.SeatNumber
                    }).ToList()
                });
            }

            return bookingDtos;
        }

        // ------------------------ Helpers ------------------------

        private string GenerateReferenceId() =>
            Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

        private decimal CalculateFare(string travelClass, Flight flight) =>
            travelClass switch
            {
                "Business" => flight.PriceBusiness,
                _ => flight.PriceEconomy
            };



        private BookingDetailsDto MapToDto(Booking b, Flight flight) => new BookingDetailsDto
        {
            BookingId = b.BookingId,
            BookingReference = b.BookingReferenceId,
            Userid = b.UserId,
            FlightNumber = flight.FlightNumber,
            Origin = flight.Origin,
            Destination = flight.Destination,
            Class = b.Class,
            TotalAmount = b.TotalAmount,
            Status = b.Status,
            BookingDate = b.BookingDate,
            DepartureTime = flight.DepartureTime, // ✅ Add this
            ArrivalTime = flight.ArrivalTime,     // ✅ Add this
            PassengerCount = b.PassengerCount, // Reflect count in DTO
            Passengers = b.Passengers.Select(p => new PassengerDetailsDto
            {
                FullName = p.FullName,
                Age = p.Age,
                Gender = p.Gender,
                PassportNumber = p.PassportNumber,
                SeatNumber = p.SeatNumber
            }).ToList()
        };
    }
}
