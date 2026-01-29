using ConsoleAppMachineTest.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Menu
{
    public class AdminMenu
    {
        private readonly IScheduleService _scheduleService;

        public AdminMenu(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        public async Task ShowAsync()
        {
            while (true)
            {
                
                Console.WriteLine("\n--- ADMIN MENU ---");
                Console.WriteLine("1. Add Schedule");
                Console.WriteLine("2. View All Schedules");
                Console.WriteLine("3. Search Schedule By ID");
                Console.WriteLine("4. Update Schedule");
                Console.WriteLine("0. Logout");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await _scheduleService.AddScheduleAsync();
                        break;

                    case "2":
                        await _scheduleService.ViewSchedulesAsync();
                        break;

                    case "3":
                        await _scheduleService.SearchScheduleByIdAsync();
                        break;

                    case "4":
                        await _scheduleService.UpdateScheduleAsync();
                        break;

                    case "0":
                        Console.WriteLine("Logging out...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
