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
    internal class AttendanceDAL
    {
        // MONITOR 
        private static readonly object attendanceLock = new object();

        // SEMAPHORE
        private static Semaphore attendanceSemaphore = new Semaphore(1, 1);

        public AttendanceDAL() { }
        public static DataTable LoadStudents(int classId, DateTime date)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
        SELECT 
            s.RollNo,
            s.Name,
            ISNULL(a.StatusToday, 'Present') AS StatusToday
        FROM Students s
        LEFT JOIN Attendance a 
            ON s.RollNo = a.RollNo 
            AND a.AttendanceDate = @Date
        WHERE s.ClassID = @ClassID
        ORDER BY s.RollNo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ClassID", classId);
                cmd.Parameters.AddWithValue("@Date", date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
        public static void MarkAttendance(
    int classId,
    string rollNo,
    DateTime date,
    string status
)
        {
            lock (attendanceLock) // ENTER CRITICAL SECTION
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
IF EXISTS (
    SELECT 1 FROM Attendance 
    WHERE RollNo = @RollNo AND AttendanceDate = @Date
)
BEGIN
    UPDATE Attendance
    SET StatusToday = @Status, MarkedOn = GETDATE()
    WHERE RollNo = @RollNo AND AttendanceDate = @Date
END
ELSE
BEGIN
    INSERT INTO Attendance (RollNo, ClassID, AttendanceDate, StatusToday)
    VALUES (@RollNo, @ClassID, @Date, @Status)
END";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@RollNo", rollNo);
                    cmd.Parameters.AddWithValue("@ClassID", classId);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Status", status);

                    cmd.ExecuteNonQuery();
                }
            } // EXIT CRITICAL SECTION
        }

        public static bool SaveAttendance(
    DataGridView dgattendance,
    int classId,
    DateTime attendanceDate
)
        {
            attendanceSemaphore.WaitOne(); // LIMIT TO ONE SAVE OPERATION

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    foreach (DataGridViewRow row in dgattendance.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string status = row.Cells["StatusToday"].Value?.ToString();
                        if (status == "Present")
                        {
                            string rollNo = row.Cells["RollNo"].Value.ToString();

                            string query = @"
IF NOT EXISTS (
    SELECT 1 FROM Attendance 
    WHERE RollNo = @RollNo AND AttendanceDate = @Date
)
BEGIN
    INSERT INTO Attendance (RollNo, ClassID, AttendanceDate, StatusToday)
    VALUES (@RollNo, @ClassID, @Date, 'Present')
END";

                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@RollNo", rollNo);
                            cmd.Parameters.AddWithValue("@ClassID", classId);
                            cmd.Parameters.AddWithValue("@Date", attendanceDate);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Attendance Save Error: " + ex.Message);
                return false;
            }
            finally
            {
                attendanceSemaphore.Release(); // EXIT
            }
        }

        public static DataTable LoadAttendancePerStudent(
    int classId,
    string rollNo,
    int month,
    int year
)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
SELECT 
    s.Name,
    a.RollNo,
    a.AttendanceDate,
    a.StatusToday
FROM Attendance a
INNER JOIN Students s ON a.RollNo = s.RollNo
WHERE 
    a.RollNo = @RollNo
    AND a.ClassID = @ClassID
    AND MONTH(a.AttendanceDate) = @Month
    AND YEAR(a.AttendanceDate) = @Year
ORDER BY a.AttendanceDate";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@RollNo", rollNo);
                    cmd.Parameters.AddWithValue("@ClassID", classId);
                    cmd.Parameters.AddWithValue("@Month", month);
                    cmd.Parameters.AddWithValue("@Year", year);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Attendance Load Error: " + ex.Message);
            }

            return dt;
        }


    }
}
