namespace MyProjectBankWithDatabase1
{
    partial class frmLoginRegister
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoginRegister));
            this.dgvLoginRegisterData = new Guna.UI2.WinForms.Guna2DataGridView();
            this.clnID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnAccNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Permission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnPhoneNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guna2Panel8 = new Guna.UI2.WinForms.Guna2Panel();
            this.pbCurrentUserImage = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lbCurrentUsername = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lbTime = new System.Windows.Forms.Label();
            this.guna2Panel9 = new Guna.UI2.WinForms.Guna2Panel();
            this.iconPictureBox11 = new FontAwesome.Sharp.IconPictureBox();
            this.lbGetDate = new System.Windows.Forms.Label();
            this.lbDay = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSearchByUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoginRegisterData)).BeginInit();
            this.guna2Panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCurrentUserImage)).BeginInit();
            this.guna2Panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLoginRegisterData
            // 
            this.dgvLoginRegisterData.AllowUserToAddRows = false;
            this.dgvLoginRegisterData.AllowUserToDeleteRows = false;
            this.dgvLoginRegisterData.AllowUserToOrderColumns = true;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.White;
            this.dgvLoginRegisterData.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvLoginRegisterData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvLoginRegisterData.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLoginRegisterData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvLoginRegisterData.ColumnHeadersHeight = 35;
            this.dgvLoginRegisterData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvLoginRegisterData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnID,
            this.clnAccNumber,
            this.Password,
            this.Permission,
            this.clnPhoneNumber});
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLoginRegisterData.DefaultCellStyle = dataGridViewCellStyle13;
            this.dgvLoginRegisterData.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLoginRegisterData.Location = new System.Drawing.Point(306, 335);
            this.dgvLoginRegisterData.Name = "dgvLoginRegisterData";
            this.dgvLoginRegisterData.ReadOnly = true;
            this.dgvLoginRegisterData.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLoginRegisterData.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgvLoginRegisterData.RowHeadersVisible = false;
            this.dgvLoginRegisterData.RowHeadersWidth = 51;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.CornflowerBlue;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvLoginRegisterData.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvLoginRegisterData.RowTemplate.Height = 30;
            this.dgvLoginRegisterData.Size = new System.Drawing.Size(968, 326);
            this.dgvLoginRegisterData.TabIndex = 1;
            this.dgvLoginRegisterData.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLoginRegisterData.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvLoginRegisterData.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvLoginRegisterData.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLoginRegisterData.ThemeStyle.HeaderStyle.Height = 35;
            this.dgvLoginRegisterData.ThemeStyle.ReadOnly = true;
            this.dgvLoginRegisterData.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvLoginRegisterData.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLoginRegisterData.ThemeStyle.RowsStyle.Height = 30;
            // 
            // clnID
            // 
            this.clnID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.clnID.DataPropertyName = "ID";
            this.clnID.HeaderText = "ID";
            this.clnID.MinimumWidth = 3;
            this.clnID.Name = "clnID";
            this.clnID.ReadOnly = true;
            this.clnID.Width = 50;
            // 
            // clnAccNumber
            // 
            this.clnAccNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.clnAccNumber.DataPropertyName = "UserName";
            this.clnAccNumber.HeaderText = "UserName";
            this.clnAccNumber.MinimumWidth = 6;
            this.clnAccNumber.Name = "clnAccNumber";
            this.clnAccNumber.ReadOnly = true;
            this.clnAccNumber.Width = 250;
            // 
            // Password
            // 
            this.Password.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Password.DataPropertyName = "Password";
            this.Password.HeaderText = "Password";
            this.Password.MinimumWidth = 6;
            this.Password.Name = "Password";
            this.Password.ReadOnly = true;
            this.Password.Width = 200;
            // 
            // Permission
            // 
            this.Permission.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Permission.DataPropertyName = "Permission";
            this.Permission.HeaderText = "Permission";
            this.Permission.MinimumWidth = 6;
            this.Permission.Name = "Permission";
            this.Permission.ReadOnly = true;
            this.Permission.Width = 200;
            // 
            // clnPhoneNumber
            // 
            this.clnPhoneNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.clnPhoneNumber.DataPropertyName = "LoginDateTime";
            this.clnPhoneNumber.HeaderText = "DateTime";
            this.clnPhoneNumber.MinimumWidth = 6;
            this.clnPhoneNumber.Name = "clnPhoneNumber";
            this.clnPhoneNumber.ReadOnly = true;
            this.clnPhoneNumber.Width = 250;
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
            this.guna2Panel8.Location = new System.Drawing.Point(303, 4);
            this.guna2Panel8.Name = "guna2Panel8";
            this.guna2Panel8.Size = new System.Drawing.Size(956, 87);
            this.guna2Panel8.TabIndex = 20;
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
            this.lbTime.Location = new System.Drawing.Point(538, 54);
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
            this.guna2Panel9.Location = new System.Drawing.Point(680, 7);
            this.guna2Panel9.Name = "guna2Panel9";
            this.guna2Panel9.Size = new System.Drawing.Size(272, 71);
            this.guna2Panel9.TabIndex = 9;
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
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Emoji", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.label7.Location = new System.Drawing.Point(308, 139);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(382, 22);
            this.label7.TabIndex = 37;
            this.label7.Text = "View and monitor all system login activities";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Emoji", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(305, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(219, 40);
            this.label8.TabIndex = 36;
            this.label8.Text = "Login Records";
            // 
            // txtSearchByUserName
            // 
            this.txtSearchByUserName.BorderRadius = 5;
            this.txtSearchByUserName.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.txtSearchByUserName.DefaultText = "";
            this.txtSearchByUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchByUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchByUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchByUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchByUserName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchByUserName.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchByUserName.ForeColor = System.Drawing.Color.Black;
            this.txtSearchByUserName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchByUserName.Location = new System.Drawing.Point(305, 279);
            this.txtSearchByUserName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchByUserName.Name = "txtSearchByUserName";
            this.txtSearchByUserName.PlaceholderText = "User Name";
            this.txtSearchByUserName.SelectedText = "";
            this.txtSearchByUserName.Size = new System.Drawing.Size(409, 49);
            this.txtSearchByUserName.TabIndex = 39;
            this.txtSearchByUserName.TextChanged += new System.EventHandler(this.txtSearchByUserName_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.label13.Location = new System.Drawing.Point(303, 249);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(122, 27);
            this.label13.TabIndex = 38;
            this.label13.Text = "Search Text";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-21, -228);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(320, 1073);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 40;
            this.pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmLoginRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1262, 661);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtSearchByUserName);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.guna2Panel8);
            this.Controls.Add(this.dgvLoginRegisterData);
            this.Name = "frmLoginRegister";
            this.Text = "frmLoginRegister";
            this.Load += new System.EventHandler(this.frmLoginRegister_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoginRegisterData)).EndInit();
            this.guna2Panel8.ResumeLayout(false);
            this.guna2Panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCurrentUserImage)).EndInit();
            this.guna2Panel9.ResumeLayout(false);
            this.guna2Panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvLoginRegisterData;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel8;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbCurrentUserImage;
        private System.Windows.Forms.Label lbCurrentUsername;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lbTime;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel9;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox11;
        private System.Windows.Forms.Label lbGetDate;
        private System.Windows.Forms.Label lbDay;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchByUserName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnAccNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn Password;
        private System.Windows.Forms.DataGridViewTextBoxColumn Permission;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnPhoneNumber;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
    }
}