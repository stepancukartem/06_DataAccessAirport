using System;

namespace DataAccessAirport.Models
{
    public class Flight
    {
        public int Id { get; set; }

        public DateTime DepartureTime { get; set; }

        public int FromCityId { get; set; }

        public City FromCity { get; set; }

        public int ToCityId { get; set; }

        public City ToCity { get; set; }

        public int AirplaneId { get; set; }

        public Airplane Airplane { get; set; }
    }
}