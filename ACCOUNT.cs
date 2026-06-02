using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QLSV
{
    internal class ACCOUNT
    {
        MY_DB db = new MY_DB();
        public bool RegisterUser(string username, string password)
        {
            using (SqlCommand command = new SqlCommand("INSERT INTO login (username, password) VALUES (@usr, @pwd)", db.getConnection))
            {
                command.Parameters.Add("@usr", SqlDbType.VarChar, 50).Value = username;
                command.Parameters.Add("@pwd", SqlDbType.VarChar, 255).Value = password;

                db.openConnection();
                if ((command.ExecuteNonQuery() == 1))
                {
                    db.closeConnection();
                    return true;
                }
                else
                {
                    db.closeConnection();
                    return false;
                }
            }
        }
        public DataTable getAccounts()
        {
            SqlCommand command = new SqlCommand("SELECT username, password, status, role FROM login", db.getConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool updateStatus(string username, string status)
        {
            SqlCommand command = new SqlCommand("UPDATE login SET status=@status WHERE username=@username", db.getConnection);
            command.Parameters.Add("@status", SqlDbType.VarChar).Value = status;
            command.Parameters.Add("@username", SqlDbType.VarChar).Value = username;

            db.openConnection();
            bool success = command.ExecuteNonQuery() == 1;
            db.closeConnection();
            return success;
        }
        public bool deleteAccount(string username)
        {
            SqlCommand command = new SqlCommand("DELETE FROM login WHERE username=@username", db.getConnection);
            command.Parameters.Add("@username", SqlDbType.VarChar).Value = username;

            db.openConnection();
            bool success = command.ExecuteNonQuery() == 1;
            db.closeConnection();
            return success;
        }
    }
}
