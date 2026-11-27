using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adodotnet_parctice
{
    public class SqlUtility
    {
        public void ExecuteSqlCommand(string connectionstring, string sqlCommand)
        {
            SqlConnection connection = new SqlConnection(connectionstring);
            connection.Open();
            SqlCommand command = new SqlCommand(sqlCommand, connection);
            command.ExecuteNonQuery();
            connection.Close();
        }
    }
}
