using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SmartWings.Application.Interfaces;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.Repositories; 

namespace SmartWings.Application.Services
{
    public class UserFlightService : IUserFlightService
    {
        private readonly IFlightRepository _flightRepository;
        public UserFlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public Task<List<Flight>> GetAllFlightsAsync()
        {
            return Task.Run(() => _flightRepository.GetAllFlightsAsync());
        }
        public Task<Flight> GetFlightByIdAsync(int flightId)
        {
            return Task.Run(() => _flightRepository.GetFlightByIdAsync(flightId));
        }
    }
}
