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
    public partial class frmLoginRegister : Form
    {
        public frmLoginRegister()
        {
            InitializeComponent();
        }

        DataTable _dt;
        DataView _dv;

        private void frmLoginRegister_Load(object sender, EventArgs e)
        {
            lbCurrentUsername.Text = clsCurrentUser.UserName;

            if (clsCurrentUser.UserImagePath != "")
                pbCurrentUserImage.ImageLocation = clsCurrentUser.UserImagePath;
            else
                pbCurrentUserImage.Image = Resources.ClientPictureTodelete;

            lbDay.Text = DateTime.Today.ToString("dddd");
            lbGetDate.Text = DateTime.Now.ToString("D");

            RefreshData();
        }







        void RefreshData()
        {
            _dt = clsLoginRegister.GetAllLoginRegister();
            dgvLoginRegisterData.DataSource= _dt;
            _dv = _dt.DefaultView;

        }

        private void txtSearchByUserName_TextChanged(object sender, EventArgs e)
        {
            _dv.RowFilter = $"UserName like'{txtSearchByUserName.Text}%'";

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("T");
        }
    }
}
