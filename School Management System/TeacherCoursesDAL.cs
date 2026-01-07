using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace School_Management_System
{
    internal class TeacherCoursesDAL
    {
        private static SemaphoreSlim courseSemaphore = new SemaphoreSlim(1, 1);

        private static Mutex courseMutex = new Mutex();

        private static readonly object courseLock = new object();
        public TeacherCoursesDAL()
        {
        }
        public static bool AddCourse(TeacherCourse tc)
        {
            courseSemaphore.Wait();   // SEMAPHORE
            courseMutex.WaitOne();    // MUTEX
            try
            {
                lock (courseLock)     // MONITOR
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        // Check duplicate
                        string checkQuery = @"
SELECT COUNT(*) 
FROM TeacherSubjects
WHERE TeacherID = @TeacherID 
  AND ClassID = @ClassID 
  AND SubjectID = @SubjectID";

                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.AddWithValue("@TeacherID", tc.TeacherID);
                            checkCmd.Parameters.AddWithValue("@ClassID", tc.ClassID);
                            checkCmd.Parameters.AddWithValue("@SubjectID", tc.SubjectID);

                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("This subject is already assigned to this teacher for the selected class.");
                                return false;
                            }
                        }

                        // Insert
                        string insertQuery = @"
INSERT INTO TeacherSubjects (TeacherID, ClassID, SubjectID)
VALUES (@TeacherID, @ClassID, @SubjectID)";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@TeacherID", tc.TeacherID);
                            cmd.Parameters.AddWithValue("@ClassID", tc.ClassID);
                            cmd.Parameters.AddWithValue("@SubjectID", tc.SubjectID);

                            cmd.ExecuteNonQuery();
                            return true;
                        }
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
                courseMutex.ReleaseMutex();
                courseSemaphore.Release();
            }
        }

        public static bool DeleteCourse(int teacherSubjectId)
        {
            try
            {
                lock (courseLock) // MONITOR
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        string deleteQuery = @"
                DELETE FROM TeacherSubjects
                WHERE TeacherSubjectID = @TeacherSubjectID";

                        SqlCommand cmd = new SqlCommand(deleteQuery, con);
                        cmd.Parameters.AddWithValue("@TeacherSubjectID", teacherSubjectId);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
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
