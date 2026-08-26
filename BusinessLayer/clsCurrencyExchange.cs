using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsCurrencyExchange
    {


        enum enMode { Addnew = 1, Update = 2 }

        enMode _Mode;

        public int ID { get; set; }
        public int CountryID { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public decimal BuyRate { get; set; }
        public decimal SellRate { get; set; }
        public string ImagePath { get; set; }
        public DateTime LastUpdate { get; set; }





        private clsCurrencyExchange(int ID, string currencyName, int CountryID, string CurrencyCode, decimal BuyRate, decimal SellRate, DateTime LastUpdate)
        {


            this.ID = ID;
            this.CountryID = CountryID;
            this.CurrencyCode = CurrencyCode;
            this.CurrencyName = currencyName;
            this.BuyRate = BuyRate;
            this.SellRate = SellRate;
            this.LastUpdate = LastUpdate;

            _Mode = enMode.Update;

        }


        private clsCurrencyExchange(decimal BuyRate, decimal SellRate)
        {

            this.BuyRate = BuyRate;
            this.SellRate = SellRate;

        }









        public clsCurrencyExchange()
        {
            this.ID = -1;
            this.CurrencyCode = "";
            this.CurrencyName = "";
            this.SellRate = 0;
            this.BuyRate = 0;
            this.ImagePath = "";
            this.CountryID =-1;
            this.LastUpdate = DateTime.Now;
            _Mode = enMode.Addnew;

        }



        public static DataTable GetAllCurrencyData()
        {
            return clsCurrencyExchangesDataAccess.GetAllCurrencyData();
        }


        private bool _Addnew()
        {

            this.ID = clsCurrencyExchangesDataAccess.AddNewCurrencyExchage(this.CurrencyCode, this.ImagePath, this.CountryID, this.CurrencyName, this.BuyRate, this.SellRate);
            return (this.ID != -1);
        }
        private bool _Update()
        {

            return clsCurrencyExchangesDataAccess.UpdateByCurrencyCode(this.CurrencyCode, this.ImagePath, this.CountryID, this.CurrencyName, this.BuyRate, this.SellRate);
        }

        public bool Save()
        {



            switch (_Mode)
            {

                case enMode.Addnew:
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





        private static clsCurrencyExchange GetCurrencySellAndBuyRate(string CurrencyCode)
        {

            decimal SellRate = 0;
            decimal BuyRate = 0;

            if (clsCurrencyExchangesDataAccess.FindeCurrencySellAndBuyRate(CurrencyCode, ref BuyRate, ref SellRate))
                return new clsCurrencyExchange(BuyRate, SellRate);
            else
                return null;



        }





        public static clsCurrencyExchange FindCurrencyExchageByCode(int ID)
        {

            int countryID = -1;
            string CurrencyName = "";
            decimal BuyRate = 0;
            decimal SellRate = 0;
            string CurrencyCode = "";
            DateTime LastUdpate = DateTime.Now;

            if (clsCurrencyExchangesDataAccess.FindCurrencyByCurrencyID(ref CurrencyCode,ID, ref countryID, ref CurrencyName, ref BuyRate, ref SellRate, LastUdpate))
                return new clsCurrencyExchange(ID, CurrencyName, countryID, CurrencyCode, BuyRate, SellRate, LastUdpate);



            else
                return null;

        }

        public static bool DeleteByID(int CurrencyID)
        {
            return clsCurrencyExchangesDataAccess.DeleteByID(CurrencyID);
        }



        public static bool IsCurrencyExistsByCurrencyName(string CurrencyName)
        {
            return clsCurrencyExchangesDataAccess.IsCurrencyExistsByCurrencyName(CurrencyName);   
        }

        public static bool Exchange(string fromCurrency, string toCurrency, decimal FromAmount,int UserID,ref decimal ToAmount, ref decimal RateUsed)
        {

            if (FromAmount <= 0)
                return false;

           
           
            clsCurrencyExchange FromCurrency=GetCurrencySellAndBuyRate(fromCurrency);
            clsCurrencyExchange ToCurrency = GetCurrencySellAndBuyRate(toCurrency);


            if(fromCurrency=="USD")
            {

                RateUsed = ToCurrency.SellRate;
                ToAmount = FromAmount * RateUsed;


            }
            else if(toCurrency=="USD")
            {

                RateUsed = FromCurrency.BuyRate;
                ToAmount = FromAmount / RateUsed;

            }
            else
            {
                decimal USD = FromAmount / FromCurrency.BuyRate;
                ToAmount = USD * ToCurrency.SellRate;
                RateUsed = ToAmount / FromAmount;
            }



            if (!clsCurrencyExchangeHistoryDataAccess.AddNewCurrencyExchangeHistory(fromCurrency, toCurrency, FromAmount, ToAmount, RateUsed, UserID))
                return false;




            return true;
        }




    }


}

