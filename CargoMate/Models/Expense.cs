using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoMate.Models
{
    public class Expense
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public string Type { get; set; } //Disel,toll.emi
        public double Amount {  get; set; }
        public int VehicleId {  get; set; }
        public DateTime Date { get; set; }= DateTime.Now;
        public string VehicleNumber { get; set; }
        public int TripId { get; set; }

    }
}
