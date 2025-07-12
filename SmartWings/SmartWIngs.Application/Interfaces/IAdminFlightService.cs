using System.Collections.Generic;
using System.Threading.Tasks;
using SmartWings.Application.DTOs;

namespace SmartWings.Application.Interfaces
{
    public interface IAdminFlightService
    {
        Task<List<FlightDTO>> GetAllFlightsAsync();
        Task<FlightDTO> GetFlightByIdAsync(int flightId);
        Task<FlightDTO> AddFlightAsync(FlightDTO flightDto);
        Task UpdateFlightAsync(FlightDTO flightDto);
        Task<bool> DeleteFlightAsync(int flightId);
    }
}
