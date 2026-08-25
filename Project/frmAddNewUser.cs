using BusinessLayer;
using Guna.UI2.WinForms;
using MyProjectBankWithDatabase1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Util;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MyProjectBankWithDatabase1
{
    public partial class frmAddNewUser : Form
    {
        public frmAddNewUser()
        {
            InitializeComponent();
        }
        string _ImagePath = "";
        DataTable dtCountry;
        private void cmAddCountryName_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmPinCode.SelectedIndex = cmAddCountryName.SelectedIndex;
            cmPhoneFormat.SelectedIndex = cmAddCountryName.SelectedIndex;

            mbAddPhoneNumber.Mask = "(" + cmPinCode.Text + ")" + cmPhoneFormat.Text;
        }

       


        class clsFields
        {
            public Guna2TextBox Name;
            public Guna2TextBox Email;
            public Guna2TextBox Age;
            public Guna2TextBox Password;
            public Guna2TextBox UserName;
            public MaskedTextBox PhoneNumber;
            public Guna2ComboBox Gender;
            public Guna2ComboBox Country;
            public Guna2ComboBox UserStatus;
            public Guna2TextBox ConfirmPassword;

        }

        bool CheckIfAllRequiredFieldsFilled(clsFields Fields)
        {

            if (!ShowErrorProvider(Fields.ConfirmPassword, "Confirm Your Password...") ||
                !ShowErrorProvider(Fields.Password, "Enter Your Password...") ||
                !ShowErrorProvider(Fields.UserStatus, "Select User Status...") ||
                !ShowErrorProvider(Fields.UserName, "Enter Your User Name...") ||
             !ShowErrorProvider(Fields.Name, "Enter Your Name...") ||
             !ShowErrorProvider(Fields.PhoneNumber, "Enter Your Phone...") ||
             !ShowErrorProvider(Fields.Country, "Choose Your Country...") ||
             !ShowErrorProvider(Fields.Gender, "Choose Your Gender..."))
            {
                return false;
            }
            if (Fields.ConfirmPassword.Text != txtAddPassword.Text)
                return ShowErrorProvider(Fields.ConfirmPassword, "The Password is not True", true);
           

            if ((!int.TryParse(Fields.Age.Text, out int age)) || (age > 100 || age < 15))
                return ShowErrorProvider(Fields.Age, "Please Enter a valid age (15-100)...", true);
           

            if (!Fields.PhoneNumber.MaskCompleted)
                return ShowErrorProvider(Fields.PhoneNumber, "Complete Your Phone...", true);



            return true;
        }
        bool CheckForDuplicateDataInAdd()
        {

            if (clsPersons.ISEmailExistsBefore(txtAddEmail.Text))
                return ShowErrorProvider(txtAddEmail, "This Email is already exists! Try another one .", true);
          

            if (clsUsers.IsUserExistsByUserName(txtAddUserName.Text))
                return ShowErrorProvider(txtAddUserName, "This User Name is already exists!Try another one.", true);


            return true;
        }
        bool ShowErrorProvider(Control Field, string Message, bool OtherFields = false)
        {

            if (OtherFields)
            {
                errorProvider1.SetError(Field, Message);
                Field.Focus();
                return false;

            }
            if (string.IsNullOrWhiteSpace(Field.Text))
            {
                errorProvider1.SetError(Field, Message);
                Field.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(Field, "");
                return true;
            }
        }
        sbyte GetPermission()
        {

            sbyte Permission = 0;

            if (ckFullAccess.Checked)
            {
                Permission += Convert.ToSByte(ckFullAccess.Tag);
                
            }
            else
            {
                if (ckAddCurrencyExchange.Checked)
                {
                    Permission += Convert.ToSByte(ckAddCurrencyExchange.Tag);
                }
                if (ckAddLoginRegister.Checked)
                {
                    Permission += Convert.ToSByte(ckAddLoginRegister.Tag);
                }

                if (ckAddManageClients.Checked)
                {
                    Permission += Convert.ToSByte(ckAddManageClients.Tag);
                }


                if (ckAddManageUsers.Checked)
                {
                    Permission += Convert.ToSByte(ckAddManageUsers.Tag);
                }
                if (ckAddTransations.Checked)
                {
                    Permission += Convert.ToSByte(ckAddTransations.Tag);
                }


            }

            return Permission;
        }


        void GetUserDataFromFields(ref clsUsers User, clsFields Fields)
        {
            User.UserName = Fields.UserName.Text;

            User.UserStatus = Fields.UserStatus.Text;
           

                User.Email = Fields.Email.Text;
            User.PhoneNumber = Fields.PhoneNumber.Text;
            User.CountryName = Fields.Country.Text;
            User.Gender = Fields.Gender.Text;
            User.password = Fields.Password.Text;
            User.Date = DateTime.Now;


            if (_ImagePath != "")
                User.ImagePath = _ImagePath;
           

                User.Permission = GetPermission();
            User.FullName = Fields.Name.Text;
            User.Age = Convert.ToInt16(Fields.Age.Text);


        }

        void MakeCkPermissionFalse()
        {

            ckAddCurrencyExchange.Checked = false;
            ckAddLoginRegister.Checked = false;
            ckAddManageClients.Checked = false;
            ckAddTransations.Checked = false;
            ckAddManageUsers.Checked = false;
            ckFullAccess.Checked = true;
        }
        void MakeFieldsEmpty(clsFields Fields)
        {

            Fields.UserStatus.SelectedIndex = -1;
            Fields.UserName.Text = "";
            Fields.Email.Text = "";
            Fields.Password.Text = "";
            Fields.Country.SelectedIndex = -1;
            Fields.Gender.SelectedIndex = -1;
            Fields.Name.Text = "";
            Fields.PhoneNumber.Text = "";
            Fields.Age.Text = "";
            Fields.ConfirmPassword.Text = "";

            MakeCkPermissionFalse();





        }
        void AddNew()
        {

            clsFields fields = ReturnAddUserFields();
            if (CheckIfAllRequiredFieldsFilled(fields))
            {

                if (!CheckForDuplicateDataInAdd())
                    return;


                clsUsers _User = new clsUsers();
                GetUserDataFromFields(ref _User, fields);

                if (MessageBox.Show("Are you sure you want to Add this User", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {

                    if (_User.Save())
                        MessageBox.Show("User Added Successfully.", "Seccess");
                    else
                        MessageBox.Show("Failed Added", "Failure");




                    
                }



                MakeFieldsEmpty(fields);

            }


        }












        clsFields ReturnAddUserFields()
        {

            clsFields fields = new clsFields();
            fields.Name = txtAddFllName;
            fields.Email = txtAddEmail;
            fields.Age = txtAddage;
            fields.Password = txtAddPassword;
            fields.UserName = txtAddUserName;
            fields.PhoneNumber = mbAddPhoneNumber;
            fields.Gender = cmAddGender;
            fields.Country = cmAddCountryName;
            fields.UserStatus = cmAddUserStatus;
            fields.ConfirmPassword = txtConfirmPassword;

            return fields;

        }




        private void AddNewUser_Load(object sender, EventArgs e)
        {

            dtCountry = clsCountry.GetAllCountries();

            cmPhoneFormat.DisplayMember = "PhoneFormat";
            cmPhoneFormat.ValueMember = "PhoneFormat";
            cmPhoneFormat.DataSource = new DataView(dtCountry);

            cmPinCode.ValueMember = "PinCode";
            cmPinCode.DisplayMember = "PinCode";
            cmPinCode.DataSource = new DataView(dtCountry);

            cmAddCountryName.DisplayMember = "Name";
            cmAddCountryName.DataSource = new DataView(dtCountry);

            ckFullAccess.Checked = true;
        }





        private void ReMoveTheError(object sender, EventArgs e)
        {


            if (sender is Guna2TextBox txt)
            {
                ShowErrorProvider(txt, "");
            }


            if (sender is Guna2ComboBox cm)
            {
                ShowErrorProvider(cm, "");
            }

            if (sender is MaskedTextBox MB)
            {
                ShowErrorProvider(MB, "");
            }

        }




        private void btnSaveUsers_Click(object sender, EventArgs e)
        {
            AddNew();
        }

        private void ckFullAccess_CheckedChanged(object sender, EventArgs e)
        {
            if (ckFullAccess.Checked)
            {
                lbContainPermissions.Enabled = false;
                MakeCkPermissionFalse();
            }
            else
                lbContainPermissions.Enabled = true;
        }

        private void btnCancelAddUser_Click(object sender, EventArgs e)
        {
            clsFields Fields = ReturnAddUserFields();
            MakeFieldsEmpty(Fields);
            this.Close();
        }

        private void ckShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ckShowPassword.Checked)
            {
                txtAddPassword.PasswordChar = '\0';
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtAddPassword.PasswordChar = '*';
                txtConfirmPassword.PasswordChar = '*';

            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {

                pbAddPictureForUser.Load(openFileDialog1.FileName);
                _ImagePath = openFileDialog1.FileName;


            }
        }
    }
}
