using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsPersonsDataAccess
    {





       
        public static int GetPersonIDByAccountNumber(string  AccountNumber)
        {


            int PersonID = -1;

            string query = "select PersonID from Clients where AccountNumber=@AccountNumber";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    PersonID = ID;
                }


            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }


            return PersonID;
        }

        public static int GetPersonIDByClientID(int ClientID)
        {


            int PersonID = -1;

            string query = "select PersonID from Clients where ID=@ClientID";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClientID", ClientID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    PersonID = ID;
                }


            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }


            return PersonID;
        }

        public static int GetPersonIDByUserID(int UserID)
        {


            int PersonID = -1;

            string query = "select PersonID from Users where ID=@UserID";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    PersonID = ID;
                }


            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }


            return PersonID;
        }



        public static bool EditPersonStatus(int  PersonID,string Status)
        {

            int EffectedRows = -1; 

            string query = @"Update Persons
                            set Status=@StatusType
                          where ID=@PersonID  ";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StatusType", Status);
            command.Parameters.AddWithValue("@PersonID", PersonID);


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


        public static int Addnew(string FullName, string Email, string Phone, string Gender, int CountryID, DateTime DateRegister, short Age,string ImagePath,string status)
        {

            int ID = -1;

            string query = @"Insert into Persons(FullName,Email,Age,Gender,PhoneNumber,CountryID,DateRegister,ImagePath,Status)
                                        values(@FullName,@Email,@Age,@Gender,@Phone,@CountryID,@DateRegister,@ImagePath,@Status);
                                        select Scope_Identity() ";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FullName", FullName);

            if (Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);



            if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);




            command.Parameters.AddWithValue("@Age", Age);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@DateRegister", DateRegister);
            command.Parameters.AddWithValue("@Status", status);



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
            finally { connection.Close(); }


            return ID;



        }

        public static bool Update(int ID,string FullName, string Email, string Phone, string Gender, int CountryID, short Age,string ImagePath,string Status)
        {

            int EffectedRows = 0; 

            string query = @"Update Persons
                      set FullName=@FullName,Email=@Email,Age=@Age,PhoneNumber=@Phone,
                          Gender=@Gender,CountryID=@CountryID,
                       ImagePath=@ImagePath,Status=@Status    where Persons.ID=@ID";

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString); 
            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@FullName", FullName);

            if (Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);

            if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);


            command.Parameters.AddWithValue("@Age", Age);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@CountryID", CountryID);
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

        public static bool IsEmailExistsBefore(string Email)
        {

            bool ISFound = false;

            string query = "select Found=1 from Persons where Email=@Email";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", Email);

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

       

        public static int CountGender(char GenderType)
        {

            int Count = 0;

            string query = @"select count(Persons.Gender) as CountMale from Persons join Clients on Persons.ID=Clients.PersonID where Gender like''+@GenderType+'%'";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GenderType", GenderType);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int GenderN))
                {
                    Count = GenderN;
                }

            }
            catch (Exception ex)
            { }
            finally
            { connection.Close(); }

            return Count;

        }

        public static bool Delete(int PersonID)
        {

            int EffectedRows = 0;

            string query = @"delete Persons where Persons.ID=@PersonID";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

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









    }
}
