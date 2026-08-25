using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsLoginRegisterDataAccess
    {


        public static bool Addnew(int UserID, string UserName)
        {
            int effected = 0;

            string query = @"insert into LoginRegisters(UserID,UserName)
               values (@UserID,@UserName);
                   ";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                effected = command.ExecuteNonQuery();

               

            }
            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }

            return (effected>0);


        }





        public static DataTable GetAllLoginRegisters()
        {

            DataTable tb = new DataTable();

            string query = @" 
select LoginRegisters.ID ,LoginRegisters.UserName,Users.Password,Users.Permission,LoginRegisters.LoginDateTime
from LoginRegisters join Users on LoginRegisters.UserID=Users.ID
";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);




            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();


                if (Reader.HasRows)
                {
                    tb.Load(Reader);
                }

            }

            catch (Exception ex)
            {
            }

            finally { connection.Close(); }
            return tb;
        }





























    }
}
