using BusinessLayer;
using Guna.UI2.WinForms;
using Microsoft.Win32;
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
    public partial class ManageUsers : Form
    {
        public ManageUsers()
        {
            InitializeComponent();
        }
        clsUsers _User;
        DataTable _dt;
        DataView _dv;
        string _ImagePath="";
        void RefreshUsersInfo()
        {

            _dt = clsUsers.GetAllUsers();
            _dv = _dt.DefaultView;
            dgvUsersData.DataSource = _dt;
            if (_dt.Rows.Count > 0)
            {

                lbNumOfActiveUsers.Text = _dt.Compute("Count(UserStatus)", "UserStatus='Active'").ToString();
                lbNumberOfUnactiveUsers.Text = _dt.Compute("Count(UserStatus)", "UserStatus='InActive'").ToString();
                lbNumOfUsers.Text = _dt.Compute("Count(ID)", null).ToString();
                lbNumOfCountries.Text = _dt.AsEnumerable().Select(row => row.Field<string>("CountryName")).Distinct().Count().ToString();


            }



        }
        DataTable dtCountry;
       
        void FillCoutriesDataInComboBox()
        {

            cmPhoneFormat.DisplayMember = "PhoneFormat";
            cmPhoneFormat.ValueMember = "PhoneFormat";
            cmPhoneFormat.DataSource = new DataView(dtCountry);

            cmPinCode.ValueMember = "PinCode";
            cmPinCode.DisplayMember = "PinCode";
            cmPinCode.DataSource = new DataView(dtCountry);

            cmEditCountryName.DisplayMember = "Name";
            cmEditCountryName.DataSource = new DataView(dtCountry);
            cmEditCountryName.SelectedIndex = -1;


            foreach(DataRow row in dtCountry.Rows)
            {
                cmSearchByCountries.Items.Add(row["Name"]);
            }

        }

        private void ManageUsers_Load(object sender, EventArgs e)
        {
            lbCurrentUsername.Text = clsCurrentUser.UserName;

            if (clsCurrentUser.UserImagePath != "")
                pbCurrentUserImage.ImageLocation = clsCurrentUser.UserImagePath;
            else
                pbCurrentUserImage.Image = Resources.ClientPictureTodelete;
            dtCountry = clsCountry.GetAllCountries();
            RefreshUsersInfo();
            FillCoutriesDataInComboBox();
        }






        private void timer1_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("T");
        }


        


        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddNewUser();
            frm.ShowDialog();
            RefreshUsersInfo();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void jToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        void DeactivaUser(int UserID )
        {

            if (MessageBox.Show("Are you user ,You want to Deactive  this User : " , "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {

                if (clsUsers.Delete(UserID))
                {
                    MessageBox.Show("User Deactivated Successfully");
                    RefreshUsersInfo();
                }
                else
                    MessageBox.Show("User Is Not Deactivated ");

            }
        }




        private void MakeUserActivate(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you sure you want to Activate this User", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if (clsUsers.ActivateUser(Convert.ToInt32(dgvUsersData.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("User Activated Successfully.");
                    RefreshUsersInfo();


                }

            }

        }

        sbyte GetPermission()
        {

            sbyte Permission = 0;


            if (ckCurrencyExchange.Checked && ckLoginRegister.Checked && ckManageClients.Checked
                  && ckManageUsers.Checked && ckTransations.Checked)
            {
                Permission = -1;
            }
            else
            {


                if (ckCurrencyExchange.Checked)
                {
                    Permission += Convert.ToSByte(ckCurrencyExchange.Tag);
                }
                if (ckLoginRegister.Checked)
                {
                    Permission += Convert.ToSByte(ckLoginRegister.Tag);
                }

                if (ckManageClients.Checked)
                {
                    Permission += Convert.ToSByte(ckManageClients.Tag);
                }


                if (ckManageUsers.Checked)
                {
                    Permission += Convert.ToSByte(ckManageUsers.Tag);
                }
                if (ckTransations.Checked)
                {
                    Permission += Convert.ToSByte(ckTransations.Tag);
                }
            }

            
            return Permission;

        }


       

        void ShowPermission(Guna2CheckBox ck)
        {
            short Permission = Convert.ToInt16(ck.Tag);

            if ((_User.Permission &  Permission) == Permission)
            {

                ck.Checked = true;
            }
            else
                ck.Checked= false;


        }

        private void ReMoveTheError(object sender, EventArgs e)
        {

            clsErrorProvider.ReMoveTheError(sender, errorProvider1);

        }

        void MakeFieldsEmpty()
        {

            txtEditUserName.Text = "";
            txtEditage.Text = "";
            txtEditEmail.Text = "";
            txtEditFullName.Text = "";
            txtEditPassword.Text = "";
            txtEditUserName.Text = "";
            mbEditPhoneNumber.Text = "";
            cmEditCountryName.SelectedIndex = -1;
            cmEditGender.SelectedIndex = -1;
            ckCurrencyExchange.Checked = false;
            ckLoginRegister.Checked = false;
            ckManageClients.Checked = false;
            ckManageUsers.Checked = false;
            ckTransations.Checked = false;
            txtShowFUllName.Text = "Admin";
            lbShowUserStatus.Text = "InActive";
            plContainUserInfoToEdit.Enabled = false;
            _ImagePath = "";
            lbRemoveImage.Enabled = false;
            pbOpenFileToGetPb.Enabled = false;  
            pbShowUserPicture.Image = Resources.ClientPictureTodelete;

        }


        void FillEditFields(clsUsers User)
        {
            txtShowFUllName.Text = _User.FullName;
           
                lbShowUserStatus.Text = _User.UserStatus;
            

                txtEditage.Text = _User.Age.ToString();
            txtEditUserName.Text = _User.UserName;
            txtEditEmail.Text = _User.Email; 
            mbEditPhoneNumber.Text = _User.PhoneNumber;
            txtEditPassword.Text = _User.password;
            txtEditFullName.Text = _User.FullName;   
            cmEditGender.Text = _User.Gender;
            cmEditCountryName.Text= _User.CountryName;

                cmEditUserStatus.Text = _User.UserStatus;
            if (_User.ImagePath != "")
                pbShowUserPicture.ImageLocation = _User.ImagePath;
            else
                pbShowUserPicture.Image = Resources.ClientPictureTodelete;

                ShowPermission(ckCurrencyExchange);
            ShowPermission(ckLoginRegister);
            ShowPermission(ckManageClients);
            ShowPermission(ckManageUsers);
            ShowPermission(ckTransations);



        }

        bool CheckIfAllRequiredFieldsFilled()
        {
           

            if (!ShowErrorProvider(txtEditPassword, "Enter Your Password...") ||
                !ShowErrorProvider(cmEditUserStatus, "Select User Status...") ||
                !ShowErrorProvider(txtEditUserName, "Enter Your User Name...") ||
             !ShowErrorProvider(txtEditFullName, "Enter Your Name...") ||
             !ShowErrorProvider(mbEditPhoneNumber, "Enter Your Phone...") ||
             !ShowErrorProvider(cmEditCountryName, "Choose Your Country...") ||
             !ShowErrorProvider(cmEditGender, "Choose Your Gender..."))
            {
                return false;
            }


            if ((!int.TryParse(txtEditage.Text, out int age)) || (age > 100 || age < 15))
                return ShowErrorProvider(txtEditage, "Please Enter a valid age (15-100)...", true);


            if (!mbEditPhoneNumber.MaskCompleted)
                return ShowErrorProvider(mbEditPhoneNumber, "Complete Your Phone...", true);



            return true;
        }
        bool CheckForDuplicateDataInAdd()
        {

            if (_User.Email != txtEditEmail.Text)
                if (clsPersons.ISEmailExistsBefore(txtEditEmail.Text))
                    return ShowErrorProvider(txtEditEmail, "This Email is already exists! Try another one .", true);
                else
                    ShowErrorProvider(txtEditEmail, "");

            if (_User.UserName != txtEditUserName.Text)
                if (clsUsers.IsUserExistsByUserName(txtEditUserName.Text))
                    return ShowErrorProvider(txtEditUserName, "This User Name is already exists!Try another one.", true);
                else ShowErrorProvider(txtEditUserName, "");


            return true;

        }
        bool ShowErrorProvider(Control Field, string Message, bool OtherFields = false)
        {

           return clsErrorProvider.ShowErrorProvider(Field, Message, errorProvider1, OtherFields);
        }
        void GetUserDataFromFields()
        {

            _User.FullName = txtEditFullName.Text;

            _User.UserStatus = cmEditUserStatus.Text;

            _User.UserName = txtEditUserName.Text;
            _User.Email = txtEditEmail.Text;
            _User.CountryName = cmEditCountryName.Text;
            _User.PhoneNumber = mbEditPhoneNumber.Text;

            if (_ImagePath != "")
            {
                _User.ImagePath = _ImagePath;
            }


            _User.Age = Convert.ToInt16(txtEditage.Text);
            _User.Gender = cmEditGender.Text;
            _User.password = txtEditPassword.Text;
            _User.Permission = GetPermission();



        }

        void Edit()
        {

          
            

            if(CheckIfAllRequiredFieldsFilled())
            {

                if (!CheckForDuplicateDataInAdd())
                    return;

                GetUserDataFromFields();

                if (MessageBox.Show("Are you sure you want to Edit this User", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {

                    
                    _User.Save();
                    RefreshUsersInfo();
                    _User=null;
                    MessageBox.Show("User Edited Successfully.");

                }

                MakeFieldsEmpty();

            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            _User = clsUsers.FindByUserID(Convert.ToInt32(dgvUsersData.CurrentRow.Cells[0].Value));
            plContainUserInfoToEdit.Enabled = true;
            lbRemoveImage.Enabled = true;
            pbOpenFileToGetPb.Enabled = true;
            FillEditFields(_User);


        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
          

        }

        private void cmEditCountryName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmEditCountryName.SelectedIndex != -1)
            {
                cmPinCode.SelectedIndex = cmEditCountryName.SelectedIndex;
                cmPhoneFormat.SelectedIndex = cmEditCountryName.SelectedIndex;

                mbEditPhoneNumber.Mask = "(" + cmPinCode.Text + ")" + cmPhoneFormat.Text;
            }
        }

       
        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            MakeFieldsEmpty();

        }

        private void btnDeleteUser_Click_1(object sender, EventArgs e)
        {
            if (_User != null)
                DeactivaUser(_User.ID);
        }

        private void btnEditUserData_Click(object sender, EventArgs e)
        {
            Edit();
        }

        private void lkRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_User != null)
            {
                pbShowUserPicture.Image = Resources.ClientPictureTodelete1;
                _User.ImagePath = "";
                _ImagePath = "";
            }
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbShowUserPicture.Load(openFileDialog1.FileName);
                _ImagePath = openFileDialog1.FileName;
            }
        }

        private void dgvUsersData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearchByUserName_TextChanged(object sender, EventArgs e)
        {
            cmSearchByUsersStatus.SelectedIndex = -1;
            cmSearchByCountries.SelectedIndex = -1;

            _dv.RowFilter = $"UserName like'{txtSearchByUserName.Text}%'";
               

        }

        private void cmSearchByCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmSearchByCountries.SelectedIndex != -1)
            {
                cmSearchByUsersStatus.SelectedIndex = -1;
                _dv.RowFilter = $"CountryName ='{cmSearchByCountries.SelectedItem}'";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cmSearchByCountries.SelectedIndex = -1;
            cmSearchByUsersStatus.SelectedIndex = -1;

            _dv.RowFilter = "";
        }

        private void cmSearchByClientStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmSearchByUsersStatus.SelectedIndex != -1)
            {

                cmSearchByCountries.SelectedIndex = -1;
                _dv.RowFilter = $"UserStatus ='{cmSearchByUsersStatus.SelectedItem}'";


            }
        }

        private void activateToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to deactivated this User", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if (clsUsers.DeactivateUser(Convert.ToInt32(dgvUsersData.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("User deactivated Successfully.");
                    RefreshUsersInfo();

                }

            }
        }
    }
}
