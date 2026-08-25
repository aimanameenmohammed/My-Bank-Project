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
    public class clsClients
    {

        public string FullName { get; set; }
        public string ImagePath { get; set; }
        public int ID { get; set; }
        public string AccountNumber { get; set; }
        public decimal AccountBalance { get; set; }
        public short Age { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryName { get; set; }
        public string Gender { get; set; }
        public DateTime Date { get; set; }
        public string Email { get; set; }
        public string Clientstatus { get; set; }  


        enum enMode { Update = 0, AddNew = 1 };
        enMode _Mode;



        private bool _Addnew()
        {

            this.ID = clsDataAcessClients.Addnew(this.FullName, this.PhoneNumber, this.Email, this.CountryName, this.AccountNumber, this.Gender, this.Age, this.AccountBalance, this.Date,this.ImagePath,this.Clientstatus);

            return (ID != -1);

        }

        private bool _Update()
        {
            return (clsDataAcessClients.Update(this.ID, this.FullName, this.PhoneNumber, this.Email, this.CountryName, this.AccountNumber, this.Gender, this.Age, this.AccountBalance, this.ImagePath,this.Clientstatus));

        }


        public clsClients()
        {
            this.Email = "";
            this.PhoneNumber = string.Empty;
            this.CountryName = string.Empty;
            this.Gender = string.Empty;
            this.Age = -1;
            this.ID = -1;
            this.Date = DateTime.Now;
            this.FullName = string.Empty;
            this.AccountNumber = string.Empty;
            this.AccountBalance = -1;
            this.ImagePath = string.Empty;
            this.Clientstatus = "";

            _Mode = enMode.AddNew;

        }

        private clsClients(int ID, string FullName, string Phone, string Email,
            string Gender, short Age, decimal AccountBalance, string AccountNumber, DateTime Date, string Country, string imagePath,string ClientStatus)
        {

            this.Email = Email;
            this.PhoneNumber = Phone;
            this.CountryName = Country;
            this.Gender = Gender;
            this.Age = Age;
            this.ImagePath= imagePath;
            this.ID = ID;
            this.Date = Date;
            this.FullName = FullName;
            this.AccountNumber = AccountNumber;
            this.AccountBalance = AccountBalance;
            this.Clientstatus = ClientStatus;
            _Mode = enMode.Update;
        }
        public static clsClients FindByAccountNumber(string AccountNumber)
        {


            string FullName = "";
            string Email = "";
            string Country = "";
            string Gender = "";
            decimal AccountBalance = 0;
            DateTime Date = DateTime.Now;
            string Phone = "";
            short Age = 0;
            int ID = -1;
            string ImagePath = "";
            string ClientStatus ="";


            if (clsDataAcessClients.FindByAccountNumber(ref ID, ref FullName, ref Phone, ref Email, ref Country, AccountNumber, ref Gender, ref Age, ref AccountBalance, ref Date,ref ImagePath,ref ClientStatus))
            {
                return new clsClients(ID, FullName, Phone, Email, Gender, Age, AccountBalance, AccountNumber, Date, Country,ImagePath, ClientStatus);
            }
            else

                return null;
        }

        public static clsClients FindByClientName(string ClientName)
        {


            string AccountNumber = "";
            string Email = "";
            string Country = "";
            string Gender = "";
            decimal AccountBalance = 0;
            DateTime Date = DateTime.Now;
            string Phone = "";
            short Age = 0;
            int ID = -1;
            string ImagePath = "";
            string ClientStatus ="";


            if (clsDataAcessClients.FindByClientName(ref ID, ClientName, ref Phone, ref Email, ref Country, ref AccountNumber, ref Gender, ref Age, ref AccountBalance, ref Date,ref ImagePath,ref ClientStatus))
            {
                return new clsClients(ID, ClientName, Phone, Email, Gender, Age, AccountBalance, AccountNumber, Date, Country, ImagePath  ,ClientStatus );
            }
            else

                return null;
        }

        public static clsClients FindByClientID(int ID)
        {

            string ClientName = "";
            string AccountNumber = "";
            string Email = "";
            string Country = "";
            string Gender = "";
            decimal AccountBalance = 0;
            DateTime Date = DateTime.Now;
            string Phone = "";
            short Age = 0;
            string ImagePath = "";
            string ClientStatus ="";


            if (clsDataAcessClients.FindByClientID( ID, ref ClientName, ref Phone, ref Email, ref Country, ref AccountNumber, ref Gender, ref Age, ref AccountBalance, ref Date,ref ImagePath,ref ClientStatus))
            {
                return new clsClients(ID, ClientName, Phone, Email, Gender, Age, AccountBalance, AccountNumber, Date, Country, ImagePath, ClientStatus);
            }
            else

                return null;
        }


        public static DataTable FindByClientCountry(string CountryName)
        {
            return clsDataAcessClients.FindByClientCountry(CountryName);
        }


        public static DataTable GetAllClientID()
        {
            return clsDataAcessClients.GetAllClientID();    
        }
        public bool Save()
        {


            if (this.ImagePath == "" || this.ImagePath == @"C:\Users\Ayman AL-Amri\Desktop\user6.png" || this.ImagePath == @"C:\Users\Ayman AL-Amri\Desktop\Female.png")
            {

                if (this.Gender== "Male")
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





        public static DataTable GetAllClients()
        {
            return clsDataAcessClients.GetAllClients();
        }

      

       

        public static bool ISClientExistsByAccountNumber(string AccountNumber)
        {
            return clsDataAcessClients.ISClientExistsByAccountNumber(AccountNumber);
        }



        public static bool DeactivateClient(int ClientID)
        {
            return clsDataAcessClients.EditClientStatus(ClientID,"InActive");
        }
        public static bool ActivateClient(int ClientID)
        {
            return clsDataAcessClients.EditClientStatus(ClientID, "Active");
        }


       public bool Deposite(decimal Amount,int UserID,string Operationtype= "Deposite")
        {
            decimal BalanceBefore = this.AccountBalance;
            this.AccountBalance += Amount;
            if(!clsDataAcessClients.UpdateClientBalance(this.ID, this.AccountBalance))
                { return false; }

            if(!clsTransactions.AddTransactionHistory(this.ID,Operationtype , BalanceBefore, Amount,this.AccountBalance,DateTime.Now, UserID))
            return false;

            return true;
        }

        public bool Withdraw(decimal Amount, int UserID,string OperationType= "Withdraw")
        {

            if (this.AccountBalance < Amount)
                return false;

            decimal BalanceBefore = this.AccountBalance;
            this.AccountBalance -= Amount;
            if (!clsDataAcessClients.UpdateClientBalance(this.ID, this.AccountBalance))
            { return false; }

            if (!clsTransactions.AddTransactionHistory(this.ID,OperationType,BalanceBefore, Amount,this.AccountBalance, DateTime.Now, UserID))
                return false;

            return true;
        }

       public bool Transfer(decimal Amount,clsClients ReceiveClient,int UserID)
        {

            decimal SenderBalanceBefore=this.AccountBalance;    
            decimal ReceiveBalanceBefore=ReceiveClient.AccountBalance;


            if (!Withdraw(Amount, UserID, "Transfer Out"))
                return false;

           if(!ReceiveClient.Deposite(Amount,UserID,"Transfer In"))
                return false;

            if (!clsTransferLogs.AddTranferLogsHistory(DateTime.Now, this.ID, ReceiveClient.ID, SenderBalanceBefore, ReceiveBalanceBefore, Amount,
                this.AccountBalance, ReceiveClient.AccountBalance, UserID))
                return false;

            return true;
        }












    }
}
