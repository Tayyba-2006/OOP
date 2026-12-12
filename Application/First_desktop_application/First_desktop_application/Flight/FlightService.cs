
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Airplane_management_system.History;

namespace Airplane_management_system.Flight
{
    // SERVICE LAYER
    public class FlightService
    {
        public FlightRepository _flightRepo;
        public HistoryService _historyService;

        public FlightService(FlightRepository fr, HistoryService hs)
        {
            _flightRepo = fr;
            _historyService = hs;
        }

        // READ: Get all flights
        public List<FlightModel> GetAllFlights()
        {
            return _flightRepo.LoadData();
        }

        // READ: Find flight by ID
        public FlightModel GetFlightById(string id)
        {
            return _flightRepo.GetById(id);
        }

        // CREATE: Add flight
        public bool AddFlight(FlightModel flight)
        {
            FlightModel existing = _flightRepo.GetById(flight.FlightID);

            if (existing != null)
            {
                return false;
            }

            bool result = _flightRepo.AddFlight(flight);

            if (result)
            {
                _historyService.LogAction(
                    "Flight " + flight.FlightID + " Added");
            }

            return result;
        }

        // UPDATE: Update flight
        public bool UpdateFlight(string oldId, FlightModel newFlight)
        {
            FlightModel f = _flightRepo.GetById(oldId);

            if (f == null)
            {
                return false;
            }

            FlightModel existing = _flightRepo.GetById(newFlight.FlightID);

            if (existing != null && newFlight.FlightID != oldId)
            {
                return false;
            }

            int bookedSeats = f.TotalSeats - f.AvailableSeats;

            if (newFlight.TotalSeats < bookedSeats)
            {
                return false;
            }

            newFlight.AvailableSeats =
                newFlight.TotalSeats - bookedSeats;

            bool result = _flightRepo.UpdateFlight(oldId, newFlight);

            if (result)
            {
                _historyService.LogAction(
                    "Flight " + oldId + " Updated");
            }

            return result;
        }

        // DELETE: Delete flight
        public bool DeleteFlight(string id)
        {
            bool result = _flightRepo.DeleteFlight(id);

            if (result)
            {
                _historyService.LogAction(
                    "Flight " + id + " Deleted");
            }

            return result;
        }

        // SORT: Sort flights by Flight ID
        public List<FlightModel> SortFlights()
        {
            List<FlightModel> flights = GetAllFlights();

            flights = flights.OrderBy(f => f.FlightID).ToList();

            _historyService.LogAction(
                "Flights sorted by ID");

            return flights;
        }

        // UPDATE: Change available seats
        public bool UpdateAvailableSeats(string flightId, int change)
        {
            FlightModel f = _flightRepo.GetById(flightId);

            if (f == null)
            {
                return false;
            }

            int newSeats = f.AvailableSeats + change;

            if (newSeats < 0 || newSeats > f.TotalSeats)
            {
                return false;
            }

            return _flightRepo.UpdateAvailableSeats(flightId, newSeats);
        }

        // SEARCH AND FILTER

        // PARTIAL MATCH
        public List<FlightModel> PartialMatch(string letters)
        {
            List<FlightModel> flights = _flightRepo.LoadData();
            List<FlightModel> result = new List<FlightModel>();

            foreach (FlightModel f in flights)
            {
                if (f.FlightID.Contains(letters))
                {
                    result.Add(f);
                }
            }

            return result;
        }

        // NUMERIC RANGE
        public List<FlightModel> NumericRange(int min, int max)
        {
            List<FlightModel> flights = _flightRepo.LoadData();
            List<FlightModel> result = new List<FlightModel>();

            foreach (FlightModel f in flights)
            {
                if (f.TotalSeats >= min && f.TotalSeats <= max)
                {
                    result.Add(f);
                }
            }

            return result;
        }

        // EXACT MATCH
        public FlightModel ExactMatch(string id)
        {
            return _flightRepo.GetById(id);
        }
    }
}
