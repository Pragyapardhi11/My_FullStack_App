using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Domain; // Assuming Flight is defined in SmartWIngs.Domain namespace

namespace SmartWings.Application.Interfaces
{
    public interface IUserFlightService
    {
        Task<List<Flight>> GetAllFlightsAsync();
        Task<Flight> GetFlightByIdAsync(int flightId);


    }
}
