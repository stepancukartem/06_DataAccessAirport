using DataAccessAirport.Context;

namespace _06_DataAccessAirport
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (AirportDbContext db = new AirportDbContext())
            {
                Console.WriteLine("Database created successfully");
            }

            Console.ReadLine();
        }
    }
}