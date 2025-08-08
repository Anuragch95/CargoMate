using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoMate.Models
{
    public class Payment
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public double Amount { get; set; }
        public string Mode { get; set; }
        public int TripId {  get; set; }
        public DateTime Date { get; set; }= DateTime.Now;
        public string VehicleNumber { get; set; }
        public string DriverName { get; set; }
        
    }
}
