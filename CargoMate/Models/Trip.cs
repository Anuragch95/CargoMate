using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoMate.Models
{
    public class Trip
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public string VehicleNumber { get; set; }
        public string DriverName { get; set; }
        public string ConductorName { get; set; }
        public string Material { get; set; }
        public string Quantity { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public string Fuel { get; set; }
        public string FuelCost { get; set; }
        public string Toll { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime TripDate {  get; set; }
    }
}
