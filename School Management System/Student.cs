using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class Student: Person
    {
        public Student()
        {

        }
        public int StudentID { get; set; }     
        public string RollNo { get; set; }
        public int ClassID { get; set; }
        public string H_Address { get; set; }

    }
}
