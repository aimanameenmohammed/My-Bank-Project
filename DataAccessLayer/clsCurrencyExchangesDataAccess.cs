using Microsoft.SqlServer.Server;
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


    public class clsCurrencyExchangesDataAccess
    {
        public static DataTable GetAllCurrencyData()
        {


            DataTable dt = new DataTable();


            string query = @"

select CurrencyExchanges.ID,Countries.ImagePath,Countries.Name as CountryName,CurrencyExchanges.Name as
CurrencyName,CurrencyExchanges.Code,CurrencyExchanges.BuyRate,CurrencyExchanges.SellRate,CurrencyExchanges.LastUpdate
from CurrencyExchanges join Countries on CurrencyExchanges.CountryID=Countries.ID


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





        public static bool FindeCurrencySellAndBuyRate(string Code,ref decimal BuyRate, ref decimal SellRate)
        {

            bool ISFound = false;

            string query = @"
               select CurrencyExchanges.BuyRate,CurrencyExchanges.SellRate
                      from CurrencyExchanges
               where CurrencyExchanges.Code=@Code
               
";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Code", Code);
            try
            {

                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();




                if (Reader.Read())
                {
                    ISFound = true;

                   
                    BuyRate = (decimal)Reader["BuyRate"];
                    SellRate = (decimal)Reader["SellRate"];


                }



                Reader.Close();

            }
            catch (Exception ex)
            {
            }


            finally
            { connection.Close(); }

            return ISFound;
        }






        public static bool FindCurrencyByCurrencyID(ref string Code,  int ID, ref string ImagePath, ref string CountryName, ref string currencyName, ref decimal BuyRate, ref decimal SellRate,DateTime LastUpdate)
        {

            bool ISFound = false;

            string query = @"
select CurrencyExchanges.ID,Countries.ImagePath,Countries.Name as CountryName,CurrencyExchanges.Name as
CurrencyName,CurrencyExchanges.Code,CurrencyExchanges.BuyRate,CurrencyExchanges.SellRate,CurrencyExchanges.LastUpdate
from CurrencyExchanges join Countries on CurrencyExchanges.CountryID=Countries.ID
where CurrencyExchanges.ID=@ID

";



            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {

                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();




                if (Reader.Read())
                {
                    ISFound = true;

                    ID = (int)Reader["ID"];
                    ImagePath = (string)Reader["ImagePath"];
                    currencyName = (string)Reader["CurrencyName"];
                    Code = (string)Reader["Code"];
                    CountryName = (string)Reader["CountryName"];
                    BuyRate = (decimal)Reader["BuyRate"];
                    SellRate = (decimal)Reader["SellRate"];
                    LastUpdate = (DateTime)Reader["LastUpdate"];


                }



                Reader.Close();

            }
            catch (Exception ex)
            {
            }


            finally
            { connection.Close(); }

            return ISFound;
        }
        public static bool UpdateByCurrencyCode(string Code, string ImagePath, string CountryName, string currencyName,  decimal BuyRate,decimal SellRate)
        {

            int EffectedRows = 0;

            int countryID = clsCountryDataAccess.GetCountryIDByName(CountryName);
            
            if (countryID == -1)
                return false;

            if (!clsCountryDataAccess.UpdateCountryImagepath(countryID, ImagePath))
                return false;

            string query = @"
                  update CurrencyExchanges
                  set BuyRate=@BuyRate,SellRate=@SellRate,CountryID=@countryID,Name=@CurrencyName,Code=@Code,LastUpdate=@Date
                where Code=@Code
                  ";



            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("@BuyRate", BuyRate);
            command.Parameters.AddWithValue("@SellRate", SellRate);
            command.Parameters.AddWithValue("@CurrencyName", currencyName);
            command.Parameters.AddWithValue("@countryID", countryID);
            command.Parameters.AddWithValue("@Date", DateTime.Now);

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
        public static int AddNewCurrencyExchage(string Code, string ImagePath, string CountryName, string currencyName, decimal BuyRate,decimal SellRate)
        {

            int NewCurrencyID = -1;

            string query = @"Insert Into CurrencyExchanges (CountryID,Name,Code,BuyRate,SellRate)
                       values (@CountryID,@CurrencyName,@Code,@BuyRate,@SellRate);
                             select Scope_Identity()";


            int countryID = clsCountryDataAccess.GetCountryIDByName(CountryName);
            if (countryID == -1) return -1;




            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("@BuyRate", BuyRate);
            command.Parameters.AddWithValue("@SellRate", SellRate);
            command.Parameters.AddWithValue("@CurrencyName", currencyName);
            command.Parameters.AddWithValue("@CountryID", countryID);

            try
            {

                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int NewID))
                {
                    NewCurrencyID = NewID;
                }
            }
            catch (Exception ex)
            { }
            finally { connection.Close(); }

            return NewCurrencyID;

        }
        public static bool IsCurrencyExistsByCurrencyName(string CurrencyName)
        {


            bool IsFound = false;
            string query = "Select Found=1 from CurrencyExchanges where Name=@CurrencyName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CurrencyName", CurrencyName);



            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();

                IsFound = Reader.HasRows;
                Reader.Close();



            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return IsFound;

        }

        public static bool DeleteByID(int ID)
        {

            int Effected = 0;

            string query = @"delete from CurrencyExchanges
                where ID=@ID";



            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);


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
