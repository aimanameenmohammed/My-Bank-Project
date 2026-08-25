using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsUsers
    {




        public string FullName { get; set; }
        public string ImagePath { get; set; }
        public int ID { get; set; }
        public string UserName { get; set; }
        public short Permission { get; set; }
        public short Age { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryName { get; set; }
        public string Gender { get; set; }
        public DateTime Date { get; set; }
        public string Email { get; set; }
        public string UserStatus { get; set; }
        public string password {  get; set; }   



        enum enMode { Update = 0, AddNew = 1 };
        enMode _Mode;



        private bool _Addnew()
        {

            this.ID = clsUsersDataAccesscs.Addnew(this.UserName, this.UserStatus, this.Permission, this.FullName, this.PhoneNumber, this.Email, this.CountryName, this.Gender, this.Age, this.ImagePath, this.password);

            return (ID != -1);

        }
        private bool _Update()
        {
            return (clsUsersDataAccesscs.Update(this.ID, this.UserName, this.UserStatus, this.Permission, this.FullName, this.PhoneNumber, this.Email, this.CountryName, this.Gender, this.Age, this.ImagePath, this.password));

        }


        public clsUsers()
        {
            this.Email = "";
            this.PhoneNumber = string.Empty;
            this.CountryName = string.Empty;
            this.Gender = string.Empty;
            this.Age = -1;
            this.ID = -1;
            this.FullName = string.Empty;
            this.UserName = string.Empty;
            this.Permission = -1;
            this.ImagePath = string.Empty;
            this.UserStatus = "";
            this.password = string.Empty;

            _Mode = enMode.AddNew;

        }

        private clsUsers(int ID, string FullName, string Phone, string Email,
            string Gender, short Age, short Permission, string  Password,string UserName, string UserStatus, DateTime Date, string Country, string imagePath)
        {

            this.Email = Email;
            this.PhoneNumber = Phone;
            this.CountryName = Country;
            this.Gender = Gender;
            this.Age = Age;
            this.ImagePath = imagePath;
            this.ID = ID;
            this.Date = Date;
            this.FullName = FullName;
            this.UserName = UserName;
            this.Permission = Permission;
            this.UserStatus = UserStatus;
            this.password = Password;

            _Mode = enMode.Update;

        }


        public bool Save()
        {

            if (this.ImagePath == "" || this.ImagePath == @"C:\Users\Ayman AL-Amri\Desktop\user6.png" || this.ImagePath == @"C:\Users\Ayman AL-Amri\Desktop\Female.png")
            {

                if (this.Gender == "Male")
                    this.ImagePath = @"C:\Users\Ayman AL-Amri\Desktop\user6.png";
                else
                    this.ImagePath = @"C:\Users\Ayman AL-Amri\Desktop\Female.png";
            }

            switch (_Mode)
            {

                case enMode.AddNew:
                    if (_Addnew())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    { return false; }

                case enMode.Update:
                    return (_Update());
            }


            return false;
        }



        public static clsUsers FindByUserName(string UserName)
        {


            string FullName = "";
            string Email = "";
            string Country = "";
            string Gender = "";
            short Permission = -1;
            DateTime Date = DateTime.Now;
            int UserID = -1;
            string Phone = "";
            short Age = 0;
            string ImagePath = "";
            string Password = "";
            string UserStatus = "";


            if (clsUsersDataAccesscs.FindByUserName(ref UserID,UserName, ref UserStatus, ref Permission, ref FullName, ref Phone, ref Email, ref Country, ref Gender, ref Age, ref ImagePath, ref Password,ref Date))
            {
                return new clsUsers(UserID,FullName,Phone,Email,Gender,Age,Permission,Password,UserName,UserStatus,Date,Country,ImagePath);
            }
            else

                return null;

        }

        public static clsUsers FindByUserID(int UserID)
        {


            string FullName = "";
            string Email = "";
            string Country = "";
            string Gender = "";
            short Permission = -1;
            DateTime Date = DateTime.Now;
            string Phone = "";
            string UserName = "";
            short Age = 0;
            string ImagePath = "";
            string Password = "";
            string UserStatus = "";


            if (clsUsersDataAccesscs.FindByUserID( UserID,ref UserName, ref UserStatus, ref Permission, ref FullName, ref Phone, ref Email, ref Country, ref Gender, ref Age, ref ImagePath, ref Password, ref Date))
            {
                return new clsUsers(UserID, FullName, Phone, Email, Gender, Age, Permission, Password, UserName, UserStatus, Date, Country, ImagePath);
            }
            else

                return null;

        }


        public static bool Delete( int UserID )
        {
            return clsUsersDataAccesscs.Delete(UserID);
        }


      

        public static DataTable GetAllUsers()
        {
            return clsUsersDataAccesscs.GetAllUsers();
        }


        public static bool IsUserExistsByUserName(string UserName)
        {
            return clsUsersDataAccesscs.IsUserExistsByUserName(UserName);
        }


        public static bool DeactivateUser(int UserID)
        {
            return clsUsersDataAccesscs.EditUserStatus(UserID, "InActive");
        }
        public static bool ActivateUser(int UserID)
        {
            return clsUsersDataAccesscs.EditUserStatus(UserID, "Active");

        }

    }
}
