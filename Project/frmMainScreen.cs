using BusinessLayer;
using MyProjectBankWithDatabase1.Properties;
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
    public partial class frmMainScreen : Form
    {
        public frmMainScreen()
        {
            InitializeComponent();
        }
        Form frm;
        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            lbCurrentUsername.Text = clsCurrentUser.UserName;
            if (clsCurrentUser.UserImagePath != "")
                pbCurrentUserImage.ImageLocation = clsCurrentUser.UserImagePath;
            else
                pbCurrentUserImage.Image = Resources.ClientPictureTodelete;

            lbDay.Text = DateTime.Today.ToString("dddd");
            lbGetDate.Text = DateTime.Now.ToString("D");
        }

        void CheckPermission(Form frm,Control btn)
        {

            if ((clsCurrentUser.Permission & Convert.ToInt16(btn.Tag)) == Convert.ToInt16(btn.Tag))
                frm.ShowDialog();
            else
            {
                MessageBox.Show("Access Denied!! Contact Your Admin.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("T");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
          frm = new Form1();
            CheckPermission(frm,btnManageClients);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Application.Restart();

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
           frm = new ManageUsers();
            CheckPermission(frm,btnManageUsers);

        }

        private void btnManageTransactions_Click(object sender, EventArgs e)
        {
         frm = new frmTransactions();
            CheckPermission(frm,btnManageTransactions);

        }

        private void btnManageCurrencyExchange_Click(object sender, EventArgs e)
        {
            frm = new frmCurrencyExchanges();
            CheckPermission(frm,btnManageCurrencyExchange);

        }

        private void btnShowLoginRegister_Click(object sender, EventArgs e)
        {
            frm = new frmLoginRegister();
            CheckPermission(frm,btnShowLoginRegister);

        }
    }
}
