using ConsoleAppMachineTest.Menu;
using ConsoleAppMachineTest.Repository;
using ConsoleAppMachineTest.Services;
using ConsoleAppMachineTest.Utilities;

namespace ConsoleAppMachineTest
{
    public class FlightApp
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== AIRLINE MANAGEMENT SYSTEM ===");

            // Auth setup
            IAuthRepository authRepository = new AuthRepository();
            IAuthService authService = new AuthService(authRepository);

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Validations.ReadPassword();

            var user = await authService.LoginAsync(username, password);

            if (user != null)
            {
                Console.WriteLine($"\nWelcome Admin {user.UserName}");

                // Schedule setup
                IScheduleRepository scheduleRepository = new ScheduleRepository();
                IScheduleService scheduleService = new ScheduleService(scheduleRepository);

                AdminMenu adminMenu = new AdminMenu(scheduleService);
                await adminMenu.ShowAsync();
            }
            else
            {
                Console.WriteLine("\nInvalid credentials. Access denied.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
