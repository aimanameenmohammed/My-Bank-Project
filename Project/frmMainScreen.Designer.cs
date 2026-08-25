namespace MyProjectBankWithDatabase1
{
    partial class frmMainScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
            this.guna2Panel8 = new Guna.UI2.WinForms.Guna2Panel();
            this.lbCurrentUsername = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lbTime = new System.Windows.Forms.Label();
            this.guna2Panel9 = new Guna.UI2.WinForms.Guna2Panel();
            this.lbGetDate = new System.Windows.Forms.Label();
            this.lbDay = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnManageClients = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnManageUsers = new Guna.UI2.WinForms.Guna2Button();
            this.btnManageTransactions = new Guna.UI2.WinForms.Guna2Button();
            this.btnManageCurrencyExchange = new Guna.UI2.WinForms.Guna2Button();
            this.btnShowLoginRegister = new Guna.UI2.WinForms.Guna2Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnLogout = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pbCurrentUserImage = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.iconPictureBox11 = new FontAwesome.Sharp.IconPictureBox();
            this.guna2Panel8.SuspendLayout();
            this.guna2Panel9.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCurrentUserImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox11)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel8
            // 
            this.guna2Panel8.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel8.BorderColor = System.Drawing.Color.DarkGoldenrod;
            this.guna2Panel8.BorderRadius = 10;
            this.guna2Panel8.BorderThickness = 1;
            this.guna2Panel8.Controls.Add(this.pbCurrentUserImage);
            this.guna2Panel8.Controls.Add(this.lbCurrentUsername);
            this.guna2Panel8.Controls.Add(this.label24);
            this.guna2Panel8.Controls.Add(this.lbTime);
            this.guna2Panel8.Controls.Add(this.guna2Panel9);
            this.guna2Panel8.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.guna2Panel8.Location = new System.Drawing.Point(327, 3);
            this.guna2Panel8.Name = "guna2Panel8";
            this.guna2Panel8.Size = new System.Drawing.Size(910, 87);
            this.guna2Panel8.TabIndex = 19;
            // 
            // lbCurrentUsername
            // 
            this.lbCurrentUsername.AutoSize = true;
            this.lbCurrentUsername.Font = new System.Drawing.Font("Segoe UI Historic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentUsername.ForeColor = System.Drawing.Color.LimeGreen;
            this.lbCurrentUsername.Location = new System.Drawing.Point(251, 59);
            this.lbCurrentUsername.Name = "lbCurrentUsername";
            this.lbCurrentUsername.Size = new System.Drawing.Size(129, 23);
            this.lbCurrentUsername.TabIndex = 93;
            this.lbCurrentUsername.Text = "Aiman Ameen";
            this.lbCurrentUsername.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Segoe UI Historic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(107, 59);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(138, 23);
            this.label24.TabIndex = 92;
            this.label24.Text = "Current User is";
            // 
            // lbTime
            // 
            this.lbTime.AutoSize = true;
            this.lbTime.BackColor = System.Drawing.Color.Transparent;
            this.lbTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTime.ForeColor = System.Drawing.Color.MediumSlateBlue;
            this.lbTime.Location = new System.Drawing.Point(488, 53);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(127, 29);
            this.lbTime.TabIndex = 6;
            this.lbTime.Text = "12:33:33 م";
            this.lbTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // guna2Panel9
            // 
            this.guna2Panel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel9.BorderColor = System.Drawing.Color.Gainsboro;
            this.guna2Panel9.BorderRadius = 20;
            this.guna2Panel9.BorderThickness = 1;
            this.guna2Panel9.Controls.Add(this.iconPictureBox11);
            this.guna2Panel9.Controls.Add(this.lbGetDate);
            this.guna2Panel9.Controls.Add(this.lbDay);
            this.guna2Panel9.FillColor = System.Drawing.Color.Transparent;
            this.guna2Panel9.Location = new System.Drawing.Point(634, 10);
            this.guna2Panel9.Name = "guna2Panel9";
            this.guna2Panel9.Size = new System.Drawing.Size(272, 71);
            this.guna2Panel9.TabIndex = 9;
            // 
            // lbGetDate
            // 
            this.lbGetDate.AutoSize = true;
            this.lbGetDate.BackColor = System.Drawing.Color.Transparent;
            this.lbGetDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGetDate.ForeColor = System.Drawing.Color.DarkGray;
            this.lbGetDate.Location = new System.Drawing.Point(51, 38);
            this.lbGetDate.Name = "lbGetDate";
            this.lbGetDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lbGetDate.Size = new System.Drawing.Size(124, 22);
            this.lbGetDate.TabIndex = 4;
            this.lbGetDate.Text = "2026 May 20";
            this.lbGetDate.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbDay
            // 
            this.lbDay.AutoSize = true;
            this.lbDay.BackColor = System.Drawing.Color.Transparent;
            this.lbDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDay.ForeColor = System.Drawing.Color.Black;
            this.lbDay.Location = new System.Drawing.Point(79, 5);
            this.lbDay.Name = "lbDay";
            this.lbDay.Size = new System.Drawing.Size(55, 29);
            this.lbDay.TabIndex = 3;
            this.lbDay.Text = "الأحد";
            this.lbDay.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderColor = System.Drawing.Color.DarkGoldenrod;
            this.guna2Panel1.BorderRadius = 10;
            this.guna2Panel1.BorderThickness = 1;
            this.guna2Panel1.Controls.Add(this.btnLogout);
            this.guna2Panel1.Controls.Add(this.btnShowLoginRegister);
            this.guna2Panel1.Controls.Add(this.btnManageCurrencyExchange);
            this.guna2Panel1.Controls.Add(this.btnManageTransactions);
            this.guna2Panel1.Controls.Add(this.btnManageUsers);
            this.guna2Panel1.Controls.Add(this.label3);
            this.guna2Panel1.Controls.Add(this.btnManageClients);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.guna2Panel1.Location = new System.Drawing.Point(332, 100);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(905, 353);
            this.guna2Panel1.TabIndex = 21;
            // 
            // btnManageClients
            // 
            this.btnManageClients.BackColor = System.Drawing.Color.Transparent;
            this.btnManageClients.BorderRadius = 10;
            this.btnManageClients.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnManageClients.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnManageClients.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnManageClients.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnManageClients.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.btnManageClients.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnManageClients.ForeColor = System.Drawing.Color.White;
            this.btnManageClients.Location = new System.Drawing.Point(19, 95);
            this.btnManageClients.Name = "btnManageClients";
            this.btnManageClients.Size = new System.Drawing.Size(362, 53);
            this.btnManageClients.TabIndex = 99;
            this.btnManageClients.Tag = "2";
            this.btnManageClients.Text = "Manage Clients";
            this.btnManageClients.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.label3.Location = new System.Drawing.Point(267, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(345, 50);
            this.label3.TabIndex = 100;
            this.label3.Text = "Main Menu Screen";
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.BackColor = System.Drawing.Color.Transparent;
            this.btnManageUsers.BorderRadius = 10;
            this.btnManageUsers.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnManageUsers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnManageUsers.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnManageUsers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnManageUsers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.btnManageUsers.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnManageUsers.ForeColor = System.Drawing.Color.White;
            this.btnManageUsers.Location = new System.Drawing.Point(519, 95);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(362, 53);
            this.btnManageUsers.TabIndex = 101;
            this.btnManageUsers.Tag = "8";
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // btnManageTransactions
            // 
            this.btnManageTransactions.BackColor = System.Drawing.Color.Transparent;
            this.btnManageTransactions.BorderRadius = 10;
            this.btnManageTransactions.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnManageTransactions.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnManageTransactions.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnManageTransactions.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnManageTransactions.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.btnManageTransactions.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageTransactions.ForeColor = System.Drawing.Color.White;
            this.btnManageTransactions.Location = new System.Drawing.Point(19, 194);
            this.btnManageTransactions.Name = "btnManageTransactions";
            this.btnManageTransactions.Size = new System.Drawing.Size(362, 53);
            this.btnManageTransactions.TabIndex = 102;
            this.btnManageTransactions.Tag = "32";
            this.btnManageTransactions.Text = "Manage Transactions";
            this.btnManageTransactions.Click += new System.EventHandler(this.btnManageTransactions_Click);
            // 
            // btnManageCurrencyExchange
            // 
            this.btnManageCurrencyExchange.BackColor = System.Drawing.Color.Transparent;
            this.btnManageCurrencyExchange.BorderRadius = 10;
            this.btnManageCurrencyExchange.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnManageCurrencyExchange.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnManageCurrencyExchange.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnManageCurrencyExchange.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnManageCurrencyExchange.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.btnManageCurrencyExchange.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageCurrencyExchange.ForeColor = System.Drawing.Color.White;
            this.btnManageCurrencyExchange.Location = new System.Drawing.Point(519, 194);
            this.btnManageCurrencyExchange.Name = "btnManageCurrencyExchange";
            this.btnManageCurrencyExchange.Size = new System.Drawing.Size(362, 53);
            this.btnManageCurrencyExchange.TabIndex = 103;
            this.btnManageCurrencyExchange.Tag = "4";
            this.btnManageCurrencyExchange.Text = "Manage Currency Exchanges";
            this.btnManageCurrencyExchange.Click += new System.EventHandler(this.btnManageCurrencyExchange_Click);
            // 
            // btnShowLoginRegister
            // 
            this.btnShowLoginRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnShowLoginRegister.BorderRadius = 10;
            this.btnShowLoginRegister.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowLoginRegister.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowLoginRegister.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowLoginRegister.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowLoginRegister.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.btnShowLoginRegister.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowLoginRegister.ForeColor = System.Drawing.Color.White;
            this.btnShowLoginRegister.Location = new System.Drawing.Point(19, 285);
            this.btnShowLoginRegister.Name = "btnShowLoginRegister";
            this.btnShowLoginRegister.Size = new System.Drawing.Size(362, 53);
            this.btnShowLoginRegister.TabIndex = 104;
            this.btnShowLoginRegister.Tag = "16";
            this.btnShowLoginRegister.Text = "Show Login Register";
            this.btnShowLoginRegister.Click += new System.EventHandler(this.btnShowLoginRegister_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.BorderRadius = 10;
            this.btnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(519, 285);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(362, 53);
            this.btnLogout.TabIndex = 105;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.guna2Button5_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-22, -256);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(348, 918);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // pbCurrentUserImage
            // 
            this.pbCurrentUserImage.Image = global::MyProjectBankWithDatabase1.Properties.Resources.ClientPictureTodelete;
            this.pbCurrentUserImage.ImageRotate = 0F;
            this.pbCurrentUserImage.Location = new System.Drawing.Point(3, 1);
            this.pbCurrentUserImage.Name = "pbCurrentUserImage";
            this.pbCurrentUserImage.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pbCurrentUserImage.Size = new System.Drawing.Size(93, 86);
            this.pbCurrentUserImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCurrentUserImage.TabIndex = 179;
            this.pbCurrentUserImage.TabStop = false;
            // 
            // iconPictureBox11
            // 
            this.iconPictureBox11.BackColor = System.Drawing.Color.Transparent;
            this.iconPictureBox11.ForeColor = System.Drawing.Color.MediumSlateBlue;
            this.iconPictureBox11.IconChar = FontAwesome.Sharp.IconChar.CalendarAlt;
            this.iconPictureBox11.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.iconPictureBox11.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox11.IconSize = 43;
            this.iconPictureBox11.Location = new System.Drawing.Point(202, 12);
            this.iconPictureBox11.Name = "iconPictureBox11";
            this.iconPictureBox11.Size = new System.Drawing.Size(58, 43);
            this.iconPictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.iconPictureBox11.TabIndex = 65;
            this.iconPictureBox11.TabStop = false;
            // 
            // frmMainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1243, 461);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.guna2Panel8);
            this.Name = "frmMainScreen";
            this.Text = "frmMainScreen";
            this.Load += new System.EventHandler(this.frmMainScreen_Load);
            this.guna2Panel8.ResumeLayout(false);
            this.guna2Panel8.PerformLayout();
            this.guna2Panel9.ResumeLayout(false);
            this.guna2Panel9.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCurrentUserImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox11)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel8;
        private System.Windows.Forms.Label lbCurrentUsername;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lbTime;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel9;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox11;
        private System.Windows.Forms.Label lbGetDate;
        private System.Windows.Forms.Label lbDay;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btnManageClients;
        private Guna.UI2.WinForms.Guna2Button btnManageCurrencyExchange;
        private Guna.UI2.WinForms.Guna2Button btnManageTransactions;
        private Guna.UI2.WinForms.Guna2Button btnManageUsers;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2Button btnShowLoginRegister;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbCurrentUserImage;
    }
}