using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class Teacher:Person
    {
        public Teacher() { }
        public int TeacherID { get; set; }
        public string TeacherName { get; set; }
        public string Email { get; set; }
        public string H_Address { get; set; }
        public DateTime HireDate { get; set; }
        public string StatusNow { get; set; }
    }
}
