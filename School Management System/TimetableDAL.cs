using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;
namespace School_Management_System
{
    internal class TimetableDAL
    {
        private static Mutex timetableMutex = new Mutex();
        private static SemaphoreSlim timetableSemaphore = new SemaphoreSlim(1, 1);
        private static readonly object timetableLock = new object();
        public TimetableDAL() { }
        public static DataTable GetTimetableByClass(int classId)
        {
            DataTable dt = new DataTable();


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                SELECT 
                    ct.Day_Name AS [Day],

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
                INNER JOIN LectureSlots ls ON ct.SlotID = ls.SlotID
                INNER JOIN Subjects s ON ct.SubjectID = s.SubjectID
                INNER JOIN Teachers t ON ct.TeacherID = t.TeacherID
                WHERE ct.ClassID = @ClassID
                GROUP BY ct.Day_Name
                ORDER BY 
                    CASE ct.Day_Name
                        WHEN 'Monday' THEN 1
                        WHEN 'Tuesday' THEN 2
                        WHEN 'Wednesday' THEN 3
                        WHEN 'Thursday' THEN 4
                        WHEN 'Friday' THEN 5
                        WHEN 'Saturday' THEN 6
                    END;
            ";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ClassID", classId);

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
        public static int GetSubjectIDFromClassSubject(int classSubjectId, int classId)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
SELECT SubjectID 
FROM ClassSubjects 
WHERE ClassSubjectID = @ClassSubjectID
  AND ClassID = @ClassID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ClassSubjectID", classSubjectId);
                        cmd.Parameters.AddWithValue("@ClassID", classId);

                        object result = cmd.ExecuteScalar();
                        return result == null ? 0 : Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
                return 0;
            }
        }

        public static string GetTeacherNameByClassAndSubject(int classId, int subjectId)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
SELECT TOP 1 t.TeacherName
FROM TeacherSubjects ts
INNER JOIN Teachers t ON ts.TeacherID = t.TeacherID
WHERE ts.ClassID = @ClassID
  AND ts.SubjectID = @SubjectID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ClassID", classId);
                        cmd.Parameters.AddWithValue("@SubjectID", subjectId);

                        object result = cmd.ExecuteScalar();
                        return result == null ? string.Empty : result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
                return string.Empty;
            }
        }



        public static bool UpdateTimetable(Timetableclass entry)
        {
            timetableSemaphore.Wait();
            timetableMutex.WaitOne();
            try
            {
                lock (timetableLock)
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {



                        int teacherId;

                        using (SqlCommand cmd = new SqlCommand(@"
                SELECT TeacherID
                FROM TeacherSubjects
                WHERE ClassID = @ClassID
                  AND SubjectID = @SubjectID", con))
                        {
                            cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = entry.ClassID;
                            cmd.Parameters.Add("@SubjectID", SqlDbType.Int).Value = entry.SubjectID;

                            object result = cmd.ExecuteScalar();
                            if (result == null)
                                return false;

                            teacherId = Convert.ToInt32(result);
                        }

                        // Check teacher clash 
                        using (SqlCommand cmd = new SqlCommand(@"
                SELECT COUNT(*)
                FROM ClassTimetable
                WHERE TeacherID = @TeacherID
                  AND Day_Name = @DayName
                  AND SlotID = @SlotID
                  AND ClassID <> @ClassID", con))
                        {
                            cmd.Parameters.Add("@TeacherID", SqlDbType.Int).Value = teacherId;
                            cmd.Parameters.Add("@DayName", SqlDbType.VarChar).Value = entry.Day_Name;
                            cmd.Parameters.Add("@SlotID", SqlDbType.Int).Value = entry.SlotID;
                            cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = entry.ClassID;

                            if ((int)cmd.ExecuteScalar() > 0)
                                return false;
                        }

                        // Check existing timetable slot
                        int? timetableId = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                SELECT TimetableID
                FROM ClassTimetable
                WHERE ClassID = @ClassID
                  AND Day_Name = @DayName
                  AND SlotID = @SlotID", con))
                        {
                            cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = entry.ClassID;
                            cmd.Parameters.Add("@DayName", SqlDbType.VarChar).Value = entry.Day_Name;
                            cmd.Parameters.Add("@SlotID", SqlDbType.Int).Value = entry.SlotID;

                            object result = cmd.ExecuteScalar();
                            if (result != null)
                                timetableId = Convert.ToInt32(result);
                        }


                        if (timetableId.HasValue)
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE ClassTimetable
                    SET SubjectID = @SubjectID,
                        TeacherID = @TeacherID
                    WHERE TimetableID = @TimetableID", con))
                            {
                                cmd.Parameters.Add("@SubjectID", SqlDbType.Int).Value = entry.SubjectID;
                                cmd.Parameters.Add("@TeacherID", SqlDbType.Int).Value = teacherId;
                                cmd.Parameters.Add("@TimetableID", SqlDbType.Int).Value = timetableId.Value;

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO ClassTimetable
                    (ClassID, Day_Name, SlotID, SubjectID, TeacherID)
                    VALUES
                    (@ClassID, @DayName, @SlotID, @SubjectID, @TeacherID)", con))
                            {
                                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = entry.ClassID;
                                cmd.Parameters.Add("@DayName", SqlDbType.VarChar).Value = entry.Day_Name;
                                cmd.Parameters.Add("@SlotID", SqlDbType.Int).Value = entry.SlotID;
                                cmd.Parameters.Add("@SubjectID", SqlDbType.Int).Value = entry.SubjectID;
                                cmd.Parameters.Add("@TeacherID", SqlDbType.Int).Value = teacherId;

                                cmd.ExecuteNonQuery();
                            }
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
                timetableMutex.ReleaseMutex();
                timetableSemaphore.Release();
            }
        }




    }
}
