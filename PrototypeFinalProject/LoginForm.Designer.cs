namespace PrototypeFinalProject
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.tbControlLogin_Login = new System.Windows.Forms.TabControl();
            this.Setup = new System.Windows.Forms.TabPage();
            this.btnSetup_Setup = new System.Windows.Forms.Button();
            this.shwPassword_Setup = new System.Windows.Forms.CheckBox();
            this.txtPassword_Setup = new System.Windows.Forms.TextBox();
            this.txtUsername_Setup = new System.Windows.Forms.TextBox();
            this.txtDatabase_Setup = new System.Windows.Forms.TextBox();
            this.roundPanel5 = new PrototypeFinalProject.RoundPanel();
            this.roundPanel4 = new PrototypeFinalProject.RoundPanel();
            this.roundPanel3 = new PrototypeFinalProject.RoundPanel();
            this.roundPanel2 = new PrototypeFinalProject.RoundPanel();
            this.txtServer_Setup = new System.Windows.Forms.TextBox();
            this.roundPanel1 = new PrototypeFinalProject.RoundPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Login = new System.Windows.Forms.TabPage();
            this.btnLogin_Login = new System.Windows.Forms.Button();
            this.shwPassword_Login = new System.Windows.Forms.CheckBox();
            this.txtPassword_LoginForm = new System.Windows.Forms.TextBox();
            this.txtUsername_LoginForm = new System.Windows.Forms.TextBox();
            this.roundPanel7 = new PrototypeFinalProject.RoundPanel();
            this.roundPanel6 = new PrototypeFinalProject.RoundPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.settingsImageList = new System.Windows.Forms.ImageList(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pnlTop.SuspendLayout();
            this.tbControlLogin_Login.SuspendLayout();
            this.Setup.SuspendLayout();
            this.panel2.SuspendLayout();
            this.Login.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnMinimize);
            this.pnlTop.Controls.Add(this.btnExit);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(5);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(600, 30);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlTop_Paint);
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlTop_MouseDown);
            this.pnlTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PnlTop_MouseMove);
            // 
            // btnMinimize
            // 
            this.btnMinimize.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnMinimize.BackgroundImage")));
            this.btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Location = new System.Drawing.Point(518, 0);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(5);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(41, 30);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.BtnMinimize_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExit.BackgroundImage")));
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(559, 0);
            this.btnExit.Margin = new System.Windows.Forms.Padding(5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(41, 30);
            this.btnExit.TabIndex = 2;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // tbControlLogin_Login
            // 
            this.tbControlLogin_Login.Controls.Add(this.Setup);
            this.tbControlLogin_Login.Controls.Add(this.Login);
            this.tbControlLogin_Login.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbControlLogin_Login.ImageList = this.settingsImageList;
            this.tbControlLogin_Login.Location = new System.Drawing.Point(0, 30);
            this.tbControlLogin_Login.Name = "tbControlLogin_Login";
            this.tbControlLogin_Login.SelectedIndex = 0;
            this.tbControlLogin_Login.Size = new System.Drawing.Size(600, 350);
            this.tbControlLogin_Login.TabIndex = 2;
            // 
            // Setup
            // 
            this.Setup.BackColor = System.Drawing.Color.White;
            this.Setup.Controls.Add(this.btnSetup_Setup);
            this.Setup.Controls.Add(this.shwPassword_Setup);
            this.Setup.Controls.Add(this.txtPassword_Setup);
            this.Setup.Controls.Add(this.txtUsername_Setup);
            this.Setup.Controls.Add(this.txtDatabase_Setup);
            this.Setup.Controls.Add(this.roundPanel5);
            this.Setup.Controls.Add(this.roundPanel4);
            this.Setup.Controls.Add(this.roundPanel3);
            this.Setup.Controls.Add(this.roundPanel2);
            this.Setup.Controls.Add(this.txtServer_Setup);
            this.Setup.Controls.Add(this.roundPanel1);
            this.Setup.Controls.Add(this.panel2);
            this.Setup.Controls.Add(this.label1);
            this.Setup.Location = new System.Drawing.Point(4, 25);
            this.Setup.Name = "Setup";
            this.Setup.Padding = new System.Windows.Forms.Padding(3);
            this.Setup.Size = new System.Drawing.Size(592, 321);
            this.Setup.TabIndex = 0;
            this.Setup.Text = "Setup";
            // 
            // btnSetup_Setup
            // 
            this.btnSetup_Setup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnSetup_Setup.FlatAppearance.BorderSize = 0;
            this.btnSetup_Setup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetup_Setup.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetup_Setup.ForeColor = System.Drawing.Color.White;
            this.btnSetup_Setup.Location = new System.Drawing.Point(23, 265);
            this.btnSetup_Setup.Name = "btnSetup_Setup";
            this.btnSetup_Setup.Size = new System.Drawing.Size(240, 30);
            this.btnSetup_Setup.TabIndex = 30;
            this.btnSetup_Setup.Text = "Setup";
            this.btnSetup_Setup.UseVisualStyleBackColor = false;
            // 
            // shwPassword_Setup
            // 
            this.shwPassword_Setup.AutoSize = true;
            this.shwPassword_Setup.Location = new System.Drawing.Point(33, 225);
            this.shwPassword_Setup.Name = "shwPassword_Setup";
            this.shwPassword_Setup.Size = new System.Drawing.Size(110, 20);
            this.shwPassword_Setup.TabIndex = 29;
            this.shwPassword_Setup.Text = "Show Password";
            this.shwPassword_Setup.UseVisualStyleBackColor = true;
            // 
            // txtPassword_Setup
            // 
            this.txtPassword_Setup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword_Setup.Location = new System.Drawing.Point(33, 194);
            this.txtPassword_Setup.Multiline = true;
            this.txtPassword_Setup.Name = "txtPassword_Setup";
            this.txtPassword_Setup.Size = new System.Drawing.Size(220, 20);
            this.txtPassword_Setup.TabIndex = 28;
            this.txtPassword_Setup.Text = "Enter your password";
            // 
            // txtUsername_Setup
            // 
            this.txtUsername_Setup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername_Setup.Location = new System.Drawing.Point(33, 154);
            this.txtUsername_Setup.Multiline = true;
            this.txtUsername_Setup.Name = "txtUsername_Setup";
            this.txtUsername_Setup.Size = new System.Drawing.Size(220, 20);
            this.txtUsername_Setup.TabIndex = 27;
            this.txtUsername_Setup.Text = "Enter your username";
            // 
            // txtDatabase_Setup
            // 
            this.txtDatabase_Setup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDatabase_Setup.Location = new System.Drawing.Point(33, 115);
            this.txtDatabase_Setup.Multiline = true;
            this.txtDatabase_Setup.Name = "txtDatabase_Setup";
            this.txtDatabase_Setup.Size = new System.Drawing.Size(220, 20);
            this.txtDatabase_Setup.TabIndex = 26;
            this.txtDatabase_Setup.Text = "Enter your database";
            // 
            // roundPanel5
            // 
            this.roundPanel5.BackColor = System.Drawing.Color.White;
            this.roundPanel5.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel5.BorderWidth = 1;
            this.roundPanel5.CornerRadius = 5;
            this.roundPanel5.Location = new System.Drawing.Point(23, 185);
            this.roundPanel5.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.roundPanel5.Name = "roundPanel5";
            this.roundPanel5.Size = new System.Drawing.Size(240, 34);
            this.roundPanel5.TabIndex = 25;
            // 
            // roundPanel4
            // 
            this.roundPanel4.BackColor = System.Drawing.Color.White;
            this.roundPanel4.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel4.BorderWidth = 1;
            this.roundPanel4.CornerRadius = 5;
            this.roundPanel4.Location = new System.Drawing.Point(23, 145);
            this.roundPanel4.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.roundPanel4.Name = "roundPanel4";
            this.roundPanel4.Size = new System.Drawing.Size(240, 34);
            this.roundPanel4.TabIndex = 24;
            // 
            // roundPanel3
            // 
            this.roundPanel3.BackColor = System.Drawing.Color.White;
            this.roundPanel3.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel3.BorderWidth = 1;
            this.roundPanel3.CornerRadius = 5;
            this.roundPanel3.Location = new System.Drawing.Point(156, 139);
            this.roundPanel3.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.roundPanel3.Name = "roundPanel3";
            this.roundPanel3.Size = new System.Drawing.Size(0, 0);
            this.roundPanel3.TabIndex = 23;
            // 
            // roundPanel2
            // 
            this.roundPanel2.BackColor = System.Drawing.Color.White;
            this.roundPanel2.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel2.BorderWidth = 1;
            this.roundPanel2.CornerRadius = 5;
            this.roundPanel2.Location = new System.Drawing.Point(23, 106);
            this.roundPanel2.Margin = new System.Windows.Forms.Padding(7);
            this.roundPanel2.Name = "roundPanel2";
            this.roundPanel2.Size = new System.Drawing.Size(240, 34);
            this.roundPanel2.TabIndex = 22;
            // 
            // txtServer_Setup
            // 
            this.txtServer_Setup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtServer_Setup.Location = new System.Drawing.Point(33, 74);
            this.txtServer_Setup.Multiline = true;
            this.txtServer_Setup.Name = "txtServer_Setup";
            this.txtServer_Setup.Size = new System.Drawing.Size(220, 20);
            this.txtServer_Setup.TabIndex = 21;
            this.txtServer_Setup.Text = "Enter your server";
            // 
            // roundPanel1
            // 
            this.roundPanel1.BackColor = System.Drawing.Color.White;
            this.roundPanel1.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel1.BorderWidth = 1;
            this.roundPanel1.CornerRadius = 5;
            this.roundPanel1.Location = new System.Drawing.Point(23, 65);
            this.roundPanel1.Margin = new System.Windows.Forms.Padding(6);
            this.roundPanel1.Name = "roundPanel1";
            this.roundPanel1.Size = new System.Drawing.Size(240, 34);
            this.roundPanel1.TabIndex = 18;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(289, 3);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(300, 315);
            this.panel2.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(103, 288);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Company Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(19, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 23);
            this.label1.TabIndex = 16;
            this.label1.Text = "Setup";
            // 
            // Login
            // 
            this.Login.BackColor = System.Drawing.Color.White;
            this.Login.Controls.Add(this.btnLogin_Login);
            this.Login.Controls.Add(this.shwPassword_Login);
            this.Login.Controls.Add(this.txtPassword_LoginForm);
            this.Login.Controls.Add(this.txtUsername_LoginForm);
            this.Login.Controls.Add(this.roundPanel7);
            this.Login.Controls.Add(this.roundPanel6);
            this.Login.Controls.Add(this.label6);
            this.Login.Controls.Add(this.panel1);
            this.Login.Location = new System.Drawing.Point(4, 25);
            this.Login.Name = "Login";
            this.Login.Padding = new System.Windows.Forms.Padding(3);
            this.Login.Size = new System.Drawing.Size(592, 321);
            this.Login.TabIndex = 1;
            this.Login.Text = "Login";
            // 
            // btnLogin_Login
            // 
            this.btnLogin_Login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnLogin_Login.FlatAppearance.BorderSize = 0;
            this.btnLogin_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin_Login.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin_Login.ForeColor = System.Drawing.Color.White;
            this.btnLogin_Login.Location = new System.Drawing.Point(330, 234);
            this.btnLogin_Login.Name = "btnLogin_Login";
            this.btnLogin_Login.Size = new System.Drawing.Size(240, 30);
            this.btnLogin_Login.TabIndex = 25;
            this.btnLogin_Login.Text = "Login";
            this.btnLogin_Login.UseVisualStyleBackColor = false;
            // 
            // shwPassword_Login
            // 
            this.shwPassword_Login.AutoSize = true;
            this.shwPassword_Login.Location = new System.Drawing.Point(340, 183);
            this.shwPassword_Login.Name = "shwPassword_Login";
            this.shwPassword_Login.Size = new System.Drawing.Size(110, 20);
            this.shwPassword_Login.TabIndex = 24;
            this.shwPassword_Login.Text = "Show Password";
            this.shwPassword_Login.UseVisualStyleBackColor = true;
            // 
            // txtPassword_LoginForm
            // 
            this.txtPassword_LoginForm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword_LoginForm.Location = new System.Drawing.Point(340, 148);
            this.txtPassword_LoginForm.Multiline = true;
            this.txtPassword_LoginForm.Name = "txtPassword_LoginForm";
            this.txtPassword_LoginForm.Size = new System.Drawing.Size(220, 20);
            this.txtPassword_LoginForm.TabIndex = 23;
            this.txtPassword_LoginForm.Text = "Enter password";
            // 
            // txtUsername_LoginForm
            // 
            this.txtUsername_LoginForm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername_LoginForm.Location = new System.Drawing.Point(340, 100);
            this.txtUsername_LoginForm.Multiline = true;
            this.txtUsername_LoginForm.Name = "txtUsername_LoginForm";
            this.txtUsername_LoginForm.Size = new System.Drawing.Size(220, 20);
            this.txtUsername_LoginForm.TabIndex = 22;
            this.txtUsername_LoginForm.Text = "Enter username";
            // 
            // roundPanel7
            // 
            this.roundPanel7.BackColor = System.Drawing.Color.White;
            this.roundPanel7.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel7.BorderWidth = 1;
            this.roundPanel7.CornerRadius = 5;
            this.roundPanel7.Location = new System.Drawing.Point(330, 138);
            this.roundPanel7.Margin = new System.Windows.Forms.Padding(7);
            this.roundPanel7.Name = "roundPanel7";
            this.roundPanel7.Size = new System.Drawing.Size(240, 35);
            this.roundPanel7.TabIndex = 21;
            // 
            // roundPanel6
            // 
            this.roundPanel6.BackColor = System.Drawing.Color.White;
            this.roundPanel6.BorderColor = System.Drawing.Color.Gray;
            this.roundPanel6.BorderWidth = 1;
            this.roundPanel6.CornerRadius = 5;
            this.roundPanel6.Location = new System.Drawing.Point(330, 90);
            this.roundPanel6.Margin = new System.Windows.Forms.Padding(6);
            this.roundPanel6.Name = "roundPanel6";
            this.roundPanel6.Size = new System.Drawing.Size(240, 35);
            this.roundPanel6.TabIndex = 20;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(326, 50);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 23);
            this.label6.TabIndex = 19;
            this.label6.Text = "Login";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(300, 315);
            this.panel1.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(103, 288);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Company Name";
            // 
            // settingsImageList
            // 
            this.settingsImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("settingsImageList.ImageStream")));
            this.settingsImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.settingsImageList.Images.SetKeyName(0, "excelicon.png");
            this.settingsImageList.Images.SetKeyName(1, "databaseicon.png");
            this.settingsImageList.Images.SetKeyName(2, "fileico.png");
            this.settingsImageList.Images.SetKeyName(3, "Excel_icon.png");
            this.settingsImageList.Images.SetKeyName(4, "Database_icon.png");
            this.settingsImageList.Images.SetKeyName(5, "Theme_icon.png");
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel3.Location = new System.Drawing.Point(51, 76);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 100);
            this.panel3.TabIndex = 4;
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel4.BackgroundImage")));
            this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel4.Location = new System.Drawing.Point(51, 76);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(200, 100);
            this.panel4.TabIndex = 5;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 380);
            this.Controls.Add(this.tbControlLogin_Login);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Log in | Company Name";
            this.pnlTop.ResumeLayout(false);
            this.tbControlLogin_Login.ResumeLayout(false);
            this.Setup.ResumeLayout(false);
            this.Setup.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.Login.ResumeLayout(false);
            this.Login.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TabControl tbControlLogin_Login;
        private System.Windows.Forms.TabPage Setup;
        private System.Windows.Forms.Button btnSetup_Setup;
        private System.Windows.Forms.CheckBox shwPassword_Setup;
        private System.Windows.Forms.TextBox txtPassword_Setup;
        private System.Windows.Forms.TextBox txtUsername_Setup;
        private System.Windows.Forms.TextBox txtDatabase_Setup;
        private RoundPanel roundPanel5;
        private RoundPanel roundPanel4;
        private RoundPanel roundPanel3;
        private RoundPanel roundPanel2;
        private System.Windows.Forms.TextBox txtServer_Setup;
        private RoundPanel roundPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage Login;
        private System.Windows.Forms.Button btnLogin_Login;
        private System.Windows.Forms.CheckBox shwPassword_Login;
        private System.Windows.Forms.TextBox txtPassword_LoginForm;
        private System.Windows.Forms.TextBox txtUsername_LoginForm;
        private RoundPanel roundPanel7;
        private RoundPanel roundPanel6;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ImageList settingsImageList;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
    }
}