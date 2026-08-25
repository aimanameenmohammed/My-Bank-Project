using BusinessLayer;
using Guna.UI2.WinForms;
using MyProjectBankWithDatabase1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProjectBankWithDatabase1
{
    public partial class frmCurrencyExchanges : Form
    {
        public frmCurrencyExchanges()
        {
            InitializeComponent();
        }
        string searchingInColumnOnCurrenciesList="Code";
        string searchingInColumnOnCurrencyExchange="FromCurrency";

        DataTable _dtCurrenciesList;
        DataView _dvCurrenciesList;

        DataTable _dtCurrencyExchange;
        DataView _dvCurrencyExchange;

        private void frmCurrencyExchanges_Load(object sender, EventArgs e)
        {

            lbCurrentUserName.Text = clsCurrentUser.UserName;

            if (clsCurrentUser.UserImagePath != "")
                pbCurrentUserImage.ImageLocation = clsCurrentUser.UserImagePath;
            else
                pbCurrentUserImage.Image = Resources.ClientPictureTodelete;


            lbDay.Text = DateTime.Today.ToString("ddd");
            lbGetDate.Text = DateTime.Now.ToString("d");

            RefreshCurrenciesList();
            RefreshCurrencyExchanges();
        }


        void RefreshCurrencyExchanges()
        {
            _dtCurrencyExchange = clsCurrencyExchangeHistories.GetAllCurrencyExchangeHistories();
            dgvShowCurrencyExchanges.DataSource = _dtCurrencyExchange;
            _dvCurrencyExchange = _dtCurrencyExchange.DefaultView;


            if(_dtCurrencyExchange.Rows.Count>0)
            {
                lbTodayExchange.Text = _dtCurrencyExchange.AsEnumerable().Count(r => r.Field<DateTime>("DateTime").Date == DateTime.Today).ToString();
                lbTotalExchangeCurrency.Text = _dtCurrencyExchange.Compute("Count(ID)", null).ToString();
                lbTotalRateUsed.Text = _dtCurrencyExchange.Compute("SUM(RateUsed)", null).ToString();
            }


        }



        void ShowImagesIndgv()
        {

            _dtCurrenciesList.Columns.Add("CountryFlag", typeof(Image));

            foreach (DataRow row in _dtCurrenciesList.Rows)
            {
                if (row["ImagePath"] != DBNull.Value)
                {
                    string imagePath = row["ImagePath"].ToString();

                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        string fullImagePath = Path.Combine(
                            Application.StartupPath,
                            imagePath
                        );

                        if (File.Exists(fullImagePath))
                        {
                            try
                            {
                                row["CountryFlag"] = Image.FromFile(fullImagePath);
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                    }
                }
            }
                  
        }

        void RefreshCurrenciesList()
        {
            _dtCurrenciesList = clsCurrencyExchange.GetAllCurrencyData();
            ShowImagesIndgv();
            _dvCurrenciesList = _dtCurrenciesList.DefaultView;
            dgvShowCurrenciesList.DataSource = _dvCurrenciesList;
            dgvShowCurrenciesList.Columns["ImagePath"].Visible = false;

            if (_dtCurrenciesList.Rows.Count > 0)
            {

                lbTotalCurrencies.Text = _dtCurrenciesList.Compute("COUNT(ID)", null).ToString();
                lbHighestSellRate.Text = _dtCurrenciesList.Compute("Max(SellRate)", null).ToString();
                lbLowestSellRate.Text = _dtCurrenciesList.Compute("MIN(SellRate)", null).ToString();


            }


            cmSelectFromCurrecy.DataSource = new DataView(_dtCurrenciesList);
            cmSelectFromCurrecy.DisplayMember = "Code";

            cmSelectToCurrecy.DataSource = new DataView(_dtCurrenciesList);
            cmSelectToCurrecy.DisplayMember = "Code";

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void cmSelectTypeOfSearching_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmSelectTypeOfSearchingonCurrenciesList.SelectedIndex == 0)
            {

                searchingInColumnOnCurrenciesList = "Code";

            }
            else
                searchingInColumnOnCurrenciesList = "CurrencyName";

        txtFilteringdgvByCodeOrByName.PlaceholderText = cmSelectTypeOfSearchingonCurrenciesList.SelectedItem.ToString();

        }

        private void txtFilteringdgvByCodeOrByName_TextChanged(object sender, EventArgs e)
        {
            _dvCurrenciesList.RowFilter = $"{searchingInColumnOnCurrenciesList} like'{txtFilteringdgvByCodeOrByName.Text}%'";


        }

        private void dgvShowCurrencyExchange_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }
        bool ShowErrorProvider(Control Field, string Message)
        {

        
                errorProvider1.SetError(Field, Message);
                Field.Focus();
                return false;

            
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

            if (sender is Guna2NumericUpDown MB)
            {
                ShowErrorProvider(MB, "");
            }

        }
        void CurrencyExchange()
        {

            if (cmSelectFromCurrecy.Text == cmSelectToCurrecy.Text)
            {
                ShowErrorProvider(cmSelectToCurrecy, "You Selected The Same Currency...");
                return;
            }
            if (nmFromAmount.Value!=0)
            {


                decimal RateUsed=0;
                decimal ToAmount=0;
               if(clsCurrencyExchange.Exchange(cmSelectFromCurrecy.Text, cmSelectToCurrecy.Text, nmFromAmount.Value,clsCurrentUser.UserID, ref ToAmount, ref RateUsed))
                {

                    txtShowRateUsed.Text=RateUsed.ToString("N4");
                    txtShowToAmount.Text=ToAmount.ToString("N4");
                    RefreshCurrencyExchanges();
                }
            else
                {
                    MessageBox.Show("There is Error ","Exception",MessageBoxButtons.OK, MessageBoxIcon.Error);  
                }


            }
            else
            {
                ShowErrorProvider(nmFromAmount, "Enter The Amount...");
            }


        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            CurrencyExchange();
        }

        private void btnCancelExchange_Click(object sender, EventArgs e)
        {
            txtShowRateUsed.Text = "";
            txtShowToAmount.Text = "";
            nmFromAmount.Value = 0;
            cmSelectFromCurrecy.SelectedIndex = -1;
            cmSelectToCurrecy.SelectedIndex = -1;

        }

        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmSelectTypeOfSearchingonCurrencyExchange.SelectedIndex == 0)
            {

                searchingInColumnOnCurrencyExchange = "FromCurrency";

            }
            else
                searchingInColumnOnCurrencyExchange = "ToCurrency";

            txtFilteringONCurrencyExchange.PlaceholderText = cmSelectTypeOfSearchingonCurrencyExchange.SelectedItem.ToString();
        }

        private void txtFilteringONCurrencyExchange_TextChanged(object sender, EventArgs e)
        {
            _dvCurrencyExchange.RowFilter = $"{searchingInColumnOnCurrencyExchange} like'{txtFilteringONCurrencyExchange.Text}%'";

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("T");
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddCurrency(-1);
            frm.ShowDialog();
            RefreshCurrenciesList();

        }

        private void kToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dgvShowCurrenciesList.CurrentRow.Cells[0].Value);

            Form frm = new frmAddCurrency(ID);
            frm.ShowDialog();
            RefreshCurrenciesList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you user ,You want to delete this Currency : " + dgvShowCurrenciesList.CurrentRow.Cells[0].Value, "confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {


                if (clsCurrencyExchange.DeleteByID((int)dgvShowCurrenciesList.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Currency Deleted Successfully");
                    RefreshCurrenciesList();
                }
                else
                    MessageBox.Show("Currency Is Not Deleted ");



            }






        }
    }
}
