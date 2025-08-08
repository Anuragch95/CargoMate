using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoMate.Models
{
    public class Driver
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }

        public string Number { get; set; }
        public string Shift { get; set; }
        public string SalaryType {  get; set; }
        public string SalaryAmount { get; set; }
        public string Bhatta { get; set; }
        public string ConductorName {  get; set; }
        public string ConductorSalary { get;set; }
    }
}
