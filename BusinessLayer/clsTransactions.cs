using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsTransactions
    {



       public static DataTable GetAllTransactiosData()
        {
            return clsTransactionsDataAccess.GetAllTransActionsData();
        }

       
        public static bool AddTransactionHistory(int ClientID,string TransactionType,decimal BalanceBefore,decimal Amount,decimal BalanceAfter,DateTime dt,int UserID)
        {

            return clsTransactionsDataAccess.AddTransactiosHistory(ClientID, TransactionType, BalanceBefore, Amount, BalanceAfter, dt, UserID);

        }

        
       





    }
}
