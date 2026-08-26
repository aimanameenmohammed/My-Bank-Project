using BusinessLayer;
using FontAwesome.Sharp;
using Guna.UI2.WinForms;
using MyProjectBankWithDatabase1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProjectBankWithDatabase1
{
    public partial class frmAddCurrency : Form
    {

        int CurrencyID;
        clsCurrencyExchange _Currency;
        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = new enMode();

        public frmAddCurrency()
        {
            InitializeComponent();

            if(clsCurrentUser.Permission==-1)
            {
                Mode = enMode.AddNew;
            }
            else
            {

                MessageBox.Show("You Don't Have Permission To Add New Currency", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

            }

        }

        public frmAddCurrency(int ID)
        {
            InitializeComponent();
            CurrencyID = ID;        
        
           Mode = enMode.Update;


        }
        string _ImagePath = "";


        void LoadData()
        {

            if (Mode == enMode.AddNew)
            {
                _Currency = new clsCurrencyExchange();
                lbTitle.Text = "Add New Currency";
                return;
            }

            lbTitle.Text = "Update Currency ( " + CurrencyID + " )";
            _Currency=clsCurrencyExchange.FindCurrencyExchageByCode(CurrencyID);
            clsCountry Country = clsCountry.Find(_Currency.CountryID);
            txtAddCountryName.Text = Country.CountryName;
            txtaddCurrencyName.Text = _Currency.CurrencyName;
            txtPhoneFormat.Text = Country.PhoneFormat;
            txtPinCode.Text = Country.PinCode;
            txtCurrencyCode.Text = _Currency.CurrencyCode;
            nmAddBuyRate.Value = _Currency.BuyRate;
            nmAddSellRate.Value = _Currency.SellRate;
            pbPreviewImage.ImageLocation=Country.ImagePath;
            _ImagePath = _Currency.ImagePath;


        }


        private void frmAddCurrency_Load(object sender, EventArgs e)
        {

            LoadData();

        }


        bool ShowErrorProvider(Control Field, string Message, bool OtherFields = false)
        {

          return  clsErrorProvider.ShowErrorProvider(Field, Message, errorProvider1, OtherFields);
        }

        private void ReMoveTheError(object sender, EventArgs e)
        {

            clsErrorProvider.ReMoveTheError(sender, errorProvider1);

        }

        bool CheckIfAllRequiredFieldsFilled()
        {

            if (!ShowErrorProvider(txtAddCountryName, "Enter The Country Name...") ||
               !ShowErrorProvider(txtaddCurrencyName, "Enter The Currency Name...") ||
               !ShowErrorProvider(txtCurrencyCode, "Enter The Currency Code..."))
            {
                return false;
            }

            if (nmAddBuyRate.Value == 0)
                return ShowErrorProvider(nmAddBuyRate, "Enter The Buy Rate...", true);

            if (nmAddSellRate.Value == 0)
                return ShowErrorProvider(nmAddSellRate, "Enter The Sell Rate...", true);

            if (_ImagePath == "")
            {
                MessageBox.Show("Please Updload the Flag ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;

        }

        void MakeFieldsEmpty()
        {
            txtAddCountryName.Text = "";
            txtaddCurrencyName.Text = "";
            txtCurrencyCode.Text = "";
            _ImagePath = "";
            pbPreviewImage.Image = null;
            nmAddBuyRate.Value = 0;
            nmAddSellRate.Value = 0;
            lbTitle.Text = "Add New Currency";
        }

        void Save()
        {

            if (!CheckIfAllRequiredFieldsFilled())
                return;

            if (Mode == enMode.AddNew)
                if (clsCurrencyExchange.IsCurrencyExistsByCurrencyName(txtaddCurrencyName.Text))
                {
                    MessageBox.Show("This Currency Is Already Exists ", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


            if (MessageBox.Show("Are you sure you want to Do this Operation", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {


                clsCountry country;

                if (!clsCountry.ISCountryExists(txtAddCountryName.Text))
                {
                     country = new clsCountry();
                    country.CountryName = txtAddCountryName.Text;
                    country.ImagePath = _ImagePath;
                    country.PhoneFormat = txtPhoneFormat.Text;
                    country.PinCode = txtPinCode.Text;

                    if (!country.Save())
                    {
                        MessageBox.Show("There is Error in Add CountryName ", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    }


                }
                else
                {
                    country = clsCountry.Find(_Currency.ID);
                }


                _Currency.CountryID = country.ID;
                _Currency.CurrencyCode = txtCurrencyCode.Text;
                _Currency.CurrencyName = txtaddCurrencyName.Text;
                _Currency.SellRate = Convert.ToDecimal(nmAddSellRate.Value);
                _Currency.BuyRate = Convert.ToDecimal(nmAddBuyRate.Value);
                _Currency.ImagePath = _ImagePath;


                if (_Currency.Save())
                {
                    MessageBox.Show("Operation Done Successfully.", "Seccess");

                }
                else
                    MessageBox.Show("Failed Operation.", "Failure");

                MakeFieldsEmpty();

            }
        }





        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            MakeFieldsEmpty();
            this.Close();

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
          
        }

        private void iconUploadFlag_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {

                pbPreviewImage.Load(openFileDialog1.FileName);
                _ImagePath = openFileDialog1.FileName;


            }
        }
    }
}
