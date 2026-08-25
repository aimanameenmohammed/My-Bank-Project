using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsLoginRegister
    {





        public static bool AddnewLoginRegister(int UserID,string UserName)
        {
            return clsLoginRegisterDataAccess.Addnew(UserID, UserName); 
        }

        public static DataTable GetAllLoginRegister()
        {
            return clsLoginRegisterDataAccess.GetAllLoginRegisters();
        }








    }
}
