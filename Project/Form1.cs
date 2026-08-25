using BusinessLayer;
using Guna.UI2.WinForms;
using MyProjectBankWithDatabase1.Properties;
using System;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
namespace MyProjectBankWithDatabase1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();



        }
        private DataTable _dt;
        clsClients _Client;
        DataView _dv;
        string _ImagePath = "";
        DataTable dtCountry;
        private void GetTabIndexControlClient(object sender, EventArgs e)
        {
            Control tb = (Control)sender;
            tbControlClients.SelectedIndex = Convert.ToByte(tb.Tag);
           
        }

     

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }
        void FillClientIDInComboBox(Guna2ComboBox cm)
        {
            cm.Items.Clear();   
            foreach (DataRow dr in _dt.Rows)
            {
                cm.Items.Add(dr["ID"]);   

            }
        }

        void LoadDataInComboBox()
        {

            cmPhoneFormat.DisplayMember = "PhoneFormat";
            cmPhoneFormat.ValueMember = "PhoneFormat";
            cmPhoneFormat.DataSource = new DataView(dtCountry);

            cmPinCode.ValueMember = "PinCode";
            cmPinCode.DisplayMember = "PinCode";
            cmPinCode.DataSource = new DataView(dtCountry);

            cmAddCountryName.DisplayMember = "Name";
            cmAddCountryName.DataSource = new DataView(dtCountry);

            cmUpdateCountry.DisplayMember = "Name";
            cmUpdateCountry.DataSource = new DataView(dtCountry);

           

            FillCountriesInComboBox(cmSearchCountries);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshClientsInfo();

            lbCurrentUsername.Text = clsCurrentUser.UserName;

            if (clsCurrentUser.UserImagePath != "")
                pbCurrentUserImage.ImageLocation = clsCurrentUser.UserImagePath;
            else
                pbCurrentUserImage.Image = Resources.ClientPictureTodelete;

            btnShowClient.Checked = true;
            lbDay.Text = DateTime.Today.ToString("dddd");
            lbGetDate.Text = DateTime.Now.ToString("D");



           dtCountry= clsCountry.GetAllCountries();
            LoadDataInComboBox();

        }
        void FillCountriesInComboBox(Guna2ComboBox cmb)
        {
            cmb.Items.Clear();  

            foreach (DataRow dr in dtCountry.Rows)
            {
                cmb.Items.Add(dr["Name"]);
            }
        }
        private void RefreshClientsInfo()
        {
            _dt= clsClients.GetAllClients();
            _dv = _dt.DefaultView;
            dgvClientsData.DataSource = _dt;
            if (_dt.Rows.Count > 0)
            {
                lbNmofInActiveClient.Text = _dt.Compute("COUNT(ClientStatus)", "ClientStatus='InActive'").ToString();
                lbNumOfMale.Text = _dt.Compute("COUNT(Gender)", "Gender='Male'").ToString();
                lbNumOfFemale.Text = _dt.Compute("COUNT(Gender)", "Gender='Female'").ToString();
                lbNumOfClients .Text = _dt.Compute("COUNT(ID)", null).ToString();
                lbNumOfCountries.Text = _dt.AsEnumerable().Select(row => row.Field<string>("CountryName")).Distinct().Count().ToString();
            }
            
            
            FillClientIDInComboBox(cmSerClientIDToUpd);

        }



        private void ReMoveTheError(object sender, EventArgs e)
        {

            clsErrorProvider.ReMoveTheError(sender, errorProvider1);

        }


        private void tbShowClient_Click(object sender, EventArgs e)
        {
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        
        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(txtSearchByAcountNToShow.Text))
            {
                cmSearchByClientStatus.SelectedIndex = -1;
                cmSearchCountries.SelectedIndex = -1;

                _dv.RowFilter = $"AccountNumber='{txtSearchByAcountNToShow.Text}'";


            }

        }

        private void Refresh(object sender, EventArgs e)
        {
            txtSearchByAcountNToShow.Text =string.Empty;
            cmSearchCountries.SelectedIndex=-1;
            cmSearchByClientStatus.SelectedIndex = -1;
            _dv.RowFilter = "";

        }

       
        private void cmSearchCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if(cmSearchCountries.SelectedIndex != -1)
            {
                cmSearchByClientStatus.SelectedIndex = -1;
                _dv.RowFilter = $"CountryName='{cmSearchCountries.SelectedItem}'";

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("T");

        }

        private void lbDay_Click(object sender, EventArgs e)
        {

        }

        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

     
        private void buttonAddClientCancel(object sender, EventArgs e)
        {
            stFields AddFields = ReturnAddFields();

            MakeFieldsEmpty(AddFields);
            tbControlClients.SelectedIndex = 0;
            btnShowClient.Checked = true;
        }


        private void cmCountries_SelectedIndexChanged(object sender, EventArgs e)
        {

                cmPinCode.SelectedIndex = cmAddCountryName.SelectedIndex;
            cmPhoneFormat.SelectedIndex = cmAddCountryName.SelectedIndex;

            mbAddPhoneNumber.Mask = "(" + cmPinCode.Text + ")" +cmPhoneFormat.Text;

        }



        bool ShowErrorProvider(Control Field,string Message,bool OtherFields=false)
        {

           return clsErrorProvider.ShowErrorProvider(Field,Message,errorProvider1,OtherFields);
        }


        struct stFields
        {
            public Guna2TextBox txtFullName;
            public Guna2TextBox txtEmail;
            public MaskedTextBox MKPhone;
            public Guna2TextBox txtAccountNumber;
            public Guna2TextBox txtAge;
            public Guna2NumericUpDown NmAccountBalance;
            public Guna2ComboBox cmCountry;
            public Guna2ComboBox cmGender;
            public Guna2ComboBox cmClientStatus;
            public Guna2DateTimePicker dtDateRegister;
            
            
        }

        stFields ReturnAddFields()
        {
            stFields AddFields = new stFields();

            AddFields.txtEmail = txtAddEmail;
            AddFields.txtFullName = txtAddFullName;
            AddFields.txtAccountNumber = txtaddAccountNumber;
            AddFields.cmGender = cmAddGender;
            AddFields.cmCountry=cmAddCountryName;
            AddFields.dtDateRegister = dtAddDateRegister;
            AddFields.MKPhone = mbAddPhoneNumber;
            AddFields.txtAge = txtAddage;
            AddFields.NmAccountBalance = NmAddAccountBalance;
            AddFields.cmClientStatus = cmSelectAddUserStatus;

            return AddFields;
        }
        stFields ReturnUpdateFields()
        {
            stFields UpdateFields = new stFields();

           UpdateFields.txtEmail = txtUpdateEmail;
           UpdateFields.txtFullName = txtUpdateName;
           UpdateFields.txtAccountNumber = txtUpdateAccN;
           UpdateFields.cmGender =cmUpdateGender;
           UpdateFields.cmCountry = cmUpdateCountry;
           UpdateFields.dtDateRegister = dtUpdateDate;
           UpdateFields.MKPhone = mbUpdatePhone;
            UpdateFields.txtAge = txtUpdateAge;
           UpdateFields.NmAccountBalance = nmUpdateBalance;
            UpdateFields.cmClientStatus= cmUpdClientStatsu;

            return UpdateFields;
        }



        bool CheckIfAllRequiredFieldsFilled(stFields Fields,bool IsAdd=false)
        {

          if(!ShowErrorProvider(Fields.cmClientStatus, "Select Client Status...") ||
                !ShowErrorProvider(Fields.txtAccountNumber, "Enter Your AccountN...")||
           !ShowErrorProvider(Fields.txtFullName, "Enter Your Name...")||
           !ShowErrorProvider(Fields.MKPhone, "Enter Your Phone...")||
           ! ShowErrorProvider(Fields.cmCountry, "Choose Your Country...")||
           ! ShowErrorProvider(Fields.cmGender, "Choose Your Gender..."))
            {
               return false;
            }


            if ((!int.TryParse(Fields.txtAge.Text, out int age)) || (age > 100 || age < 15))
                return  ShowErrorProvider(Fields.txtAge, "Please Enter a valid age (15-100)...", true);
          
            if (!Fields.MKPhone.MaskCompleted)
                return ShowErrorProvider(Fields.MKPhone, "Complete Your Phone...", true);

            if(IsAdd)
            if (Fields.dtDateRegister.Value.Date != DateTime.Today)
                return ShowErrorProvider(Fields.dtDateRegister, "This Date Must be As Today..", true);
           

            if (Fields.NmAccountBalance.Value < 10)
              return ShowErrorProvider(Fields.NmAccountBalance, "Balance Must be greater then or Equal to 10 ...", true);
          
            
            return true;
        }

        void MakeFieldsEmpty(stFields Fields,bool IsUpdate=false)
        {
           Fields.txtFullName.Text = string.Empty;
            Fields.txtAge.Text= string.Empty;
           Fields.txtEmail.Text= string.Empty;
           Fields.txtAccountNumber.Text= string.Empty;
           Fields.MKPhone.Text= string.Empty;
           Fields.cmCountry.SelectedIndex = -1;
           Fields.cmGender.SelectedIndex = -1;
           Fields.NmAccountBalance.Value = 0;
            Fields.cmClientStatus.SelectedIndex = -1;
            _ImagePath = "";
            pbAddPictureForClient.Image = Resources.user6;


            if (IsUpdate)
            {
                cmSerClientIDToUpd.SelectedIndex = -1;
                txtShowAccInUpdate.Text = "";
                txtShowEmailInUpdate.Text = "";
                txtShowPhoneInUpdate.Text = "";
                lbShowBalanceInUpdate.Text = "0";
                lbShowDateInUpdate.Text = "";
                txtSerAccToUpd.Text = "";
                lbShowIDInUpdate.Text = "-1";
                pbShowClientPictureInUpdate.Image = Resources.user6;
            }



        }
        bool CheckForDuplicateDataInAdd()
        {
           
            if (clsPersons.ISEmailExistsBefore(txtAddEmail.Text))
               return  ShowErrorProvider(txtAddEmail, "This Email is already exists! Try another one .",true);
            else
                ShowErrorProvider(txtAddEmail, "");


            if (clsClients.ISClientExistsByAccountNumber(txtaddAccountNumber.Text))
                return ShowErrorProvider(txtaddAccountNumber, "This Account Number is already exists!Try another one.",true);
            else ShowErrorProvider(txtaddAccountNumber, "");


            return true;
        }

        bool CheckForDuplicateDataInUpdate()
        {
            if(!(_Client.Email==txtUpdateEmail.Text))
            if (clsPersons.ISEmailExistsBefore(txtUpdateEmail.Text))
                return ShowErrorProvider(txtUpdateEmail, "This Email is already exists! Try another one .", true);
            else
                ShowErrorProvider(txtUpdateEmail, "");

            if (!(_Client.AccountNumber == txtUpdateAccN.Text))
                if (clsClients.ISClientExistsByAccountNumber(txtUpdateAccN.Text))
                    return ShowErrorProvider(txtUpdateAccN, "This Account Number is already exists!Try another one.", true);
                else ShowErrorProvider(txtUpdateAccN, "");


            return true;
        }




        void  GetUpdateAndAddFields(stFields Fields)
        {

            _Client.FullName = Fields.txtFullName.Text;
            _Client.Email = Fields.txtEmail.Text;
            _Client.PhoneNumber = Fields.MKPhone.Text;
            _Client.AccountBalance = Fields.NmAccountBalance.Value;



            if (_ImagePath != "")
            {

                _Client.ImagePath = _ImagePath;
            }
          
                _Client.AccountNumber = Fields.txtAccountNumber.Text;
            _Client.Date = Fields.dtDateRegister.Value;
            _Client.Age = Convert.ToInt16(Fields.txtAge.Text);
            _Client.Gender = Fields.cmGender.Text;
            _Client.CountryName = Fields.cmCountry.Text;

            _Client.Clientstatus = Fields.cmClientStatus.Text;


        }
        void Update()
        {

            stFields UpdateField = ReturnUpdateFields();

            if (CheckIfAllRequiredFieldsFilled(UpdateField))
            {
                if (!CheckForDuplicateDataInUpdate())
                    return;

                GetUpdateAndAddFields( UpdateField);

                if (MessageBox.Show("Are you sure you want to Update this Client", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {

                    _Client.Save();
                    MessageBox.Show("Client Updated Successfully.");
                    RefreshClientsInfo();
                    _Client = null;

                }
                    MakeFieldsEmpty(UpdateField, true);
            }

        }
        void AddNewClient()
        {
            stFields AddField = ReturnAddFields();

            if (CheckIfAllRequiredFieldsFilled(AddField,true))
            {
                if (!CheckForDuplicateDataInAdd())
                    return;

                _Client = new clsClients();
                GetUpdateAndAddFields(AddField);

                if (MessageBox.Show("Are you sure you want to Add this Client", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {

                    _Client.Save();
                    MessageBox.Show("Client Added Successfully.");
                    RefreshClientsInfo();
                    _Client = null;


                }

                    MakeFieldsEmpty(AddField);

            }


        }




        private void btnSave_Click(object sender, EventArgs e)
        {
            AddNewClient();


        }

        private void tbAddClient_Click(object sender, EventArgs e)
        {

        }

        private void tbDeleteClient_Click(object sender, EventArgs e)
        {

        }

        private void txtDelAge_TextChanged(object sender, EventArgs e)
        {

        }

        


       

        private void tbUpdateClient_Click(object sender, EventArgs e)
        {
            
        }

        private void guna2Panel15_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmUpdateCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

            cmPinCode.SelectedIndex = cmUpdateCountry.SelectedIndex;
            cmPhoneFormat.SelectedIndex = cmUpdateCountry.SelectedIndex;

            mbUpdatePhone.Mask = "(" + cmPinCode.Text + ")" + cmPhoneFormat.Text;
        }

        private void btnCancelUpdateClient_Click_1(object sender, EventArgs e)
        {
            stFields UpdateFields = ReturnUpdateFields();

            MakeFieldsEmpty(UpdateFields,true);
            tbControlClients.SelectedIndex = 0;
            btnShowClient.Checked = true;
        }


  
        private void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            if(_Client!=null)
            Update();
        }

        private void txtSeAccouNToDel_TextChanged(object sender, EventArgs e)
        {

        }
        void ShowClientDataToUpdate(clsClients client)
        {

            txtUpdateAccN.Text = client.AccountNumber;
            txtUpdateAge.Text = client.Age.ToString();
            txtUpdateEmail.Text = client.Email;
            txtUpdateName.Text = client.FullName;
            nmUpdateBalance.Value = client.AccountBalance;
            mbUpdatePhone.Text = client.PhoneNumber;
            dtUpdateDate.Value = client.Date;
            cmUpdateCountry.Text = client.CountryName;
            cmUpdateGender.Text = client.Gender;
            txtShowAccInUpdate.Text = client.AccountNumber;
            txtShowEmailInUpdate.Text = client.Email;
            txtShowPhoneInUpdate.Text = client.PhoneNumber;
            lbShowBalanceInUpdate.Text =client.AccountBalance.ToString();
            lbShowDateInUpdate.Text = client.Date.ToString();
            lbShowIDInUpdate.Text = client.ID.ToString();

            cmUpdClientStatsu.Text = client.Clientstatus;

           pbShowClientPictureInUpdate.Load(client.ImagePath); 


        }

        private void btnSearchToUpdate_Click(object sender, EventArgs e)
        {
            _Client = clsClients.FindByAccountNumber(txtSerAccToUpd.Text);
            if (_Client == null)
            {
                MessageBox.Show($"This Acount Number ( {txtSerAccToUpd.Text } )  is not Exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSerAccToUpd.Text = "";
            }
            else
                ShowClientDataToUpdate(_Client);

            cmSerClientIDToUpd.SelectedIndex = -1;
        }

        private void cmSerClientIDToUpd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmSerClientIDToUpd.SelectedIndex != -1)
            {
                _Client = clsClients.FindByClientID(Convert.ToInt32(cmSerClientIDToUpd.SelectedItem));
                txtSerAccToUpd.Text = "";
                ShowClientDataToUpdate(_Client);     

            }
        }

        private void txtSerAccToUpd_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void dgvClientsData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void GetClientPicuteInUpdate(object sender, EventArgs e)
        {
           



            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbShowClientPictureInUpdate.Load(openFileDialog1.FileName);
                _ImagePath= openFileDialog1.FileName;
            }
        }

        private void GetClientPicuteInAdd(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbAddPictureForClient.Load(openFileDialog1.FileName);
                _ImagePath = openFileDialog1.FileName;
            }
        }

        private void makeItActiveToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to Activate this Client", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if (clsClients.ActivateClient(Convert.ToInt32(dgvClientsData.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("Client Activated Successfully.");
                    RefreshClientsInfo();

                }

            }
  
        }

        private void mToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to deactivated this Client", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if (clsClients.DeactivateClient(Convert.ToInt32(dgvClientsData.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("Client deactivated Successfully.");
                    RefreshClientsInfo();

                }

            }
        }

      


        private void cmSearchByUserStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
          
            if(cmSearchByClientStatus.SelectedIndex!=-1)
            {
                cmSearchCountries.SelectedIndex = -1;

                _dv.RowFilter = $"ClientStatus='{cmSearchByClientStatus.SelectedItem}'";

            }
        
        }

        private void txtSearchByAcountNToShow_TextChanged(object sender, EventArgs e)
        {

        }

        private void lkRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_Client!=null)
            {
                pbShowClientPictureInUpdate.Image = Resources.ClientPictureTodelete1;
                _Client.ImagePath = "";
                _ImagePath = "";
            }
        }

        private void ReMoveTheError(object sender, MaskInputRejectedEventArgs e)
        {
            
        }
    }
}
