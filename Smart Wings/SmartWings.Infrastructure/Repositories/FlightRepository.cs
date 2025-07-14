using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;

namespace SmartWings.Infrastructure.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly FlightDbContext _context;
        public FlightRepository(FlightDbContext context)
        {
            _context = context;
        }
        public async Task<Flight> AddFlightAsync(Flight flight)
        {
            var addedFlight = await _context.Flights.AddAsync(flight);
            await _context.SaveChangesAsync();
            return addedFlight.Entity;
        }

        public async Task DeleteFlightAsync(Guid flightId)
        {
            var flight = await _context.Flights.FirstOrDefaultAsync(f=>f.FlightId == flightId);
            if(flight == null)
            {
                throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
            }
            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
        }

        public Task<Flight> GetFlightByIdAsync(Guid flightId)
        {
            var flight = _context.Flights.FirstOrDefaultAsync(f => f.FlightId == flightId);
            return flight;
        }

        public Task<List<Flight>> GetFlightsAsync()
        {
            var flights = _context.Flights.ToListAsync();
            return flights;
        }

        public async Task<Flight> UpdateFlightAsync(Flight updatedFlight)
        {
            var existingFlight = await _context.Flights.FindAsync(updatedFlight.FlightId);

            if (existingFlight == null)
            {
                throw new KeyNotFoundException($"Flight with ID {updatedFlight.FlightId} not found.");
            }

            // Update properties
            existingFlight.FlightNumber = updatedFlight.FlightNumber;
            existingFlight.Origin = updatedFlight.Origin;
            existingFlight.Destination = updatedFlight.Destination;
            existingFlight.DepartureTime = updatedFlight.DepartureTime;
            existingFlight.ArrivalTime = updatedFlight.ArrivalTime;
            existingFlight.Status = updatedFlight.Status;

            await _context.SaveChangesAsync();

            return existingFlight;
        }

    }
}
