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
    public  class clsUsersDataAccesscs
    {






        public static int Addnew(string UserName, string UserStatus, short Permission, string FullName, string Phone,
        string Email, string CountryName,
       string Gender, short Age, string ImagePath, string Password)
        {
            int ID = -1;

            int CountryID = clsCountryDataAccess.GetCountryIDByName(CountryName);


            int PersonID = clsPersonsDataAccess.Addnew(FullName, Email, Phone, Gender, CountryID, DateTime.Now, Age, ImagePath,UserStatus);

            if (PersonID == -1)
            {
                return -1;
            }

            string query = @"Insert into Users(PersonID,UserName,Password,Permission)
                                    values(@PersonID,@UserName,@Password,@Permission);
                                            select Scope_Identity()  ";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Permission", Permission);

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

       

        public static bool Update(int UserID,string UserName, string UserStatus, short Permission, string FullName, string Phone,
      string Email, string CountryName,
     string Gender, short Age, string ImagePath, string Password)
        {

            int EffectedRows = 0;


            int CountryID = clsCountryDataAccess.GetCountryIDByName(CountryName);
            int PersonID = clsPersonsDataAccess.GetPersonIDByUserID(UserID);
            if (!clsPersonsDataAccess.Update(PersonID, FullName, Email, Phone, Gender, CountryID, Age, ImagePath,UserStatus))
            { return false; }

            string query = @"Update Users
                          set UserName=@UserName,Password=@Password,Permission=@Permission
                             where Users.ID=@UserID";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Permission", Permission);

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



        public static bool FindByUserID(int UserID,ref string UserName,ref string UserStatus,ref short Permission,ref string FullName, ref string Phone,
       ref string Email,ref string CountryName,
      ref string Gender, ref short Age, ref string ImagePath, ref string Password,ref DateTime DateRegister)
        {
            bool IsFound = false;


            string query = @"select * from UsersInfo where ID = @UserID";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;

                    UserID = (int)Reader["ID"];
                    FullName = (string)Reader["FullName"];
                    Phone = (string)Reader["PhoneNumber"];

                    if (Reader["Email"] != DBNull.Value)
                        Email = (string)Reader["Email"];
                    else
                        Email = "";


                    if (Reader["ImagePath"]!= DBNull.Value)
                        ImagePath = (string)Reader["ImagePath"];
                    else
                        ImagePath = "";

                   
                    CountryName = (string)Reader["CountryName"];
                    Age = (short)Reader["Age"];
                    Gender = (string)Reader["Gender"];
                    UserName = (string)Reader["UserName"];
                    Permission = (short)Reader["Permission"];
                    UserStatus = (string)Reader["UserStatus"];
                    DateRegister = (DateTime)Reader["DateRegister"];
                    Password= (string)Reader["Password"];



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


        public static bool FindByUserName(ref int UserID,  string UserName, ref string UserStatus, ref short Permission, ref string FullName, ref string Phone,
      ref string Email, ref string CountryName,
     ref string Gender, ref short Age, ref string ImagePath, ref string Password,ref DateTime DateRegister)
        {
            bool IsFound = false;


            string query = @"select * from UsersInfo where UserName = @UserName";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName",UserName);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;

                    UserID = (int)Reader["ID"];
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


                    CountryName = (string)Reader["CountryName"];
                    Age = (short)Reader["Age"];
                    Gender = (string)Reader["Gender"];
                    UserName = (string)Reader["UserName"];
                    Permission = (short)Reader["Permission"];
                    UserStatus = (string)Reader["UserStatus"];
                    DateRegister = (DateTime)Reader["DateRegister"];
                    Password = (string)Reader["Password"];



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



        public static bool Delete(int UserID)
        {

            int EffectedRows = 0;

            int PersonID = clsPersonsDataAccess.GetPersonIDByUserID(UserID);


            string query = @"delete Users where Users.ID=@ID";
            clsPersonsDataAccess.Delete(PersonID);


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", UserID);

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


        public static DataTable GetAllUsers()
        {

            DataTable tb = new DataTable();

            string query = @" select * from UsersInfo ";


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


        public static bool IsUserExistsByUserName(string UserName)
        {

            bool ISFound = false;

            string query = "select Found=1 from Users where UserName=@UserName";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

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

        public static bool EditUserStatus(int ID, string UsertStatus)
        {

            int PersonID = clsPersonsDataAccess.GetPersonIDByUserID(ID);
            return clsPersonsDataAccess.EditPersonStatus(PersonID, UsertStatus);

        }



    }
}
