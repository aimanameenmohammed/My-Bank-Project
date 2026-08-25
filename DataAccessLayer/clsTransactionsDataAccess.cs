using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTransactionsDataAccess
    {









        public static DataTable GetAllTransActionsData()
        {



            DataTable dt = new DataTable();
            //I joined Four tables  and  Create view for them.

            string query = "select * from ViewTransactionsData";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();  
                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
            }

            finally
            {
                connection.Close();
            }



            return dt;
        }




        public static bool AddTransactiosHistory(int ClientID, string TransactionType, decimal BalanceBefore, decimal Amount,decimal BalanceAfter, DateTime dt, int UserID)
        {


            int EffectedRow = 0;

            string query = @"Insert into Transactions(ClientID,TransactionType,BalanceBefore,Amount,BalanceAfter,DateTime,UserID)
                             values (@ClientID,@TransactionType,@BalanceBefore,@Amount,@BalanceAfter,@DateTime,@UserID)";




            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientID", ClientID);
            command.Parameters.AddWithValue("@TransactionType", TransactionType);
            command.Parameters.AddWithValue("@BalanceBefore", BalanceBefore);
            command.Parameters.AddWithValue("@Amount", Amount);
            command.Parameters.AddWithValue("@BalanceAfter", BalanceAfter);
            command.Parameters.AddWithValue("@DateTime", dt);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {

                connection.Open();



                EffectedRow = command.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }


            return (EffectedRow > 0);

        }






























    }
}
