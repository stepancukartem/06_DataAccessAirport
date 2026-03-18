using System.Collections.Generic;

namespace DataAccessAirport.Models
{
    public class Airplane
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int AirplaneTypeId { get; set; }

        public AirplaneType AirplaneType { get; set; }

        public ICollection<Flight> Flights { get; set; }
    }
}