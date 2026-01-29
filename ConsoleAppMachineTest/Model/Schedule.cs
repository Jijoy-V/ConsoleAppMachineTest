using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Model
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int FlightId { get; set; }
        public int DepartureAirportId { get; set; }
        public DateTime DepartureTime { get; set; }
        public int ArrivalAirportId { get; set; }
        public DateTime ArrivalDate { get; set; }
        public TimeSpan ArrivalTime { get; set; }
    }
}


