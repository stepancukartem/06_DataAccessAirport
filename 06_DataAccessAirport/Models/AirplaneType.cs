using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessAirport.Models
{
    public class AirplaneType
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Airplane> Airplanes { get; set; }
    }
}
