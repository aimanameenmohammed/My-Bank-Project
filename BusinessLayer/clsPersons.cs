using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public  class clsPersons
    {



        public static bool ISEmailExistsBefore(string Email)
        {
            return clsPersonsDataAccess.IsEmailExistsBefore(Email);
        }



    }
}
