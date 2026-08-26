using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsCountryDataAccess
    {




        public static bool FindCountryByName(string countryName, ref int ID,ref string ImagePath,ref string PhoneFormat,ref string PinCode)
        {

            bool ISFound=false;

            string query = "select * from Countries where Name=@CountryName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", countryName);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.Read())
                {

                    ID = (int)Reader["ID"];
                    ImagePath = (string)Reader["ImagePath"];
                    PhoneFormat = (string)Reader["PhoneFormat"];
                    PinCode = (string)Reader["PinCode"];
                    ISFound = true; 

                }

                Reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }

            return ISFound;


        }


        public static int GetCountryIDByName(string countryName)
        {



            int ID = -1;

            string query = "select ID from Countries where Name=@CountryName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", countryName);

            try
            {
                connection.Open();

                object  Resualt = command.ExecuteScalar();
                if (Resualt != null && int.TryParse(Resualt.ToString(), out int CountryID))
                {
                    ID = CountryID;
                }

            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }


            return ID;

        }


        public static bool FindCountryByID(ref string countryName,  int ID,ref string ImagePath,ref string PhoneFormat,ref string PinCode)
        {

            bool ISFound = false;

            string query = "select * from Countries where ID=@ID";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.Read())
                {

                    countryName = (string)Reader["Name"];
                    ImagePath = (string)Reader["ImagePath"];
                    PhoneFormat = (string)Reader["PhoneFormat"];
                    PinCode = (string)Reader["PinCode"];
                    ISFound = true;

                }

                Reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }

            return ISFound;


        }


        public static bool ISCountryExists(string CountryName)
        {

            bool IsFound = false;
            string query = "Select Found=1 from Countries where Name=@CountryName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);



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


        public static DataTable GetAllCountries()
        {


            DataTable dt = new DataTable();
            string query = "select * from Countries";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            SqlCommand commad = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader Reader = commad.ExecuteReader();
                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

            }
            catch (Exception ex)
            {
                dt.Load(null);
            }
            finally { connection.Close(); }

            return dt;

        }


        public static int Addnew(string CountryName,string ImagePath,string PinCode,string PhoneFormat)
        {
            int ID = -1;
            string query = @"insert into Countries(Name,ImagePath,PinCode,PhoneFormat)
               values (@CountryName,@ImagePath,@PinCode,@PhoneFormat);
                   select Scope_Identity()";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            command.Parameters.AddWithValue("@PinCode", PinCode);
            command.Parameters.AddWithValue("@PhoneFormat", PhoneFormat);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int newID))
                {
                    ID = newID;
                }

            }
            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }

            return ID;


        }

        public static bool Update(int ID, string CountryName,string ImagePath,string PinCode,string PhoneFormat)
        {

            int EffectedRows = 0;

            string query = @"Update Countries
               set Name=@CountryName,ImagePath=@ImagePath,PinCode=@PinCode,PhoneFormat=@PhoneFormat
                 where ID=@ID";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            command.Parameters.AddWithValue("@PinCode", PinCode);
            command.Parameters.AddWithValue("@PhoneFormat", PhoneFormat);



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


        public static bool UpdateCountryImagepath(int ID,string ImagePath)
        {

            int EffectedRows = 0;

            string query = @"Update Countries
               set ImagePath=@ImagePath
                 where ID=@ID";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);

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


        public static int GetDistinctCountreisOfClients()
        {


            int Count = 0;

            string query = "select * from DistinctCountreisOfClients";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int CountryN))
                {
                    Count = CountryN;
                }

            }
            catch (Exception ex)
            { }
            finally
            { connection.Close(); }

            return Count;

        }





    }
}
