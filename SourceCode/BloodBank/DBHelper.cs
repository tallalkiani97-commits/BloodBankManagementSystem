using System;
using System.Data;
using System.Data.SqlClient;

namespace BloodBank
{
    public class DBHelper
    {
        // ⚠️ YAHAN APNA SERVER NAME DAALO
        // SSMS mein jo "Server name" box mein likha hota hai wahi yahan daalo
        // Examples: "localh    ost"  ya  "localhost\\SQLEXPRESS"  ya  "(local)"
        public static string connectionString =
            "Data Source=DESKTOP-M6ETEOP\\SQLEXPRESS;Initial Catalog=Blood_bank_db_Project;Integrated Security=True;";

        // SELECT queries ke liye (View/Search)
        public static DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // INSERT / UPDATE / DELETE ke liye (returns rows affected)
        public static int ExecuteQuery(string query)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Stored Procedure ke liye (INSERT via SP)
        public static int ExecuteProcedure(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(procName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}