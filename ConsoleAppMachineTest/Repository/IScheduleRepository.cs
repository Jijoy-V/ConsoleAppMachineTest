using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Repository
{
    public interface IScheduleRepository
    {
        Task AddScheduleAsync(int flightId, int depAirportId,
            DateTime depTime, int arrAirportId, DateTime arrDate, TimeSpan arrTime);

        Task GetAllSchedulesAsync();

        Task GetScheduleByIdAsync(int scheduleId);

        Task UpdateScheduleAsync(int scheduleId, int flightId, int depAirportId,
            DateTime depTime, int arrAirportId, DateTime arrDate, TimeSpan arrTime);
    }
}
