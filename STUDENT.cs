using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLSV
{
    class STUDENT
    {
        MY_DB mydb = new MY_DB();

        // Function to insert a new student
        public bool insertStudent(int id, string fname, string lname, DateTime bdate, string gender, string phone, string address, MemoryStream picture)
        {
            SqlCommand command = new SqlCommand("INSERT INTO student (id, fname, lname, bdate, gender, phone, address, picture) " +
                                                "VALUES (@id, @fn, @ln, @bdt, @gdr, @phn, @addrs, @pic)", mydb.getConnection);

            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            command.Parameters.Add("@fn", SqlDbType.VarChar).Value = fname;
            command.Parameters.Add("@ln", SqlDbType.VarChar).Value = lname;
            command.Parameters.Add("@bdt", SqlDbType.DateTime).Value = bdate;
            command.Parameters.Add("@gdr", SqlDbType.VarChar).Value = gender;
            command.Parameters.Add("@phn", SqlDbType.VarChar).Value = phone;
            command.Parameters.Add("@addrs", SqlDbType.VarChar).Value = address;
            byte[] imgData = picture.ToArray();
            command.Parameters.Add("@pic", SqlDbType.Image).Value = imgData;

            if (mydb.getConnection.State == ConnectionState.Closed)
            {
                mydb.openConnection();
            }

            if (command.ExecuteNonQuery() == 1)
            {
                mydb.closeConnection();
                return true;
            }
            else
            {
                mydb.closeConnection();
                return false;
            }
        }
        public DataTable getStudents(SqlCommand command)
        {
            command.Connection = mydb.getConnection;
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool updateStudent(int id, string fname, string lname, DateTime bdate, string gender, string phone, string address, byte[] picture)
        {
            SqlCommand command = new SqlCommand("UPDATE student SET fname = @fn, lname = @ln, bdate = @bd, gender = @gd, phone = @ph, address = @ad, picture = @pic WHERE id = @id", mydb.getConnection);

            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            command.Parameters.Add("@fn", SqlDbType.VarChar).Value = fname;
            command.Parameters.Add("@ln", SqlDbType.VarChar).Value = lname;
            command.Parameters.Add("@bd", SqlDbType.Date).Value = bdate;
            command.Parameters.Add("@gd", SqlDbType.VarChar).Value = gender;
            command.Parameters.Add("@ph", SqlDbType.VarChar).Value = phone;
            command.Parameters.Add("@ad", SqlDbType.VarChar).Value = address;
            command.Parameters.Add("@pic", SqlDbType.Image).Value = (object)picture ?? DBNull.Value;

            mydb.openConnection();
            bool result = command.ExecuteNonQuery() == 1;
            mydb.closeConnection();
            return result;
        }
        public bool deleteStudent(int id)
        {
            SqlCommand command = new SqlCommand("DELETE FROM student WHERE id = @id", mydb.getConnection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;

            mydb.openConnection();
            bool result = command.ExecuteNonQuery() == 1;
            mydb.closeConnection();
            return result;
        }

        //Kiểm tra sinh viên có tồn tại không
        public bool exists(int id)
        {
            SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM student WHERE id = @id", mydb.getConnection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;

            mydb.openConnection();
            int count = (int)command.ExecuteScalar();
            mydb.closeConnection();

            return count > 0;
        }
        public bool checkID(int id)
        {
            SqlCommand command = new SqlCommand("SELECT * FROM student WHERE id = @id", mydb.getConnection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);

            return (table.Rows.Count > 0); // true nếu ID đã tồn tại
        }
    }
}
