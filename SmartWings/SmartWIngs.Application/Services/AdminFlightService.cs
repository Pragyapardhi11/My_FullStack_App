using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class AdminFlightService : IAdminFlightService
    {
        private readonly IFlightRepository _flightRepository;

        public AdminFlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<List<FlightDTO>> GetAllFlightsAsync()
        {
            var flights = await _flightRepository.GetAllFlightsAsync();
            return flights.Select(MapToDTO).ToList();
        }

        public async Task<FlightDTO> GetFlightByIdAsync(int flightId)
        {
            var flight = await _flightRepository.GetFlightByIdAsync(flightId);
            return flight == null ? null : MapToDTO(flight);
        }

        public async Task<FlightDTO> AddFlightAsync(FlightDTO flightDto)
        {
            var flight = MapToEntity(flightDto);
            var addedFlight = await _flightRepository.AddFlightAsync(flight);
            return MapToDTO(addedFlight);
        }

        public async Task UpdateFlightAsync(FlightDTO flightDto)
        {
            var flight = MapToEntity(flightDto);
            await _flightRepository.UpdateFlightAsync(flight);
        }

        public async Task<bool> DeleteFlightAsync(int flightId)
        {
            return await _flightRepository.DeleteFlightAsync(flightId);
        }

        // Helper method to convert domain model to DTO
        private FlightDTO MapToDTO(Flight flight)
        {
            return new FlightDTO
            {
                FlightId = flight.FlightId,
                FlightName = flight.FlightName,
                StartLocation = flight.StartLocation,
                Destination = flight.Destination,
                Date = flight.Date,
                Time = flight.Time,

                TotalSeats = flight.Seats?.TotalSeats ?? 0,
                AvailableSeats = flight.Seats?.AvailableSeats ?? 0,

                EconomySeats = flight.Seats?.EconomySeats ?? 0,
                BusinessSeats = flight.Seats?.BusinessSeats ?? 0,
                FirstClassSeats = flight.Seats?.FirstClassSeats ?? 0,

                EconomyPrice = flight.Seats?.EconomyPrice ?? 0,
                BusinessPrice = flight.Seats?.BusinessPrice ?? 0,
                FirstClassPrice = flight.Seats?.FirstClassPrice ?? 0
            };
        }


        // Helper method to convert DTO to domain model
        private Flight MapToEntity(FlightDTO dto)
        {
            return new Flight
            {
                FlightId = dto.FlightId,
                FlightName = dto.FlightName,
                StartLocation = dto.StartLocation,
                Destination = dto.Destination,
                Date = dto.Date,
                Time = dto.Time,

                Seats = new SeatInfo
                {
                    TotalSeats = dto.TotalSeats,
                    AvailableSeats = dto.AvailableSeats,

                    EconomySeats = dto.EconomySeats,
                    BusinessSeats = dto.BusinessSeats,
                    FirstClassSeats = dto.FirstClassSeats,

                    EconomyPrice = dto.EconomyPrice,
                    BusinessPrice = dto.BusinessPrice,
                    FirstClassPrice = dto.FirstClassPrice
                }
            };
        }

    }
}
