using BusinessLayer;
using Guna.UI2.WinForms;
using MyProjectBankWithDatabase1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProjectBankWithDatabase1
{
    public partial class frmTransactions : Form
    {
        public frmTransactions()
        {
            InitializeComponent();
        }



        DataTable _dtTransactions;
        DataTable _dtTransferLogs;
        DataView _dvTransactions;
        DataView _dvTransferLogs;

        clsClients TransactionOperations;
        clsClients SenderClient;
        clsClients ReceiveClient;


        private void frmTransactions_Load(object sender, EventArgs e)
        {
            RefreshTransactionsData();
            RefreshTransferLogsData();



            lbCurrentUserName.Text = clsCurrentUser.UserName;

            if (clsCurrentUser.UserImagePath != "")
                pbCurrentUserImage.ImageLocation = clsCurrentUser.UserImagePath;
            else
                pbCurrentUserImage.Image = Resources.ClientPictureTodelete;


            lbDay.Text = DateTime.Today.ToString("ddd");
            lbGetDate.Text = DateTime.Now.ToString("d");


        }


        void RefreshTransactionsData()
        {
            _dtTransactions = clsTransactions.GetAllTransactiosData();
            _dvTransactions = _dtTransactions.DefaultView;


            dgvShowTransactionsData.DataSource = _dtTransactions;

            if (_dtTransactions.Rows.Count > 0)
            {

                lbTotalDeposite.Text = _dtTransactions.Compute("COUNT(TransactionType)", "TransactionType='Deposite'").ToString();
                lbTotalWithdraws.Text = _dtTransactions.Compute("COUNT(TransactionType)", "TransactionType='Withdraw'").ToString();
                lbTotalTransation.Text = _dtTransactions.Compute("COUNT(TransactionID)", null).ToString();
                lbTodayTransactions.Text = _dtTransactions.AsEnumerable().Count(r => r.Field<DateTime>("Date").Date == DateTime.Today).ToString();




            }


        }

        

        void RefreshTransferLogsData()
        {

            _dtTransferLogs = clsTransferLogs.GetAllTransferLogsData();
            _dvTransferLogs = _dtTransferLogs.DefaultView;

            if(_dtTransferLogs.Rows.Count > 0)
            {
                lbTotalTransfers.Text = _dtTransferLogs.Compute("COUNT(ID)", null).ToString();

            }

            dgvShowTransfersData.DataSource = _dtTransferLogs;


        }

        private void guna2Panel8_Paint(object sender, PaintEventArgs e)
        {

        }



        void MakeFieldsTransactionsEmpty()
        {
            lbShowClientIDForTransactions.Text = "";
            lbShowClientAccNmForTransactions.Text = "";
            lbShowClientBalanceForTransactions.Text = "";
            lbShowClientNamForTransactions.Text = "";
            txtSearchClientAccNmForTransactions.Text = "";
            txtEnterAmountToTransactions.Text = "";
            btnDeposite.Enabled = false;
            btnWithdraw.Enabled = false;
            TransactionOperations = null;
            btnCancelTransaction.Enabled = false;   
            pbShowClientPictureInTransactios.Image = Resources.ClientPictureTodelete;

        }



        


        void SearchForClientAccNmToTransaction()
        {


            if(txtSearchClientAccNmForTransactions.Text!="")
            {

                TransactionOperations= clsClients.FindByAccountNumber(txtSearchClientAccNmForTransactions.Text);
                if (TransactionOperations != null)
                {
                    if (TransactionOperations.Clientstatus != "InActive")
                    {

                        btnDeposite.Enabled = true;
                        btnWithdraw.Enabled = true;
                        btnCancelTransaction.Enabled = true;

                        lbShowClientIDForTransactions.Text = TransactionOperations.ID.ToString();
                        lbShowClientBalanceForTransactions.Text=TransactionOperations.AccountBalance.ToString();
                        lbShowClientAccNmForTransactions.Text = TransactionOperations.AccountNumber;
                        lbShowClientNamForTransactions.Text = TransactionOperations.FullName;

                        if (TransactionOperations.ImagePath != "")
                            pbShowClientPictureInTransactios.ImageLocation = TransactionOperations.ImagePath;
                        else
                            pbShowClientPictureInTransactios.Image = Resources.ClientPictureTodelete;

                    }
                    else
                    {
                        MessageBox.Show($"You cannot do any operation on this Client becouse it's InActive ! ", " Exception");
                        MakeFieldsTransactionsEmpty();

                    }

                }
                else
                {
                    MessageBox.Show($"Client with Account Number {txtSearchClientAccNmForTransactions.Text} Not fountd! "," Error");
                    MakeFieldsTransactionsEmpty();

                }

            }



        }

        void SearchForsenderClientToTransfer()
        {


            if (txtSearchSenderClientAccNm.Text != "")
            {
                if (txtSearchReceiveClientAccNm.Text == txtSearchSenderClientAccNm.Text)
                {
                    MessageBox.Show($"You have searched the same Account Number in Receive ", " Exception");
                    MakeFeildsSenderClientEmpty();
                    return;
                }

                SenderClient= clsClients.FindByAccountNumber(txtSearchSenderClientAccNm.Text);
                if (SenderClient != null)
                {
                    if (SenderClient.Clientstatus != "InActive")
                    {

                        if (txtSearchReceiveClientAccNm.Text != "")
                        {
                            btnCancelTransfer.Enabled = true;
                            btnTransfer.Enabled = true;
                        }
                        lbShowSenderClienAccNm.Text = SenderClient.AccountNumber;
                        lbShowSenderClientBalance.Text = SenderClient.AccountBalance.ToString();
                        lbShowSenderClientName.Text = SenderClient.FullName;

                        if (SenderClient.ImagePath != "")
                            pbShowSenderClientPicture.ImageLocation = SenderClient.ImagePath;
                        else
                            pbShowSenderClientPicture.Image = Resources.ClientPictureTodelete;
                    }
                    else
                    {
                        MessageBox.Show($"You cannot do any operation on this Client becouse it's InActive ! ", " Exception");
                        MakeFeildsSenderClientEmpty();

                    }

                }
                else
                {
                    MessageBox.Show($"Client with Account Number {txtSearchSenderClientAccNm.Text} Not fountd! ", " Error");
                    MakeFeildsSenderClientEmpty();

                }

            }


        }



        void SearchForReceiveClientToTransfer()
        {


            if (txtSearchReceiveClientAccNm.Text != "")
            {

                if(txtSearchReceiveClientAccNm.Text==txtSearchSenderClientAccNm.Text)
                {
                    MessageBox.Show($"You have searched the same Account Number in Sender  ", " Exception");
                    MakeFeildsReceiveClientEmpty();

                    return;
                }

               ReceiveClient= clsClients.FindByAccountNumber(txtSearchReceiveClientAccNm.Text);
                if (ReceiveClient != null)
                {
                    if (ReceiveClient.Clientstatus != "InActive")
                    {

                        if (txtSearchSenderClientAccNm.Text != "")
                        {
                            btnTransfer.Enabled = true;
                            btnCancelTransfer.Enabled = true;
                        }
                        lbShowReceiveClienAccNm.Text = ReceiveClient.AccountNumber;
                        lbShowReceiveClientBalance.Text = ReceiveClient.AccountBalance.ToString();
                        lbShowReceiveClientName.Text = ReceiveClient.FullName;

                        if (ReceiveClient.ImagePath != "")
                            pbShowReceiveClientPicture.ImageLocation = ReceiveClient.ImagePath;
                        else
                            pbShowReceiveClientPicture.Image = Resources.ClientPictureTodelete;


                    }
                    else
                    {
                        MessageBox.Show($"You cannot do any operation on this Client becouse it's InActive ! ", " Exception");
                        MakeFeildsReceiveClientEmpty();

                    }

                }
                else
                {
                    MessageBox.Show($"Client with Account Number {txtSearchReceiveClientAccNm.Text} Not fountd! ", " Error");
                    MakeFeildsReceiveClientEmpty();

                }

            }


        }





        private void btnSearchForTransactions_Click(object sender, EventArgs e)
        {
            SearchForClientAccNmToTransaction();
        }

        void MakeFeildsSenderClientEmpty()
        {
            lbShowSenderClienAccNm.Text = "";
            lbShowSenderClientBalance.Text = "";
            lbShowSenderClientName.Text = "";
            txtSearchSenderClientAccNm.Text = "";
            btnTransfer.Enabled = false;
            SenderClient=null;
            btnCancelTransfer.Enabled = false;



            pbShowSenderClientPicture.Image = Resources.ClientPictureTodelete;


        }

        void MakeFeildsReceiveClientEmpty()
        {
            lbShowReceiveClienAccNm.Text = "";
            lbShowReceiveClientBalance.Text = "";
            lbShowReceiveClientName.Text = "";
            txtSearchReceiveClientAccNm.Text = "";
            btnTransfer.Enabled=false;
            ReceiveClient = null;
            btnCancelTransfer.Enabled = false;

            pbShowReceiveClientPicture.Image = Resources.ClientPictureTodelete;


        }

        private void icnSearchForSenderClientAccNM_Click(object sender, EventArgs e)
        {
            SearchForsenderClientToTransfer();
        }

        void Transfer()
        {
            if (txtGetTransferAmount.Text != "" && int.TryParse(txtGetTransferAmount.Text, out int amount))
            {
                if (MessageBox.Show("Are you sure you want to Transfer this amount? ", "Confirm Transfer", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {


                    if (SenderClient.Transfer(amount,ReceiveClient, clsCurrentUser.UserID))
                    {

                        MessageBox.Show($"Transfer completed Successfully", " Success");
                        MakeFeildsReceiveClientEmpty();
                        MakeFeildsSenderClientEmpty();

                        RefreshTransactionsData();
                        RefreshTransferLogsData();
                        txtGetTransferAmount.Text = "";


                    }
                    else
                    {
                        MessageBox.Show($"Field Transfer", " Error");

                    }



                }
            }
            else
            {
                ShowErrorProvider(txtGetTransferAmount, "Please enter a valid numeric amount.");

            }
        }


        private void btnTransfer_Click(object sender, EventArgs e)
        {


            Transfer();

        }

        private void icnSearchForReceiveClientAccNM_Click(object sender, EventArgs e)
        {
            SearchForReceiveClientToTransfer();

        }

        private void lbShowSenderClientBalance_Click(object sender, EventArgs e)
        {

        }


        void Deposite()
        {
            if (txtEnterAmountToTransactions.Text != "" && int.TryParse(txtEnterAmountToTransactions.Text, out int amount))
            {
                if (MessageBox.Show("Are you sure you want to Deposite this amount? ", "Confirm Deposite", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {


                    
                    
                    
                    if (TransactionOperations.Deposite(amount,clsCurrentUser.UserID))
                    {

                        MessageBox.Show($"Deposite completed Successfully", " Success");
                        MakeFieldsTransactionsEmpty();

                        RefreshTransactionsData();


                    }
                    else
                    {
                        MessageBox.Show($"Field Deposite", " Error");

                    }



                }
            }
            else
            {
                ShowErrorProvider(txtEnterAmountToTransactions, "Please enter a valid numeric amount.");

            }
        }
        private void ReMoveTheError(object sender, EventArgs e)
        {


            if (sender is Guna2TextBox txt)
            {
                ShowErrorProvider(txt, "");
            }



        }

        void ShowErrorProvider(Control ct,string Message)
        {

            
            errorProvider1.SetError(ct, Message);
            ct.Focus();


        }



        void Withdraw()
        {
            if (txtEnterAmountToTransactions.Text != "" && int.TryParse(txtEnterAmountToTransactions.Text, out int amount))
            {
                if(TransactionOperations.AccountBalance<amount)
                {
                    MessageBox.Show($"Insufficient Balance", " Exception");
                    return;
                }

                if (MessageBox.Show("Are you sure you want to withdraw this amount? ", "Confirm withdraw", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {


                    if (TransactionOperations.Withdraw(amount, clsCurrentUser.UserID))
                    {

                        MessageBox.Show($"withdraw completed Successfully", " Success");
                        MakeFieldsTransactionsEmpty();


                        RefreshTransactionsData();


                    }
                    else
                    {
                        MessageBox.Show($"Field Withdraw", " Error");

                    }



                }
            }

            else
            {
                ShowErrorProvider(txtEnterAmountToTransactions, "Please enter a valid numeric amount.");
            }
        }






        private void btnDeposite_Click(object sender, EventArgs e)
        { 
            Deposite();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            Withdraw();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("T");
        }

        private void txtSearchSenderClientAccNm_TextChanged(object sender, EventArgs e)
        {
            if(txtSearchSenderClientAccNm.Text=="")
            {
                MakeFeildsSenderClientEmpty();
            }
        }

        private void txtSearchReceiveClientAccNm_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchReceiveClientAccNm.Text == "")
            {
                MakeFeildsReceiveClientEmpty();
            }
        }

        private void txtSearchClientAccNmForTransactions_TextChanged(object sender, EventArgs e)
        {
            if(txtSearchClientAccNmForTransactions.Text=="")
            MakeFieldsTransactionsEmpty();

        }

        private void btnCancelTransaction_Click(object sender, EventArgs e)
        {
            MakeFieldsTransactionsEmpty();
        }

        private void btnCancelTransfer_Click(object sender, EventArgs e)
        {
            MakeFeildsReceiveClientEmpty();
            MakeFeildsSenderClientEmpty();

        }
    }
}
