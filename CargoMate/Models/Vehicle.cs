using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoMate.Models
{
    public class Vehicle
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }

        public string Mileage { get; set; }
        public string EMI { get; set; }
    }
}
