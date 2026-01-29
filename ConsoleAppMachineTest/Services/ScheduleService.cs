using ConsoleAppMachineTest.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public Task ViewSchedulesAsync()
        {
            return _scheduleRepository.GetAllSchedulesAsync();
        }

        public async Task AddScheduleAsync()
        {

        }
        public async Task SearchScheduleByIdAsync()
        {
            Console.Write("Enter Schedule ID: ");
            int scheduleId = int.Parse(Console.ReadLine());

            await _scheduleRepository.GetScheduleByIdAsync(scheduleId);
        }

        public async Task UpdateScheduleAsync()
        {
            Console.Write("Schedule ID: ");
            int scheduleId = int.Parse(Console.ReadLine());

            Console.Write("Flight ID: ");
            int flightId = int.Parse(Console.ReadLine());

            Console.Write("Departure Airport ID: ");
            int depAirportId = int.Parse(Console.ReadLine());

            Console.Write("Departure Time (yyyy-MM-dd HH:mm): ");
            DateTime depTime = DateTime.Parse(Console.ReadLine());

            Console.Write("Arrival Airport ID: ");
            int arrAirportId = int.Parse(Console.ReadLine());

            Console.Write("Arrival Date (yyyy-MM-dd): ");
            DateTime arrDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Arrival Time (HH:mm): ");
            TimeSpan arrTime = TimeSpan.Parse(Console.ReadLine());

            await _scheduleRepository.UpdateScheduleAsync(
                scheduleId,
                flightId,
                depAirportId,
                depTime,
                arrAirportId,
                arrDate,
                arrTime);

            Console.WriteLine("Schedule updated successfully!");
        }
    }
}
