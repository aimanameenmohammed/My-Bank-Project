using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProjectBankWithDatabase1
{
    public class clsErrorProvider
    {
       public static bool ShowErrorProvider(Control Field, string Message,ErrorProvider Er, bool OtherFields = false)
        {

            if (OtherFields)
            {
                Er.SetError(Field, Message);
                Field.Focus();
                return false;

            }
            if (string.IsNullOrWhiteSpace(Field.Text))
            {
                Er.SetError(Field, Message);
                Field.Focus();
                return false;
            }
            else
            {
                Er.SetError(Field, "");
                return true;
            }
        }


        public static void ReMoveTheError(object sender, ErrorProvider Er)
        {

            Control ct = sender as Control;
               ShowErrorProvider(ct, "", Er);
        }

    }
}
