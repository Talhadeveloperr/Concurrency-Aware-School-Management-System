using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class Fee:Student
    {
        public Fee() { }
        public int FeeID { get; set; }
        public decimal Amount { get; set; }
        public decimal Misc { get; set; }
        public decimal Fine { get; set; }
        public decimal Discount { get; set; }
        public string Month_deposit { get; set; }
        public string FeeStatus { get; set; }
        public decimal Totaldeposit { get; set; }
        public DateTime Datedeposit { get; set; }
        public DateTime DueDate { get; set; }

    }
}
