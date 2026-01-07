using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class Timetableclass
    {
        public Timetableclass() { }
        public int ClassID { get; set; }
        public string Day_Name { get; set; }
        public int SlotID { get; set; }
        public int SubjectID { get; set; }
        public int TeacherID { get; set; }
        public string TeacherName { get; set; }
    }
}
