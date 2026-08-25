using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsCurrencyExchangeHistoryDataAccess
    {


        public static DataTable GetAllCurrencyExchangeHistories()
        {


            DataTable dt = new DataTable();


            string query = @"
    

    select CurrencyExchangeHistories.ID,CurrencyExchangeHistories.FromCurrency,CurrencyExchangeHistories.ToCurrency,CurrencyExchangeHistories.FromAmount,
    CurrencyExchangeHistories.ToAmount,CurrencyExchangeHistories.RateUsed,Persons.FullName as ByUser,CurrencyExchangeHistories.DateTime from 
    CurrencyExchangeHistories join Users on CurrencyExchangeHistories.UserID=Users.ID join Persons on Persons.ID=Users.PersonID
;

";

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
            { connection.Close(); }



            return dt;

        }
        public static bool AddNewCurrencyExchangeHistory(string FromCurrency, string ToCurrency, decimal FromAmount, decimal ToAmount, decimal RateUsed, int UserID)
        {

            int EffectedRows = 0;


            string query = @"insert into CurrencyExchangeHistories(FromCurrency,ToCurrency,FromAmount,ToAmount,RateUsed,UserID) 
                           values(@FromCurrency,@ToCurrency,@FromAmount,@ToAmount,@RateUsed,@UserID)";



            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(@"FromCurrency", FromCurrency);
            command.Parameters.AddWithValue(@"ToCurrency", ToCurrency);
            command.Parameters.AddWithValue(@"FromAmount", FromAmount);
            command.Parameters.AddWithValue(@"ToAmount", ToAmount);
            command.Parameters.AddWithValue(@"RateUsed", RateUsed);
            command.Parameters.AddWithValue(@"UserID", UserID);


            try
            {
                connection.Open();


                EffectedRows = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
            }

            finally
            { connection.Close(); }

            return (EffectedRows > 0);

        }



        public static bool DeleteCurrencyExchangeHistory(int ID)
        {


            int Effected = 0;

            string query = @"delete from CurrencyExchangeHistories
                where ID=@ID";



            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);


            try
            {

                connection.Open();

                Effected = command.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return (Effected > 0);











        }


    }
}
