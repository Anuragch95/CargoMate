using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoMate.Models
{
    public class LedgerEntry
    {
        public string Description { get; set; }
        public object OriginalObject { get; set; } // Payment or Expense
    }
}
