using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public  class clsCountry
    {




        public string CountryName { get; set; }
        public int ID { get; set; }
        public string ImagePath { get; set; }
        public string PinCode { get; set; }
        public string PhoneFormat { get; set; }
        enum enMode { AddNew = 0, Update = 1 }
       

        enMode Mode = new enMode();

        private clsCountry(int ID, string CountryName,string ImagePath,string PhoneFormat,string PinCode)
        {
            this.ID = ID;
            this.CountryName = CountryName;
            this.ImagePath = ImagePath;
            this.PinCode = PinCode;
            this.PhoneFormat = PhoneFormat;
           
            Mode = enMode.Update;

        }

        public clsCountry()
        {
            this.ID = -1;
            this.CountryName = "";
            this.ImagePath = "";
            this.PinCode = "";
            this.PhoneFormat = "";

            Mode = enMode.AddNew;

        }



        private bool _Update()
        {
            return clsCountryDataAccess.Update(this.ID, this.CountryName,this.ImagePath,this.PhoneFormat,this.PinCode);
        }
        private bool _AddNew()
        {
            this.ID = clsCountryDataAccess.Addnew(this.CountryName,this.ImagePath, this.PhoneFormat, this.PinCode);

            return (this.ID != -1);
        }
        public static clsCountry Find(string CountryName)
        {

            int ID = -1;
            string ImagePath = "";
            string PinCode = "";
            string PhoneForamt = "";

            if (clsCountryDataAccess.FindCountryByName(CountryName,ref ID,ref ImagePath,ref PhoneForamt,ref PinCode))
                return new clsCountry(ID, CountryName,ImagePath,PhoneForamt,PinCode);

            else return null;


        }


        public static clsCountry Find(int ID)
        {

            string CountryName = "";
            string ImagePath = "";
            string PinCode = "";
            string PhoneForamt = "";

            if (clsCountryDataAccess.FindCountryByID(ref CountryName,ID,ref ImagePath, ref PhoneForamt, ref PinCode))
                return new clsCountry(ID, CountryName, ImagePath,PhoneForamt,PinCode);

            else return null;


        }



        public bool Save()
        {
            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _Update();

            }

            return true;
        }

        public static bool Delete(int ID)
        {
            return true;
        }


        public static bool ISCountryExists(string CountryName)
        {
            return clsCountryDataAccess.ISCountryExists(CountryName);

        }

        public static int GetDistinctCountriesOfClient()
        {
            return clsCountryDataAccess.GetDistinctCountreisOfClients();
        }
        public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        }

       
        public static int GetCountryIDByName(string Name)
        {
            return clsCountryDataAccess.GetCountryIDByName(Name);
        }

      

















    }
}
