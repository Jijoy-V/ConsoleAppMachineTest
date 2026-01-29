using ClassLibraryDBConnection;
using ConsoleAppMachineTest.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Repository
{
    public class ScheduleRepository : IScheduleRepository
    {

        //field
        private readonly string _connectionString;

        //Dependency Injection
        public ScheduleRepository() //IConfigurationManager configuration
        {
            //_connectionString = configuration.GetConnectionString("CSwin");
            _connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;
        }
        public async Task AddScheduleAsync(int flightId, int depAirportId,
            DateTime depTime, int arrAirportId, DateTime arrDate, TimeSpan arrTime)
        {
            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_AddSchedule", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FlightId", flightId);
            cmd.Parameters.AddWithValue("@DepartureAirportId", depAirportId);
            cmd.Parameters.AddWithValue("@DepartureTime", depTime);
            cmd.Parameters.AddWithValue("@ArrivalAirportId", arrAirportId);
            cmd.Parameters.AddWithValue("@ArrivalDate", arrDate);
            cmd.Parameters.AddWithValue("@ArrivalTime", arrTime);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task GetAllSchedulesAsync()
        {
            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_GetAllSchedules", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            Console.WriteLine("\n--- SCHEDULE LIST ---");

            while (await dr.ReadAsync())
            {
                Console.WriteLine(
                    $"{dr["ScheduleId"],-5} | {dr["FlightName"],-15} | " +
                    $"{dr["DepartureAirport"],-20} -> {dr["ArrivalAirport"],-20} | " +
                    $"{dr["DepartureTime"]}");
            }
        }

        public async Task GetScheduleByIdAsync(int scheduleId)
        {
            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_GetScheduleById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                Console.WriteLine("\n--- SCHEDULE DETAILS ---");
                Console.WriteLine($"Schedule ID          : {dr["ScheduleId"]}");
                Console.WriteLine($"Flight ID            : {dr["FlightId"]}");
                Console.WriteLine($"Departure Airport ID : {dr["DepartureAirportId"]}");
                Console.WriteLine($"Departure Time       : {dr["DepartureTime"]}");
                Console.WriteLine($"Arrival Airport ID   : {dr["ArrivalAirportId"]}");
                Console.WriteLine($"Arrival Date         : {dr["ArrivalDate"]}");
                Console.WriteLine($"Arrival Time         : {dr["ArrivalTime"]}");
            }
            else
            {
                Console.WriteLine("Schedule not found.");
            }
        }

        public async Task UpdateScheduleAsync(int scheduleId, int flightId,
            int depAirportId, DateTime depTime,
            int arrAirportId, DateTime arrDate, TimeSpan arrTime)
        {
            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_UpdateSchedule", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
            cmd.Parameters.AddWithValue("@FlightId", flightId);
            cmd.Parameters.AddWithValue("@DepartureAirportId", depAirportId);
            cmd.Parameters.AddWithValue("@DepartureTime", depTime);
            cmd.Parameters.AddWithValue("@ArrivalAirportId", arrAirportId);
            cmd.Parameters.AddWithValue("@ArrivalDate", arrDate);
            cmd.Parameters.AddWithValue("@ArrivalTime", arrTime);

            await cmd.ExecuteNonQueryAsync();
        }
    }

}
