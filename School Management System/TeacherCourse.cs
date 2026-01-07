using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class TeacherCourse
    {
        public TeacherCourse() { }
        public int TeacherSubjectID { get; set; }
        public int TeacherID { get; set; }
        public int ClassID { get; set; }
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public string TeacherName { get; set; }
        public string ClassName { get; set; }
    }
}
