using System;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;

namespace School_Management_System
{
    internal class FeeDAL
    {
        
        // MUTEX 
        private static Mutex feeMutex = new Mutex();

        // MONITOR 
        private static readonly object feeLock = new object();

        // SEMAPHORE 
        private static Semaphore feeSemaphore = new Semaphore(1, 1);

        
        public static bool IsFeeAlreadyPaid(string rollNo, string month)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM Fees 
                    WHERE RollNo = @RollNo 
                      AND Month_deposit = @Month 
                      AND FeeStatus = 'Paid'";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RollNo", rollNo);
                cmd.Parameters.AddWithValue("@Month", month);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        
        public static bool PayFee(Fee f)
        {
            // MUTEX LOCK 
            feeMutex.WaitOne();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    // Step 1: Check Fee Status
                    if (IsFeeAlreadyPaid(f.RollNo, f.Month_deposit))
                    {
                        MessageBox.Show("Fee already paid for this month.");
                        return false;
                    }

                    // Step 2: Get ClassID & Base Amount
                    string classQuery = @"
                        SELECT c.ClassID, c.Amount
                        FROM Students s
                        INNER JOIN Classes c ON s.ClassID = c.ClassID
                        WHERE s.RollNo = @RollNo";

                    SqlCommand classCmd = new SqlCommand(classQuery, con);
                    classCmd.Parameters.AddWithValue("@RollNo", f.RollNo);

                    SqlDataReader dr = classCmd.ExecuteReader();

                    if (!dr.Read())
                    {
                        MessageBox.Show("Invalid Roll Number.");
                        return false;
                    }

                    int classId = Convert.ToInt32(dr["ClassID"]);
                    decimal baseAmount = Convert.ToDecimal(dr["Amount"]);
                    dr.Close();

                    // Step 3: Calculate Total Amount
                    decimal total =
                        baseAmount +
                        f.Misc +
                        f.Fine -
                        f.Discount;

                    // Step 4: Insert Fee Record
                    string insertQuery = @"
                        INSERT INTO Fees
                        (RollNo, ClassID, Amount, Misc, Fine, Month_deposit,
                         FeeStatus, Discount, Totaldeposit, Datedeposit, DueDate)
                        VALUES
                        (@RollNo, @ClassID, @Amount, @Misc, @Fine, @Month,
                         'Paid', @Discount, @Total, GETDATE(),
                         DATEADD(day, 5, GETDATE()))";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);

                    cmd.Parameters.AddWithValue("@RollNo", f.RollNo);
                    cmd.Parameters.AddWithValue("@ClassID", classId);
                    cmd.Parameters.AddWithValue("@Amount", baseAmount);
                    cmd.Parameters.AddWithValue("@Misc", f.Misc);
                    cmd.Parameters.AddWithValue("@Fine", f.Fine);
                    cmd.Parameters.AddWithValue("@Month", f.Month_deposit);
                    cmd.Parameters.AddWithValue("@Discount", f.Discount);
                    cmd.Parameters.AddWithValue("@Total", total);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fee Error: " + ex.Message);
                return false;
            }
            finally
            {
                //MUTEX UNLOCK 
                feeMutex.ReleaseMutex();
            }
        }
    }
}
