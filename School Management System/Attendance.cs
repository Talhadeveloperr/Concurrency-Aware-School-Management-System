using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class Attendance:Student
    {
        public Attendance() { }
        public int AttendanceID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string StatusToday { get; set; }
        public DateTime MarkedOn { get; set; }

    }
}
