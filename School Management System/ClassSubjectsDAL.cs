using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace School_Management_System
{
    internal class ClassSubjectsDAL
    {
        // MUTEX to protect subject assignment
        private static Mutex classSubjectMutex = new Mutex();
        public ClassSubjectsDAL()
        {
        }
        public static bool AddClassSubject(ClassSub classSub)
        {
            classSubjectMutex.WaitOne(); // ENTER CRITICAL SECTION

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    // Step 1: Check duplicate
                    string checkQuery = @"
                        SELECT COUNT(*) 
                        FROM ClassSubjects 
                        WHERE ClassID = @ClassID AND SubjectID = @SubjectID";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@ClassID", classSub.ClassID);
                    checkCmd.Parameters.AddWithValue("@SubjectID", classSub.SubjectID);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("This course is already assigned to the selected class.");
                        return false;
                    }

                    // Step 2: Insert subject
                    string insertQuery = @"
                        INSERT INTO ClassSubjects (ClassID, SubjectID)
                        VALUES (@ClassID, @SubjectID)";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@ClassID", classSub.ClassID);
                    cmd.Parameters.AddWithValue("@SubjectID", classSub.SubjectID);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
                return false;
            }
            finally
            {
                classSubjectMutex.ReleaseMutex(); // EXIT CRITICAL SECTION
            }
        }

        public static bool DeleteClassSubject(ClassSub classSub)
        {
            classSubjectMutex.WaitOne(); // ENTER CRITICAL SECTION

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string deleteQuery = @"
                        DELETE FROM ClassSubjects
                        WHERE ClassID = @ClassID
                          AND ClassSubjectID = @ClassSubjectID";

                    SqlCommand cmd = new SqlCommand(deleteQuery, con);
                    cmd.Parameters.AddWithValue("@ClassID", classSub.ClassID);
                    cmd.Parameters.AddWithValue("@ClassSubjectID", classSub.ClassSubjectID);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
                return false;
            }
            finally
            {
                classSubjectMutex.ReleaseMutex(); // EXIT CRITICAL SECTION
            }
        }
    }
}
