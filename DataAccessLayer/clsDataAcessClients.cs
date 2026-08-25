using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsDataAcessClients
    {




       public static bool FindByAccountNumber(ref int ID,ref string FullName,ref string Phone,
           ref string Email,ref string Country, string AccountNumber,ref 
           string Gender,ref short Age,ref decimal AccountBalance,ref DateTime Date,ref string ImagePath,ref string ClientStatus)
        {
            bool IsFound = false;


            string query = @"select * from ClientInfo where AccountNumber = @AccountNumber";

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

            try
            {
                connection.Open();
                SqlDataReader Reader=command.ExecuteReader();
                if(Reader.Read())
                {
                    IsFound= true;

                    ID =(int) Reader["ID"];
                    FullName = (string)Reader["FullName"];
                    Phone = (string)Reader["PhoneNumber"];

                    if (Reader["Email"] != DBNull.Value)
                        Email = (string)Reader["Email"];
                    else
                        Email = "";

                    if (Reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)Reader["ImagePath"];
                    else
                        ImagePath = "";


                    Country = (string)Reader["CountryName"];
                    ClientStatus = (string)Reader["ClientStatus"];
                    Age = (short)Reader["Age"];
                    Gender = (string)Reader["Gender"];
                    AccountNumber = (string)Reader["AccountNumber"];
                    AccountBalance = (decimal)Reader["AccountBalance"];
                    Date = (DateTime)Reader["DateRegister"];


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


            return IsFound;

        }




        public static bool UpdateClientBalance(int ClientID,decimal Value)
        {


            int EffectedRow = 0;

            string query = @"Update Clients
                              set AccountBalance=@Value where ID=@ClientID";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Value", Value);
            command.Parameters.AddWithValue("@ClientID", ClientID);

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




        public static bool FindByClientName(ref int ID,string FullName, ref string Phone,
            ref string Email, ref string Country, ref string AccountNumber, ref
            string Gender, ref short Age, ref decimal AccountBalance, ref DateTime Date,ref string ImagePath, ref string ClientStatus)
        {
            bool IsFound = false;


            string query = @"select * from ClientInfo where FullName = @FullName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FullName", FullName);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;

                    ID = (int)Reader["ID"];
                    FullName = (string)Reader["FullName"];
                    Phone = (string)Reader["PhoneNumber"];

                    if (Reader["Email"] != DBNull.Value)
                        Email = (string)Reader["Email"];
                    else
                        Email = "";

                    if (Reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)Reader["ImagePath"];
                    else
                        ImagePath = "";



                    Country = (string)Reader["CountryName"];
                    Age = (short)Reader["Age"];
                    Gender = (string)Reader["Gender"];
                    ClientStatus = (string)Reader["ClientStatus"];
                    AccountNumber = (string)Reader["AccountNumber"];
                    AccountBalance = (decimal)Reader["AccountBalance"];
                    Date = (DateTime)Reader["DateRegister"];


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


            return IsFound;

        }



        public static bool FindByClientID( int ID, ref string FullName, ref string Phone,
           ref string Email, ref string Country, ref string AccountNumber, ref
           string Gender, ref short Age, ref decimal AccountBalance, ref DateTime Date,ref string ImagePath, ref string ClientStatus)
        {
            bool IsFound = false;


            string query = @"select * from ClientInfo where ID = @ClientID";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClientID", ID);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;

                    ID = (int)Reader["ID"];
                    FullName = (string)Reader["FullName"];
                    Phone = (string)Reader["PhoneNumber"];

                    if (Reader["Email"] != DBNull.Value)
                        Email = (string)Reader["Email"];
                    else
                        Email = "";

                    if (Reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)Reader["ImagePath"];
                    else
                        ImagePath = "";



                    Country = (string)Reader["CountryName"];
                    ClientStatus =(string)Reader["ClientStatus"];
                    Age = (short)Reader["Age"];
                    Gender = (string)Reader["Gender"];
                    AccountNumber = (string)Reader["AccountNumber"];
                    AccountBalance = (decimal)Reader["AccountBalance"];
                    Date = (DateTime)Reader["DateRegister"];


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


            return IsFound;

        }



        public static DataTable FindByClientCountry(string CountryName)
        {
            DataTable  dt =new DataTable();


            string query = @"select * from ClientInfo where CountryName = @CountryName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);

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



        public static bool Update(int ClientID, string FullName, string Phone,
             string Email, string CountryName, string AccountNumber,
            string Gender, short Age, decimal AccountBalance, string ImagePath,string ClientStatus)
        {

            int EffectedRows = 0;


            int CountryID = clsCountryDataAccess.GetCountryIDByName(CountryName);

            int PersonID = clsPersonsDataAccess.GetPersonIDByClientID(ClientID);
            if (!clsPersonsDataAccess.Update(PersonID, FullName, Email, Phone, Gender, CountryID,Age,ImagePath,ClientStatus))
            {  return false; }

            string query = @"Update Clients
                          set AccountNumber=@AccountNumber,AccountBalance=@AccountBalance
                             where Clients.ID=@ClientID";
                       

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientID", ClientID);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            command.Parameters.AddWithValue("@AccountBalance", AccountBalance);


            try
            {
                connection.Open();

                EffectedRows = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
            }
            finally { connection.Close(); }

            return (EffectedRows > 0);

        }


        public static bool EditClientStatus(int ID,string ClientStatus)
        {

            int PersonID = clsPersonsDataAccess.GetPersonIDByClientID(ID);
            return clsPersonsDataAccess.EditPersonStatus(PersonID, ClientStatus);  

        }





        public static DataTable GetAllClients()
        {

            DataTable tb = new DataTable();

            string query = @" select * from ClientInfo ";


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


        public static int Addnew(string FullName, string Phone,
         string Email, string CountryName, string AccountNumber,
        string Gender, short Age, decimal AccountBalance, DateTime DateRegister,string ImagePath,string ClientStatus )
        {
            int ID = -1;

            int CountryID = clsCountryDataAccess.GetCountryIDByName(CountryName);


            int PersonID = clsPersonsDataAccess.Addnew(FullName, Email, Phone, Gender, CountryID, DateRegister, Age, ImagePath,ClientStatus);

            if(PersonID==-1)
            {
                return -1;
            }

            string query = @"Insert into Clients(PersonID,AccountNumber,AccountBalance)
                                    values(@PersonID,@AccountNumber,@AccountBalance);
                                             select Scope_Identity() ";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            command.Parameters.AddWithValue("@AccountBalance", AccountBalance);

            try
            {
                connection.Open();


                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int newID))
                {
                    ID = newID;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return ID;


        }


        public static DataTable GetAllClientID()
        {

            DataTable tb = new DataTable();

            string query = @" select ID  from Clients ";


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



        public static bool ISClientExistsByAccountNumber(string AccountNumber)
        {

            bool ISFound = false;

            string query = "select Found=1 from Clients where AccountNumber=@AccountNumber";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

            try
            {

                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                ISFound = Reader.HasRows;

                Reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return ISFound;

        }

        public static bool ISClientExistsByName(string ClientName)
        {

            bool ISFound = false;

            string query = @"select Found=1 from Clients join 
                        Persons on Clients.PersonID=Persons.ID 
                           where Persons.FullName=@ClientName";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientName", ClientName);

            try
            {

                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                ISFound = Reader.HasRows;

                Reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return ISFound;

        }








      

























    }
}
