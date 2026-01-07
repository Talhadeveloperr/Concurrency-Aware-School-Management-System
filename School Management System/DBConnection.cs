using System.Data;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System
{
    internal class DBConnection
    {
        public static SqlConnection GetConnection()
        {

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-RTV4G1L\\SQLEXPRESS;Initial Catalog=schoolmngntsystem;Integrated Security=True");
            con.Open();
            return con;
        }
        public static DataTable GetStudents()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = "SELECT  s.RollNo, s.Name, c.ClassName, s.Gender, s.Phone,s.H_Address FROM Students s JOIN Classes c ON s.ClassID = c.ClassID;";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            return dt;
        }
        public static DataTable GetFeeRecord()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
                                SELECT  
                                    f.FeeID,
                                    s.RollNo,
                                    f.ClassID,
                                    f.Amount,
                                    f.Misc,
                                    f.Fine,
                                    
                                    
                                    f.Month_deposit,
                                    f.FeeStatus,
                                    f.Discount,
                                    f.Totaldeposit,
                                    f.Datedeposit,
                                    f.DueDate
                                FROM Fees f
                                INNER JOIN Students s ON f.RollNo = s.RollNo
                                INNER JOIN Classes c ON f.ClassID = c.ClassID;
                            ";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            return dt;
        }
        public static DataTable GetClasses()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
                                SELECT  
                                    
                                    c.ClassID,
                                    c.ClassName,
                                    c.Amount
                                   
                                FROM Classes c;
                         
                            ";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }


           return dt;
        }
        public static DataTable AddAttendance()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
                                SELECT  
                                    
                                    c.AttendanceID,
                                    c.RollNo,
                                    c.ClassID,
                                    c.AttendanceDate,
                                    c.StatusToday,
                                    c.MarkedOn
                                   
                                FROM Attendance c;
                         
                            ";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }


            return dt;
        }
        public static DataTable GetTeachers()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
                                SELECT  
                                    
                                    c.TeacherName,
                                    c.Gender,
                                    c.Phone,
                                    c.Email,
                                    c.H_Address,
                                    c.HireDate,
                                    StatusNow
                                   
                                FROM Teachers c;
                         
                            ";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }


            return dt;
        }
        public static DataTable GetClassSubjects()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
                                SELECT  
                                    
                                    c.ClassSubjectID,
                                    c.ClassID,
                                    c.SubjectID
                                    
                                   
                                FROM ClassSubjects c;
                         
                            ";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }


            return dt;
        }
        public static DataTable GetTeacherCourses()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
                                SELECT  
                                    
                                    
                                    c.TeacherID,
                                    c.ClassID,
                                    c.SubjectID
                                  
                                   
                                FROM TeacherSubjects c;
                         
                            ";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }


            return dt;
        }
        public static DataTable GetTimetable()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @"
            SELECT 
                Day_Name,

                MAX(CASE WHEN ls.LectureNo = 1 
                    THEN s.SubjectName + ' (' + t.TeacherName + ')' END) AS [08:20 - 09:10],

                MAX(CASE WHEN ls.LectureNo = 2 
                    THEN s.SubjectName + ' (' + t.TeacherName + ')' END) AS [09:10 - 10:00],

                MAX(CASE WHEN ls.LectureNo = 3 
                    THEN s.SubjectName + ' (' + t.TeacherName + ')' END) AS [10:00 - 10:50],

                MAX(CASE WHEN ls.LectureNo = 4 
                    THEN s.SubjectName + ' (' + t.TeacherName + ')' END) AS [10:50 - 11:40],

                MAX(CASE WHEN ls.LectureNo = 5 
                    THEN s.SubjectName + ' (' + t.TeacherName + ')' END) AS [12:10 - 01:00],

                MAX(CASE WHEN ls.LectureNo = 6 
                    THEN s.SubjectName + ' (' + t.TeacherName + ')' END) AS [01:00 - 01:50]

            FROM ClassTimetable ct
            JOIN LectureSlots ls ON ct.SlotID = ls.SlotID
            JOIN Subjects s ON ct.SubjectID = s.SubjectID
            JOIN Teachers t ON ct.TeacherID = t.TeacherID
            WHERE ct.ClassID = 1
            GROUP BY Day_Name
            ORDER BY 
                CASE Day_Name
                    WHEN 'Monday' THEN 1
                    WHEN 'Tuesday' THEN 2
                    WHEN 'Wednesday' THEN 3
                    WHEN 'Thursday' THEN 4
                    WHEN 'Friday' THEN 5
                    WHEN 'Saturday' THEN 6
                END";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return dt;
        }
        public static DataTable GetStudentResults()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    string query = @" Select 
                                    sr.ResultID,
                                    sr.RollNo,
                                    sr.ClassID,
                                    sr.SubjectID,
                                    sr.TermID,
