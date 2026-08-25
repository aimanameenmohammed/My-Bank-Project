using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsCurrencyExchangeHistories
    {



        enum enMode { Addnew = 1 }

        enMode _Mode;

        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public decimal FromAmount { get; set; }
        public decimal ToAmount { get; set; }
        public decimal RateUsed { get; set; }
        public int UserID { get; set; }


        public clsCurrencyExchangeHistories()
        {

            this.ToCurrency = string.Empty;
            this.FromCurrency = string.Empty;
            this.FromAmount = 0;
            this.ToAmount = 0;
            this.RateUsed = 0;
            this.UserID = -1;

        }
        private bool _Addnew()
        {

            return clsCurrencyExchangeHistoryDataAccess.AddNewCurrencyExchangeHistory(this.FromCurrency,this.ToCurrency,this.FromAmount,this.ToAmount,this.RateUsed,UserID);
        }
      
        public bool Save()
        {



            switch (_Mode)
            {

                case enMode.Addnew:
                    if (_Addnew())
                    {
                        
                        return true;
                    }
                    else
                    { return false; }

             
            }


            return false;
        }

        public static DataTable GetAllCurrencyExchangeHistories()
        {
            return clsCurrencyExchangeHistoryDataAccess.GetAllCurrencyExchangeHistories();
        }

        public static bool Delete(int ID)
        {
            return clsCurrencyExchangeHistoryDataAccess.DeleteCurrencyExchangeHistory(ID);  
        }






    }
}
