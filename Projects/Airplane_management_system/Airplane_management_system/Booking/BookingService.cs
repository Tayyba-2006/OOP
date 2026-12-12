
using System;
using System.Collections.Generic;
using Airplane_management_system.Flight;

namespace Airplane_management_system.Booking
{
    public class BookingService
    {
        public BookingRepository _bookingRepo;
        public FlightService _flightService;

        public BookingService(BookingRepository br, FlightService fs)
        {
            _bookingRepo = br;
            _flightService = fs;
        }

        public List<FlightModel> SearchFlights(string dep, string arr)
        {
            List<FlightModel> flights = _flightService.GetAllFlights();
            List<FlightModel> result = new List<FlightModel>();

            foreach (FlightModel f in flights)
            {
                if (f.Departure == dep && f.Arrival == arr)
                {
                    result.Add(f);
                }
            }

            return result;
        }

        public bool BookSeat(string flightId)
        {
            FlightModel flight = _flightService.GetFlightById(flightId);

            if (flight == null)
                return false;

            if (flight.AvailableSeats <= 0)
                return false;

            bool bookingAdded = _bookingRepo.AddBooking(flightId);

            if (bookingAdded)
            {
                _flightService.UpdateAvailableSeats(flightId, -1);
                return true;
            }

            return false;
        }

        public bool CancelBooking(string flightId)
        {
            FlightModel flight = _flightService.GetFlightById(flightId);

            if (flight == null)
                return false;

            bool bookingDeleted = _bookingRepo.DeleteBooking(flightId);

            if (bookingDeleted)
            {
                _flightService.UpdateAvailableSeats(flightId, +1);
                return true;
            }

            return false;
        }
    }
}
