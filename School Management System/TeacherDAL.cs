using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Azure.Core;
namespace School_Management_System
{
    internal class TeacherDAL
    {
        private static Mutex teacherMutex = new Mutex();          
        private static SemaphoreSlim teacherSemaphore = new SemaphoreSlim(1, 1);
        private static readonly object teacherLock = new object();
        public TeacherDAL() { }
        public static bool AddTeacher(Teacher t)
        {
            teacherSemaphore.Wait();
            teacherMutex.WaitOne();
            try
            {
                lock (teacherLock)
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {

                        string checkQuery = @"
                SELECT COUNT(*) 
                FROM Teachers 
                WHERE TeacherName = @TeacherName AND Phone = @Phone";

                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@TeacherName", t.TeacherName);
                        checkCmd.Parameters.AddWithValue("@Phone", t.Phone);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("A teacher with this Name and Phone already exists.");
                            return false;
                        }


                        string insertQuery = @"
                INSERT INTO Teachers 
                (TeacherName, Gender, Phone, Email, H_Address, StatusNow)
                VALUES 
                (@TeacherName, @Gender, @Phone, @Email, @H_Address, @StatusNow)";

                        SqlCommand cmd = new SqlCommand(insertQuery, con);

                        cmd.Parameters.AddWithValue("@TeacherName", t.TeacherName);
                        cmd.Parameters.AddWithValue("@Gender", t.Gender);
                        cmd.Parameters.AddWithValue("@Phone", t.Phone);
                        cmd.Parameters.AddWithValue("@Email", t.Email);
                        cmd.Parameters.AddWithValue("@H_Address", t.H_Address);
                        cmd.Parameters.AddWithValue("@StatusNow", string.IsNullOrEmpty(t.StatusNow) ? "Active" : t.StatusNow);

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
                teacherMutex.ReleaseMutex();
                teacherSemaphore.Release();
            }
        }
        public static bool DeleteTeacher(Teacher t)
        {
            lock (teacherLock) // MONITOR
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                       
                        int teacherId = 0;
                        using (SqlCommand cmdGetId = new SqlCommand(
                            "SELECT TeacherID FROM Teachers WHERE TeacherName = @TeacherName AND Phone = @Phone", con, tran))
                        {
                            cmdGetId.Parameters.AddWithValue("@TeacherName", t.TeacherName);
                            cmdGetId.Parameters.AddWithValue("@Phone", t.Phone);
                            object result = cmdGetId.ExecuteScalar();
                            if (result == null)
                            {
                                MessageBox.Show("Teacher not found.");
                                return false;
                            }
                            teacherId = Convert.ToInt32(result);
                        }

                        
                        using (SqlCommand cmdTS = new SqlCommand(
                            "DELETE FROM TeacherSubjects WHERE TeacherID = @TeacherID", con, tran))
                        {
                            cmdTS.Parameters.AddWithValue("@TeacherID", teacherId);
                            cmdTS.ExecuteNonQuery();
                        }

                       
                        using (SqlCommand cmdCT = new SqlCommand(
                            "DELETE FROM ClassTimetable WHERE TeacherID = @TeacherID", con, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@TeacherID", teacherId);
                            cmdCT.ExecuteNonQuery();
                        }

                        
                        using (SqlCommand cmdTeacher = new SqlCommand(
                            "DELETE FROM Teachers WHERE TeacherID = @TeacherID", con, tran))
                        {
                            cmdTeacher.Parameters.AddWithValue("@TeacherID", teacherId);
                            cmdTeacher.ExecuteNonQuery();
                        }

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
            
        }

        public static bool UpdateTeacher(Teacher t)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    List<string> updates = new List<string>();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (!string.IsNullOrEmpty(t.Phone))
                    {
                        updates.Add("Phone = @Phone");
                        cmd.Parameters.AddWithValue("@Phone", t.Phone);
                    }

                    if (!string.IsNullOrEmpty(t.Gender))
                    {
                        updates.Add("Gender = @Gender");
                        cmd.Parameters.AddWithValue("@Gender", t.Gender);
                    }

                    if (!string.IsNullOrEmpty(t.Email))
                    {
                        updates.Add("Email = @Email");
                        cmd.Parameters.AddWithValue("@Email", t.Email);
                    }

                    if (!string.IsNullOrEmpty(t.H_Address))
                    {
                        updates.Add("H_Address = @H_Address");
                        cmd.Parameters.AddWithValue("@H_Address", t.H_Address);
                    }

                    if (updates.Count == 0)
                    {
                        MessageBox.Show("No fields to update.");
                        return false;
                    }

                    string query = $@"
                UPDATE Teachers 
                SET {string.Join(", ", updates)}
                WHERE TeacherName = @TeacherName";

                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@TeacherName", t.TeacherName);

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
}
