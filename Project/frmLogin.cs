using BusinessLayer;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProjectBankWithDatabase1
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogincs_Load(object sender, EventArgs e)
        {
           
        }

        

        private void ckShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ckShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';

            }
        }


        
        bool GetUserData()
        {


            clsUsers CurrentUser = clsUsers.FindByUserName(txtserName.Text);
            if(CurrentUser==null||CurrentUser.password!=txtPassword.Text)
            {
                MessageBox.Show("This User not Found ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }

            if(CurrentUser.UserStatus=="InActive")
            {
                MessageBox.Show("This User  is Deactivated ", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            clsCurrentUser.Permission = CurrentUser.Permission;
            clsCurrentUser.UserImagePath = CurrentUser.ImagePath;
            clsCurrentUser.UserName = CurrentUser.UserName;
            clsCurrentUser.UserID = CurrentUser.ID;
           


            return true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {


            if (GetUserData())
            {

                clsLoginRegister.AddnewLoginRegister(clsCurrentUser.UserID, clsCurrentUser.UserName);

                Form frm = new frmMainScreen();
                frm.ShowDialog();

            }

        }

        private void txtAddUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtserName.Text))
            {

                e.Cancel = true;
                txtserName.Focus();
                errorProvider1.SetError(txtserName, "You still have to Enroll User Name!");


            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtserName, "");

            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {

                e.Cancel = true;
               txtPassword.Focus();
                errorProvider1.SetError(txtPassword, "There is no Password !!");


            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");

            }
        }
    }
}