sr.GradingTypeID,
sr.MonthID,
sr.TotalMarks,
                                    sr.ObtainedMarks,
                                    
                                    sr.S_Percentage,
                                    sr.Grade

From StudentResults sr";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }


            return dt;
        }
        public static DataTable LoadStudentResults(StudentResultclass sr)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
SELECT 
    sr.ResultID,
    sr.RollNo,
    sr.ClassID,
    sr.SubjectID,
    sr.TermID,
    sr.GradingTypeID,
    sr.MonthID,
    sr.TotalMarks,
    sr.ObtainedMarks,
    sr.S_Percentage,
    sr.Grade
FROM StudentResults sr
WHERE sr.RollNo = @RollNo
  AND sr.ClassID = @ClassID
  AND sr.SubjectID = @SubjectID
  AND sr.TermID = @TermID
  AND sr.GradingTypeID = @GradingTypeID
  AND (@MonthID IS NULL OR sr.MonthID = @MonthID)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RollNo", sr.RollNo);
                        cmd.Parameters.AddWithValue("@ClassID", sr.ClassID);
                        cmd.Parameters.AddWithValue("@SubjectID", sr.SubjectID);
                        cmd.Parameters.AddWithValue("@TermID", sr.TermID);
                        cmd.Parameters.AddWithValue("@GradingTypeID", sr.GradingTypeID);

                        
                        if (sr.MonthID == 0)
                            cmd.Parameters.AddWithValue("@MonthID", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@MonthID", sr.MonthID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return dt;
        }
        public static DataTable LoadStudentResultsWithMonth(StudentResultclass sr)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
SELECT 
    sr.ResultID,
    sr.RollNo,
    sr.ClassID,
    sr.SubjectID,
    sr.TermID,
    sr.GradingTypeID,
    sr.MonthID,
    sr.TotalMarks,
    sr.ObtainedMarks,
    sr.S_Percentage,
    sr.Grade
FROM StudentResults sr
WHERE sr.RollNo = @RollNo
  AND sr.ClassID = @ClassID
  AND sr.SubjectID = @SubjectID
  AND sr.TermID = @TermID
  AND sr.GradingTypeID = @GradingTypeID
  AND sr.MonthID = @MonthID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RollNo", sr.RollNo);
                        cmd.Parameters.AddWithValue("@ClassID", sr.ClassID);
                        cmd.Parameters.AddWithValue("@SubjectID", sr.SubjectID);
                        cmd.Parameters.AddWithValue("@TermID", sr.TermID);
                        cmd.Parameters.AddWithValue("@GradingTypeID", sr.GradingTypeID);
                        cmd.Parameters.AddWithValue("@MonthID", sr.MonthID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return dt;
        }
        public static DataTable LoadStudentResultsWithoutMonth(StudentResultclass sr)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
SELECT 
    sr.ResultID,
    sr.RollNo,
    sr.ClassID,
    sr.SubjectID,
    sr.TermID,
    sr.GradingTypeID,
    sr.MonthID,
    sr.TotalMarks,
    sr.ObtainedMarks,
    sr.S_Percentage,
    sr.Grade
FROM StudentResults sr
WHERE sr.RollNo = @RollNo
  AND sr.ClassID = @ClassID
  AND sr.SubjectID = @SubjectID
  AND sr.TermID = @TermID
  AND sr.GradingTypeID = @GradingTypeID"; 

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RollNo", sr.RollNo);
                        cmd.Parameters.AddWithValue("@ClassID", sr.ClassID);
                        cmd.Parameters.AddWithValue("@SubjectID", sr.SubjectID);
                        cmd.Parameters.AddWithValue("@TermID", sr.TermID);
                        cmd.Parameters.AddWithValue("@GradingTypeID", sr.GradingTypeID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return dt;
        }



    }
}
