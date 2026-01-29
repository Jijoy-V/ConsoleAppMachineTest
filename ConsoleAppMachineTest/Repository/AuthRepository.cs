using ClassLibraryDBConnection;
using ConsoleAppMachineTest.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Repository
{
    public class AuthRepository : IAuthRepository
    {

        //field
        private readonly string _connectionString;

        //Dependency Injection
        public AuthRepository() //IConfigurationManager configuration
        {
            //_connectionString = configuration.GetConnectionString("CSwin");
            _connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;
        }
        public async Task<User> LoginAsync(string username, string password)
        {
            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_AdminLogin", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserName", username);
            cmd.Parameters.AddWithValue("@Password", password);

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return new User
                {
                    UserId = (int)dr["UserId"],
                    UserName = dr["UserName"].ToString()
                };
            }

            return null;
        }
    }
}
