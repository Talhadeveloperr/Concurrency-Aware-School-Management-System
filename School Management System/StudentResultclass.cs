using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    internal class StudentResultclass
    {
        public StudentResultclass() { }
        public string RollNo { get; set; }
        public int ClassID { get; set; }
        public int SubjectID { get; set; }
        public int TermID { get; set; }
        public int GradingTypeID { get; set; }
        public int MonthID { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal ObtainedMarks { get; set; }
        public decimal S_Percentage { get; set; }
        public string Grade { get; set; }
    }
}
