using Microsoft.Data.SqlClient;

namespace ClassLibraryDBConnection
{
    public class ConnectionManager
    {
        // Provider - sql Server -- install sqlClient
        // Configure ConnectionString
        // Open the Connection
        // if connection is opened, return the connection
        // else shows error message as connection failed

        // Establish the connection and return
        public static SqlConnection OpenConnection(string _connString)
        {
            // field
            // datatype   variablename = default value
            SqlConnection conn = null;
            try
            {
                if (_connString != null || Convert.ToString(conn.State) == "Closed")
                {
                    //Open Connection
                    conn = new SqlConnection(_connString);
                    conn.Open();
                }
                return conn;
            }
            catch (SqlException sex)
            {
                Console.WriteLine("Oops, SQL Server error occurred:");
                Console.WriteLine(sex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Oops, Error occurred:");
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
