
USE AirManagemetDB;

CREATE TABLE Flights
(
    FlightID VARCHAR(50) PRIMARY KEY,
    Departure VARCHAR(100),
    Arrival VARCHAR(100),
    FlightDate VARCHAR(50),
    FlightTime VARCHAR(50),
    TotalSeats INT,
    AvailableSeats INT
);
