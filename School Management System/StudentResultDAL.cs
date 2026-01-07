using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace School_Management_System
{
    internal class StudentResultDAL
    {
        
        private static SemaphoreSlim resultSemaphore = new SemaphoreSlim(1, 1);
        private static Mutex resultMutex = new Mutex();
        private static readonly object resultLock = new object();
        public StudentResultDAL() { }
        public static DataTable LoadStudents(int classId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                SELECT 
                    RollNo,
                    Name
                FROM Students
                WHERE ClassID = @ClassID
                ORDER BY RollNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ClassID", classId);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return dt;
        }

        public static bool AddResult(StudentResultclass sr)
        {
            resultSemaphore.Wait();     // SEMAPHORE
            resultMutex.WaitOne();      // MUTEX
            try
            {
                lock (resultLock)       // MONITOR
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {


                        //  Calculate percentage
                        sr.S_Percentage = Math.Round((sr.ObtainedMarks / sr.TotalMarks) * 100, 2);
                        sr.Grade = CalculateGrade(sr.S_Percentage);

                        // Prevent duplicate entry 
                        using (SqlCommand checkCmd = new SqlCommand(@"
                SELECT COUNT(*) 
                FROM StudentResults
                WHERE RollNo = @RollNo
                  AND ClassID = @ClassID
                  AND SubjectID = @SubjectID
                  AND TermID = @TermID
                  AND GradingTypeID = @GradingTypeID", con))
                        {
                            checkCmd.Parameters.AddWithValue("@RollNo", sr.RollNo);
                            checkCmd.Parameters.AddWithValue("@ClassID", sr.ClassID);
                            checkCmd.Parameters.AddWithValue("@SubjectID", sr.SubjectID);
                            checkCmd.Parameters.AddWithValue("@TermID", sr.TermID);
                            checkCmd.Parameters.AddWithValue("@GradingTypeID", sr.GradingTypeID);

                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (exists > 0)
                                return false;
                        }

                        // 3️⃣ Insert result
                        using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO StudentResults
                (
                    RollNo, ClassID, SubjectID,
                    TermID, GradingTypeID, MonthID,
                    TotalMarks, ObtainedMarks,
                    S_Percentage, Grade
                )
                VALUES
                (
                    @RollNo, @ClassID, @SubjectID,
                    @TermID, @GradingTypeID, @MonthID,
                    @TotalMarks, @ObtainedMarks,
                    @Percentage, @Grade
                )", con))
                        {
                            cmd.Parameters.AddWithValue("@RollNo", sr.RollNo);
                            cmd.Parameters.AddWithValue("@ClassID", sr.ClassID);
                            cmd.Parameters.AddWithValue("@SubjectID", sr.SubjectID);
                            cmd.Parameters.AddWithValue("@TermID", sr.TermID);
                            cmd.Parameters.AddWithValue("@GradingTypeID", sr.GradingTypeID);

                            if (sr.MonthID == null)
                                cmd.Parameters.AddWithValue("@MonthID", DBNull.Value);
                            else
                                cmd.Parameters.AddWithValue("@MonthID", sr.MonthID);

                            cmd.Parameters.AddWithValue("@TotalMarks", sr.TotalMarks);
                            cmd.Parameters.AddWithValue("@ObtainedMarks", sr.ObtainedMarks);
                            cmd.Parameters.AddWithValue("@Percentage", sr.S_Percentage);
                            cmd.Parameters.AddWithValue("@Grade", sr.Grade);

                            cmd.ExecuteNonQuery();
                        }

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
                return false;
            }
            finally
            {
                resultMutex.ReleaseMutex();
                resultSemaphore.Release();
            }
        }
        private static string CalculateGrade(decimal percentage)
        {
            if (percentage >= 80) return "A";
            if (percentage >= 70) return "B";
            if (percentage >= 60) return "C";
            if (percentage >= 50) return "D";
            return "F";
        }
        public static bool DeleteResult(StudentResultclass sr)
        {
            try
            {
                lock (resultLock) // MONITOR
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {


                        string query = @"
                DELETE FROM StudentResults
                WHERE RollNo = @RollNo
                  AND ClassID = @ClassID
                  AND SubjectID = @SubjectID
                  AND TermID = @TermID
                  AND GradingTypeID = @GradingTypeID
                  AND MonthID = @MonthID";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@RollNo", sr.RollNo);
                            cmd.Parameters.AddWithValue("@ClassID", sr.ClassID);
                            cmd.Parameters.AddWithValue("@SubjectID", sr.SubjectID);
                            cmd.Parameters.AddWithValue("@TermID", sr.TermID);
                            cmd.Parameters.AddWithValue("@GradingTypeID", sr.GradingTypeID);

                            if (sr.MonthID == null)
                                cmd.Parameters.AddWithValue("@MonthID", DBNull.Value);
                            else
                                cmd.Parameters.AddWithValue("@MonthID", sr.MonthID);

                            int rows = cmd.ExecuteNonQuery();
                            return rows > 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
                return false;
            }
        }

    }
}
