using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace School_Management_System
{
    internal class StudentDAL
    {
        // Semaphore
        private static SemaphoreSlim studentSemaphore = new SemaphoreSlim(1, 1);

        // Mutex
        private static Mutex studentMutex = new Mutex();

        // Monitor 
        private static readonly object studentLock = new object();
        public StudentDAL()
        {

        }
        public static bool InsertStudent(Student s)
        {
            studentSemaphore.Wait();     // SEMAPHORE
            studentMutex.WaitOne();      // MUTEX

            try
            {
                lock (studentLock)      // MONITOR
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        string checkQuery =
                            "SELECT COUNT(*) FROM Students WHERE RollNo = @RollNo";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@RollNo", s.RollNo);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("A student with this Roll Number already exists.");
                            return false;
                        }

                        string insertQuery = @"
                            INSERT INTO Students
                            (RollNo, Name, ClassID, Gender, Phone, H_Address)
                            VALUES
                            (@RollNo, @Name, @ClassID, @Gender, @Phone, @H_Address)";

                        SqlCommand cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@RollNo", s.RollNo);
                        cmd.Parameters.AddWithValue("@Name", s.Name);
                        cmd.Parameters.AddWithValue("@ClassID", s.ClassID);
                        cmd.Parameters.AddWithValue("@Gender", s.Gender);
                        cmd.Parameters.AddWithValue("@Phone", s.Phone);
                        cmd.Parameters.AddWithValue("@H_Address", s.H_Address);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
                return false;
            }
            finally
            {
                studentMutex.ReleaseMutex();
                studentSemaphore.Release();
            }
        }

        public static bool UpdateStudent(Student s)
        {
            lock (studentLock) // MONITOR
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        List<string> updates = new List<string>();
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;

                        if (!string.IsNullOrEmpty(s.Name))
                        {
                            updates.Add("Name = @Name");
                            cmd.Parameters.AddWithValue("@Name", s.Name);
                        }

                        if (!string.IsNullOrEmpty(s.Phone))
                        {
                            updates.Add("Phone = @Phone");
                            cmd.Parameters.AddWithValue("@Phone", s.Phone);
                        }

                        if (!string.IsNullOrEmpty(s.Gender))
                        {
                            updates.Add("Gender = @Gender");
                            cmd.Parameters.AddWithValue("@Gender", s.Gender);
                        }

                        if (s.ClassID > 0)
                        {
                            updates.Add("ClassID = @ClassID");
                            cmd.Parameters.AddWithValue("@ClassID", s.ClassID);
                        }

                        if (!string.IsNullOrEmpty(s.H_Address))
                        {
                            updates.Add("H_Address = @H_Address");
                            cmd.Parameters.AddWithValue("@H_Address", s.H_Address);
                        }

                        if (updates.Count == 0)
                        {
                            MessageBox.Show("No fields to update.");
                            return false;
                        }

                        cmd.CommandText = $@"
                            UPDATE Students
                            SET {string.Join(", ", updates)}
                            WHERE RollNo = @RollNo";

                        cmd.Parameters.AddWithValue("@RollNo", s.RollNo);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Update Error: " + ex.Message);
                    return false;
                }
            }
        }


        public static bool DeleteStudent(string rollNo)
        {
            studentMutex.WaitOne(); // MUTEX

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmdAttendance = new SqlCommand(
                            "DELETE FROM Attendance WHERE RollNo = @RollNo", con, tran);
                        cmdAttendance.Parameters.AddWithValue("@RollNo", rollNo);
                        cmdAttendance.ExecuteNonQuery();

                        SqlCommand cmdFees = new SqlCommand(
                            "DELETE FROM Fees WHERE RollNo = @RollNo", con, tran);
                        cmdFees.Parameters.AddWithValue("@RollNo", rollNo);
                        cmdFees.ExecuteNonQuery();

                        SqlCommand cmdStudent = new SqlCommand(
                            "DELETE FROM Students WHERE RollNo = @RollNo", con, tran);
                        cmdStudent.Parameters.AddWithValue("@RollNo", rollNo);
                        cmdStudent.ExecuteNonQuery();

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
                return false;
            }
            finally
            {
                studentMutex.ReleaseMutex();
            }
        }
    }
}


 