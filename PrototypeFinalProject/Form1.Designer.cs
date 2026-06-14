namespace PrototypeFinalProject
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSetting = new PrototypeFinalProject.Setting();
            this.pnlDashboard = new PrototypeFinalProject.Dashboard();
            this.pnlAccount = new PrototypeFinalProject.Account();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.panel13 = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.btnDashboard_MainForm = new System.Windows.Forms.Button();
            this.btnPayment_MainForm = new System.Windows.Forms.Button();
            this.btnSetting_MainForm = new System.Windows.Forms.Button();
            this.btnAdd_MainFormm = new System.Windows.Forms.Button();
            this.btnAccount_MainForm = new System.Windows.Forms.Button();
            this.panel11 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlSetting);
            this.pnlMain.Controls.Add(this.pnlDashboard);
            this.pnlMain.Controls.Add(this.pnlAccount);
            this.pnlMain.Location = new System.Drawing.Point(230, 30);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(970, 570);
            this.pnlMain.TabIndex = 9;
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlSetting
            // 
            this.pnlSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.pnlSetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSetting.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlSetting.Location = new System.Drawing.Point(0, 0);
            this.pnlSetting.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSetting.Name = "pnlSetting";
            this.pnlSetting.Size = new System.Drawing.Size(970, 570);
            this.pnlSetting.TabIndex = 3;
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDashboard.GetUser = null;
            this.pnlDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboard.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(970, 570);
            this.pnlDashboard.TabIndex = 4;
            // 
            // pnlAccount
            // 
            this.pnlAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.pnlAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAccount.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlAccount.Location = new System.Drawing.Point(0, 0);
            this.pnlAccount.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAccount.Name = "pnlAccount";
            this.pnlAccount.Size = new System.Drawing.Size(970, 570);
            this.pnlAccount.TabIndex = 2;
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExit.BackgroundImage")));
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1165, 0);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(35, 30);
            this.btnExit.TabIndex = 2;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnMinimize.BackgroundImage")));
            this.btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Location = new System.Drawing.Point(1130, 0);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(35, 30);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.UseVisualStyleBackColor = true;
            // 
            // panel13
            // 
            this.panel13.Location = new System.Drawing.Point(236, 30);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(964, 570);
            this.panel13.TabIndex = 9;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.panel13);
            this.pnlTop.Controls.Add(this.btnMinimize);
            this.pnlTop.Controls.Add(this.btnExit);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1200, 30);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            this.pnlTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseMove);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(230, 120);
            this.panel2.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(45, 15);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Company Name";
            // 
            // btnDashboard_MainForm
            // 
            this.btnDashboard_MainForm.AutoSize = true;
            this.btnDashboard_MainForm.FlatAppearance.BorderSize = 0;
            this.btnDashboard_MainForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.btnDashboard_MainForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard_MainForm.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard_MainForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(116)))));
            this.btnDashboard_MainForm.Image = ((System.Drawing.Image)(resources.GetObject("btnDashboard_MainForm.Image")));
            this.btnDashboard_MainForm.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDashboard_MainForm.Location = new System.Drawing.Point(15, 125);
            this.btnDashboard_MainForm.Name = "btnDashboard_MainForm";
            this.btnDashboard_MainForm.Size = new System.Drawing.Size(200, 40);
            this.btnDashboard_MainForm.TabIndex = 4;
            this.btnDashboard_MainForm.Text = "Dashboard";
            this.btnDashboard_MainForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard_MainForm.UseVisualStyleBackColor = true;
            this.btnDashboard_MainForm.Click += new System.EventHandler(this.btnDashboard_MainForm_Click);
            // 
            // btnPayment_MainForm
            // 
            this.btnPayment_MainForm.AutoSize = true;
            this.btnPayment_MainForm.FlatAppearance.BorderSize = 0;
            this.btnPayment_MainForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.btnPayment_MainForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayment_MainForm.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayment_MainForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(116)))));
            this.btnPayment_MainForm.Image = ((System.Drawing.Image)(resources.GetObject("btnPayment_MainForm.Image")));
            this.btnPayment_MainForm.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPayment_MainForm.Location = new System.Drawing.Point(15, 235);
            this.btnPayment_MainForm.Name = "btnPayment_MainForm";
            this.btnPayment_MainForm.Size = new System.Drawing.Size(200, 40);
            this.btnPayment_MainForm.TabIndex = 5;
            this.btnPayment_MainForm.Text = "Add Property";
            this.btnPayment_MainForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayment_MainForm.UseVisualStyleBackColor = true;
            // 
            // btnSetting_MainForm
            // 
            this.btnSetting_MainForm.AutoSize = true;
            this.btnSetting_MainForm.FlatAppearance.BorderSize = 0;
            this.btnSetting_MainForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.btnSetting_MainForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetting_MainForm.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetting_MainForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(116)))));
            this.btnSetting_MainForm.Image = ((System.Drawing.Image)(resources.GetObject("btnSetting_MainForm.Image")));
            this.btnSetting_MainForm.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSetting_MainForm.Location = new System.Drawing.Point(15, 345);
            this.btnSetting_MainForm.Name = "btnSetting_MainForm";
            this.btnSetting_MainForm.Size = new System.Drawing.Size(200, 40);
            this.btnSetting_MainForm.TabIndex = 6;
            this.btnSetting_MainForm.Text = "Setting";
            this.btnSetting_MainForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSetting_MainForm.UseVisualStyleBackColor = true;
            this.btnSetting_MainForm.Click += new System.EventHandler(this.btnSetting_MainForm_Click);
            // 
            // btnAdd_MainFormm
            // 
            this.btnAdd_MainFormm.AutoSize = true;
            this.btnAdd_MainFormm.FlatAppearance.BorderSize = 0;
            this.btnAdd_MainFormm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.btnAdd_MainFormm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd_MainFormm.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd_MainFormm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(116)))));
            this.btnAdd_MainFormm.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd_MainFormm.Image")));
            this.btnAdd_MainFormm.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdd_MainFormm.Location = new System.Drawing.Point(15, 180);
            this.btnAdd_MainFormm.Name = "btnAdd_MainFormm";
            this.btnAdd_MainFormm.Size = new System.Drawing.Size(200, 40);
            this.btnAdd_MainFormm.TabIndex = 7;
            this.btnAdd_MainFormm.Text = "Manage Homeowner";
            this.btnAdd_MainFormm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd_MainFormm.UseVisualStyleBackColor = true;
            this.btnAdd_MainFormm.Click += new System.EventHandler(this.btnAdd_MainFormm_Click);
            // 
            // btnAccount_MainForm
            // 
            this.btnAccount_MainForm.AutoSize = true;
            this.btnAccount_MainForm.FlatAppearance.BorderSize = 0;
            this.btnAccount_MainForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.btnAccount_MainForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount_MainForm.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccount_MainForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(116)))));
            this.btnAccount_MainForm.Image = ((System.Drawing.Image)(resources.GetObject("btnAccount_MainForm.Image")));
            this.btnAccount_MainForm.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAccount_MainForm.Location = new System.Drawing.Point(15, 290);
            this.btnAccount_MainForm.Name = "btnAccount_MainForm";
            this.btnAccount_MainForm.Size = new System.Drawing.Size(200, 40);
            this.btnAccount_MainForm.TabIndex = 8;
            this.btnAccount_MainForm.Text = "Add Payment";
            this.btnAccount_MainForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccount_MainForm.UseVisualStyleBackColor = true;        
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.DarkGray;
            this.panel11.Location = new System.Drawing.Point(25, 411);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(180, 1);
            this.panel11.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel11);
            this.panel1.Controls.Add(this.btnAccount_MainForm);
            this.panel1.Controls.Add(this.btnAdd_MainFormm);
            this.panel1.Controls.Add(this.btnSetting_MainForm);
            this.panel1.Controls.Add(this.btnPayment_MainForm);
            this.panel1.Controls.Add(this.btnDashboard_MainForm);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 30);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(230, 570);
            this.panel1.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboad";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMain;
        private Account pnlAccount;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnDashboard_MainForm;
        private System.Windows.Forms.Button btnPayment_MainForm;
        private System.Windows.Forms.Button btnSetting_MainForm;
        private System.Windows.Forms.Button btnAdd_MainFormm;
        private System.Windows.Forms.Button btnAccount_MainForm;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel1;
        private Setting pnlSetting;
        private Dashboard pnlDashboard;
    }
}

