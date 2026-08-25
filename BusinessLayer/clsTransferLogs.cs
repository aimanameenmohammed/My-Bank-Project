
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsTransferLogs
    {



        public static DataTable GetAllTransferLogsData()
        {
            return clsTransferDataAccess.GetAllTransfersData();
        }

        public static bool AddTranferLogsHistory(DateTime Date, int SenderClientID, int ReceiveClientID, decimal SenderBalanceBefore, decimal ReceiveBalanceBefore, decimal Amount,
            decimal SenderBalanceAfter, decimal ReceiveBalanceAfter, int UserID)
        {

            return clsTransferDataAccess.AddTransferLogsHistory(Date,SenderClientID,ReceiveClientID,SenderBalanceBefore,ReceiveBalanceBefore,Amount,SenderBalanceAfter,ReceiveBalanceAfter,UserID);

        }



    }
}
