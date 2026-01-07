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
    internal class ClassDAL
    {
        // MONITOR for Class Fee Update
        private static readonly object classFeeLock = new object();
        public ClassDAL() { }
        public static bool UpdateFee(string className, decimal fee)
        {
            lock (classFeeLock) // ENTER CRITICAL SECTION
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        // Step 1: Get Class ID
                        string getClassIdQuery = @"
                            SELECT ClassID 
                            FROM Classes 
                            WHERE ClassName = @className";

                        SqlCommand getCmd = new SqlCommand(getClassIdQuery, con);
                        getCmd.Parameters.AddWithValue("@className", className);

                        object result = getCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Class not found.");
                            return false;
                        }

                        int classId = Convert.ToInt32(result);

                        // Step 2: Update Fee
                        string updateQuery = @"
                            UPDATE Classes 
                            SET Amount = @fee 
                            WHERE ClassID = @classId";

                        SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                        updateCmd.Parameters.AddWithValue("@fee", fee);
                        updateCmd.Parameters.AddWithValue("@classId", classId);

                        updateCmd.ExecuteNonQuery();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fee Update Error: " + ex.Message);
                    return false;
                }
            } // EXIT CRITICAL SECTION
        }
    }
}



    
