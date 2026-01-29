using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Services
{
    public interface IScheduleService
    {
        Task ViewSchedulesAsync();
        Task AddScheduleAsync();
        Task SearchScheduleByIdAsync();
        Task UpdateScheduleAsync();
    }
}
