using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Airplane_management_system.Flight
{
    // MODEL LAYER
    public class FlightModel
    {
        public string FlightID { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
    }
}
