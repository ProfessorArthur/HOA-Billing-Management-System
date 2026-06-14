namespace PrototypeFinalProject
{
    partial class Setting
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting));
            this.settingsImageList = new System.Windows.Forms.ImageList(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.settingsTabControl = new System.Windows.Forms.TabControl();
            this.excelMigratorTab = new System.Windows.Forms.TabPage();
            this.cboBoxDatabaseList_Setting = new System.Windows.Forms.ComboBox();
            this.lblExcelToDatabase_Setting = new System.Windows.Forms.Label();
            this.btnExcelToDatabase_Setting = new System.Windows.Forms.Button();
            this.lblChooseExcel_Setting = new System.Windows.Forms.Label();
            this.btnBrowseExcel_Setting = new System.Windows.Forms.Button();
            this.roundPanel1 = new PrototypeFinalProject.RoundPanel();
            this.databaseTab = new System.Windows.Forms.TabPage();
            this.differentDatabaseTabControl = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtBoxDatabaseNameSetting = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.roundPanel4 = new PrototypeFinalProject.RoundPanel();
            this.ServerDetails = new System.Windows.Forms.Label();
            this.txtBoxServerName_Setting = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCreateNewDatabse_Setting = new System.Windows.Forms.Button();
            this.roundPanel2 = new PrototypeFinalProject.RoundPanel();
            this.roundPanel3 = new PrototypeFinalProject.RoundPanel();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ConnectLabel = new System.Windows.Forms.Label();
            this.registerTab = new System.Windows.Forms.TabPage();
            this.btnRegisterUser_Settings = new System.Windows.Forms.Button();
            this.txtBoxPassword_Settings = new System.Windows.Forms.TextBox();
            this.txtBoxUserName_Settings = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboUserType = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.settingsTabControl.SuspendLayout();
            this.excelMigratorTab.SuspendLayout();
            this.databaseTab.SuspendLayout();
            this.differentDatabaseTabControl.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.registerTab.SuspendLayout();
            this.SuspendLayout();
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
            // openFileDialog
            // 
            this.openFileDialog.FileName = "openFileDialog1";
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // settingsTabControl
            // 
            this.settingsTabControl.Controls.Add(this.excelMigratorTab);
            this.settingsTabControl.Controls.Add(this.databaseTab);
            this.settingsTabControl.Controls.Add(this.registerTab);
            this.settingsTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsTabControl.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold);
            this.settingsTabControl.ImageList = this.settingsImageList;
            this.settingsTabControl.Location = new System.Drawing.Point(0, 0);
            this.settingsTabControl.Margin = new System.Windows.Forms.Padding(4);
            this.settingsTabControl.Name = "settingsTabControl";
            this.settingsTabControl.SelectedIndex = 0;
            this.settingsTabControl.Size = new System.Drawing.Size(970, 570);
            this.settingsTabControl.TabIndex = 0;
            // 
            // excelMigratorTab
            // 
            this.excelMigratorTab.Controls.Add(this.cboBoxDatabaseList_Setting);
            this.excelMigratorTab.Controls.Add(this.lblExcelToDatabase_Setting);
            this.excelMigratorTab.Controls.Add(this.btnExcelToDatabase_Setting);
            this.excelMigratorTab.Controls.Add(this.lblChooseExcel_Setting);
            this.excelMigratorTab.Controls.Add(this.btnBrowseExcel_Setting);
            this.excelMigratorTab.Controls.Add(this.roundPanel1);
            this.excelMigratorTab.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold);
            this.excelMigratorTab.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.excelMigratorTab.ImageKey = "Excel_icon.png";
            this.excelMigratorTab.Location = new System.Drawing.Point(4, 25);
            this.excelMigratorTab.Margin = new System.Windows.Forms.Padding(4);
            this.excelMigratorTab.Name = "excelMigratorTab";
            this.excelMigratorTab.Padding = new System.Windows.Forms.Padding(4);
            this.excelMigratorTab.Size = new System.Drawing.Size(962, 541);
            this.excelMigratorTab.TabIndex = 0;
            this.excelMigratorTab.Text = "Excel Migrator";
            this.excelMigratorTab.UseVisualStyleBackColor = true;
            // 
            // cboBoxDatabaseList_Setting
            // 
            this.cboBoxDatabaseList_Setting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBoxDatabaseList_Setting.FormattingEnabled = true;
            this.cboBoxDatabaseList_Setting.Location = new System.Drawing.Point(685, 278);
            this.cboBoxDatabaseList_Setting.Name = "cboBoxDatabaseList_Setting";
            this.cboBoxDatabaseList_Setting.Size = new System.Drawing.Size(121, 24);
            this.cboBoxDatabaseList_Setting.TabIndex = 8;
            // 
            // lblExcelToDatabase_Setting
            // 
            this.lblExcelToDatabase_Setting.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExcelToDatabase_Setting.ForeColor = System.Drawing.Color.Black;
            this.lblExcelToDatabase_Setting.Location = new System.Drawing.Point(298, 272);
            this.lblExcelToDatabase_Setting.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExcelToDatabase_Setting.Name = "lblExcelToDatabase_Setting";
            this.lblExcelToDatabase_Setting.Size = new System.Drawing.Size(163, 35);
            this.lblExcelToDatabase_Setting.TabIndex = 5;
            this.lblExcelToDatabase_Setting.Text = "Store to database";
            this.lblExcelToDatabase_Setting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExcelToDatabase_Setting
            // 
            this.btnExcelToDatabase_Setting.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btnExcelToDatabase_Setting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnExcelToDatabase_Setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcelToDatabase_Setting.ForeColor = System.Drawing.Color.White;
            this.btnExcelToDatabase_Setting.Image = ((System.Drawing.Image)(resources.GetObject("btnExcelToDatabase_Setting.Image")));
            this.btnExcelToDatabase_Setting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExcelToDatabase_Setting.Location = new System.Drawing.Point(469, 272);
            this.btnExcelToDatabase_Setting.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcelToDatabase_Setting.Name = "btnExcelToDatabase_Setting";
            this.btnExcelToDatabase_Setting.Size = new System.Drawing.Size(200, 35);
            this.btnExcelToDatabase_Setting.TabIndex = 3;
            this.btnExcelToDatabase_Setting.TabStop = false;
            this.btnExcelToDatabase_Setting.Text = "Store";
            this.btnExcelToDatabase_Setting.UseVisualStyleBackColor = false;
            // 
            // lblChooseExcel_Setting
            // 
            this.lblChooseExcel_Setting.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChooseExcel_Setting.ForeColor = System.Drawing.Color.Black;
            this.lblChooseExcel_Setting.Location = new System.Drawing.Point(298, 224);
            this.lblChooseExcel_Setting.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChooseExcel_Setting.Name = "lblChooseExcel_Setting";
            this.lblChooseExcel_Setting.Size = new System.Drawing.Size(163, 39);
            this.lblChooseExcel_Setting.TabIndex = 1;
            this.lblChooseExcel_Setting.Text = "Choose an excel file";
            this.lblChooseExcel_Setting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBrowseExcel_Setting
            // 
            this.btnBrowseExcel_Setting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnBrowseExcel_Setting.FlatAppearance.BorderSize = 0;
            this.btnBrowseExcel_Setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseExcel_Setting.ForeColor = System.Drawing.Color.White;
            this.btnBrowseExcel_Setting.Image = ((System.Drawing.Image)(resources.GetObject("btnBrowseExcel_Setting.Image")));
            this.btnBrowseExcel_Setting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBrowseExcel_Setting.Location = new System.Drawing.Point(469, 224);
            this.btnBrowseExcel_Setting.Margin = new System.Windows.Forms.Padding(4);
            this.btnBrowseExcel_Setting.Name = "btnBrowseExcel_Setting";
            this.btnBrowseExcel_Setting.Size = new System.Drawing.Size(200, 35);
            this.btnBrowseExcel_Setting.TabIndex = 0;
            this.btnBrowseExcel_Setting.Text = "Browse...";
            this.btnBrowseExcel_Setting.UseVisualStyleBackColor = false;
            // 
            // roundPanel1
            // 
            this.roundPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roundPanel1.BackColor = System.Drawing.Color.Transparent;
            this.roundPanel1.BorderColor = System.Drawing.Color.DarkGray;
            this.roundPanel1.BorderWidth = 1;
            this.roundPanel1.CornerRadius = 5;
            this.roundPanel1.Location = new System.Drawing.Point(449, 394);
            this.roundPanel1.Margin = new System.Windows.Forms.Padding(5);
            this.roundPanel1.Name = "roundPanel1";
            this.roundPanel1.Size = new System.Drawing.Size(71, 0);
            this.roundPanel1.TabIndex = 6;
            // 
            // databaseTab
            // 
            this.databaseTab.Controls.Add(this.differentDatabaseTabControl);
            this.databaseTab.Controls.Add(this.panel1);
            this.databaseTab.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.databaseTab.ImageKey = "Database_icon.png";
            this.databaseTab.Location = new System.Drawing.Point(4, 25);
            this.databaseTab.Margin = new System.Windows.Forms.Padding(4);
            this.databaseTab.Name = "databaseTab";
            this.databaseTab.Padding = new System.Windows.Forms.Padding(4);
            this.databaseTab.Size = new System.Drawing.Size(962, 541);
            this.databaseTab.TabIndex = 1;
            this.databaseTab.Text = "Database";
            this.databaseTab.UseVisualStyleBackColor = true;
            // 
            // differentDatabaseTabControl
            // 
            this.differentDatabaseTabControl.Controls.Add(this.tabPage2);
            this.differentDatabaseTabControl.Controls.Add(this.tabPage1);
            this.differentDatabaseTabControl.Location = new System.Drawing.Point(4, 74);
            this.differentDatabaseTabControl.Margin = new System.Windows.Forms.Padding(4);
            this.differentDatabaseTabControl.Multiline = true;
            this.differentDatabaseTabControl.Name = "differentDatabaseTabControl";
            this.differentDatabaseTabControl.SelectedIndex = 0;
            this.differentDatabaseTabControl.Size = new System.Drawing.Size(954, 463);
            this.differentDatabaseTabControl.TabIndex = 4;
            // 
            // tabPage2
            // 
            this.tabPage2.AutoScroll = true;
            this.tabPage2.AutoScrollMinSize = new System.Drawing.Size(500, 400);
            this.tabPage2.Controls.Add(this.txtBoxDatabaseNameSetting);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.roundPanel4);
            this.tabPage2.Controls.Add(this.ServerDetails);
            this.tabPage2.Controls.Add(this.txtBoxServerName_Setting);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.btnCreateNewDatabse_Setting);
            this.tabPage2.Controls.Add(this.roundPanel2);
            this.tabPage2.Controls.Add(this.roundPanel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(946, 434);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "SSMS";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtBoxDatabaseNameSetting
            // 
            this.txtBoxDatabaseNameSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.txtBoxDatabaseNameSetting.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBoxDatabaseNameSetting.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxDatabaseNameSetting.Location = new System.Drawing.Point(438, 143);
            this.txtBoxDatabaseNameSetting.Margin = new System.Windows.Forms.Padding(4);
            this.txtBoxDatabaseNameSetting.Multiline = true;
            this.txtBoxDatabaseNameSetting.Name = "txtBoxDatabaseNameSetting";
            this.txtBoxDatabaseNameSetting.Size = new System.Drawing.Size(230, 23);
            this.txtBoxDatabaseNameSetting.TabIndex = 8;
            this.txtBoxDatabaseNameSetting.Text = "Enter database name";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(210, 137);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 30);
            this.label1.TabIndex = 20;
            this.label1.Text = "New Database Name:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // roundPanel4
            // 
            this.roundPanel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.roundPanel4.BorderColor = System.Drawing.Color.Black;
            this.roundPanel4.BorderWidth = 1;
            this.roundPanel4.CornerRadius = 5;
            this.roundPanel4.Location = new System.Drawing.Point(428, 135);
            this.roundPanel4.Margin = new System.Windows.Forms.Padding(4);
            this.roundPanel4.Name = "roundPanel4";
            this.roundPanel4.Size = new System.Drawing.Size(250, 35);
            this.roundPanel4.TabIndex = 19;
            // 
            // ServerDetails
            // 
            this.ServerDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.ServerDetails.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.ServerDetails.ForeColor = System.Drawing.Color.Black;
            this.ServerDetails.Location = new System.Drawing.Point(371, 28);
            this.ServerDetails.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ServerDetails.Name = "ServerDetails";
            this.ServerDetails.Size = new System.Drawing.Size(204, 45);
            this.ServerDetails.TabIndex = 5;
            this.ServerDetails.Text = "Database Details";
            this.ServerDetails.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBoxServerName_Setting
            // 
            this.txtBoxServerName_Setting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.txtBoxServerName_Setting.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBoxServerName_Setting.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxServerName_Setting.Location = new System.Drawing.Point(438, 98);
            this.txtBoxServerName_Setting.Margin = new System.Windows.Forms.Padding(4);
            this.txtBoxServerName_Setting.Multiline = true;
            this.txtBoxServerName_Setting.Name = "txtBoxServerName_Setting";
            this.txtBoxServerName_Setting.Size = new System.Drawing.Size(230, 23);
            this.txtBoxServerName_Setting.TabIndex = 7;
            this.txtBoxServerName_Setting.Text = "Enter server name";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(265, 92);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 30);
            this.label2.TabIndex = 5;
            this.label2.Text = "Server Name:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnCreateNewDatabse_Setting
            // 
            this.btnCreateNewDatabse_Setting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnCreateNewDatabse_Setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateNewDatabse_Setting.ForeColor = System.Drawing.Color.White;
            this.btnCreateNewDatabse_Setting.Location = new System.Drawing.Point(740, 391);
            this.btnCreateNewDatabse_Setting.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreateNewDatabse_Setting.Name = "btnCreateNewDatabse_Setting";
            this.btnCreateNewDatabse_Setting.Size = new System.Drawing.Size(150, 35);
            this.btnCreateNewDatabse_Setting.TabIndex = 0;
            this.btnCreateNewDatabse_Setting.Text = "Create";
            this.btnCreateNewDatabse_Setting.UseVisualStyleBackColor = false;
            // 
            // roundPanel2
            // 
            this.roundPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.roundPanel2.BorderColor = System.Drawing.Color.Black;
            this.roundPanel2.BorderWidth = 1;
            this.roundPanel2.CornerRadius = 5;
            this.roundPanel2.Location = new System.Drawing.Point(428, 90);
            this.roundPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.roundPanel2.Name = "roundPanel2";
            this.roundPanel2.Size = new System.Drawing.Size(250, 35);
            this.roundPanel2.TabIndex = 15;
            // 
            // roundPanel3
            // 
            this.roundPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.roundPanel3.BorderColor = System.Drawing.Color.Black;
            this.roundPanel3.BorderWidth = 0;
            this.roundPanel3.CornerRadius = 5;
            this.roundPanel3.Location = new System.Drawing.Point(34, 28);
            this.roundPanel3.Margin = new System.Windows.Forms.Padding(4);
            this.roundPanel3.Name = "roundPanel3";
            this.roundPanel3.Size = new System.Drawing.Size(878, 169);
            this.roundPanel3.TabIndex = 16;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(946, 434);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "MYSQL";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ConnectLabel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(954, 62);
            this.panel1.TabIndex = 5;
            // 
            // ConnectLabel
            // 
            this.ConnectLabel.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConnectLabel.ForeColor = System.Drawing.Color.Black;
            this.ConnectLabel.Location = new System.Drawing.Point(4, 0);
            this.ConnectLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ConnectLabel.Name = "ConnectLabel";
            this.ConnectLabel.Size = new System.Drawing.Size(377, 50);
            this.ConnectLabel.TabIndex = 3;
            this.ConnectLabel.Text = "Connect to a Database manually";
            this.ConnectLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // registerTab
            // 
            this.registerTab.Controls.Add(this.cboUserType);
            this.registerTab.Controls.Add(this.btnRegisterUser_Settings);
            this.registerTab.Controls.Add(this.txtBoxPassword_Settings);
            this.registerTab.Controls.Add(this.txtBoxUserName_Settings);
            this.registerTab.Controls.Add(this.label4);
            this.registerTab.Controls.Add(this.label3);
            this.registerTab.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(116)))));
            this.registerTab.ImageKey = "Theme_icon.png";
            this.registerTab.Location = new System.Drawing.Point(4, 25);
            this.registerTab.Margin = new System.Windows.Forms.Padding(4);
            this.registerTab.Name = "registerTab";
            this.registerTab.Padding = new System.Windows.Forms.Padding(4);
            this.registerTab.Size = new System.Drawing.Size(962, 541);
            this.registerTab.TabIndex = 2;
            this.registerTab.Text = "Register";
            this.registerTab.UseVisualStyleBackColor = true;
            // 
            // btnRegisterUser_Settings
            // 
            this.btnRegisterUser_Settings.Location = new System.Drawing.Point(625, 400);
            this.btnRegisterUser_Settings.Name = "btnRegisterUser_Settings";
            this.btnRegisterUser_Settings.Size = new System.Drawing.Size(191, 44);
            this.btnRegisterUser_Settings.TabIndex = 4;
            this.btnRegisterUser_Settings.Text = "Register User";
            this.btnRegisterUser_Settings.UseVisualStyleBackColor = true;
            // 
            // txtBoxPassword_Settings
            // 
            this.txtBoxPassword_Settings.Location = new System.Drawing.Point(452, 243);
            this.txtBoxPassword_Settings.Name = "txtBoxPassword_Settings";
            this.txtBoxPassword_Settings.PasswordChar = '*';
            this.txtBoxPassword_Settings.Size = new System.Drawing.Size(232, 23);
            this.txtBoxPassword_Settings.TabIndex = 3;
            // 
            // txtBoxUserName_Settings
            // 
            this.txtBoxUserName_Settings.Location = new System.Drawing.Point(452, 153);
            this.txtBoxUserName_Settings.Name = "txtBoxUserName_Settings";
            this.txtBoxUserName_Settings.Size = new System.Drawing.Size(232, 23);
            this.txtBoxUserName_Settings.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(272, 251);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(272, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Username";
            // 
            // cboUserType
            // 
            this.cboUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserType.FormattingEnabled = true;
            this.cboUserType.Items.AddRange(new object[] {
            "Employee",
            "Staff",
            "Manager",
            "Admin"});
            this.cboUserType.Location = new System.Drawing.Point(496, 312);
            this.cboUserType.Name = "cboUserType";
            this.cboUserType.Size = new System.Drawing.Size(121, 24);
            this.cboUserType.TabIndex = 5;
            // 
            // Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.Controls.Add(this.settingsTabControl);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Setting";
            this.Size = new System.Drawing.Size(970, 570);
            this.Load += new System.EventHandler(this.Setting_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.settingsTabControl.ResumeLayout(false);
            this.excelMigratorTab.ResumeLayout(false);
            this.databaseTab.ResumeLayout(false);
            this.differentDatabaseTabControl.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.registerTab.ResumeLayout(false);
            this.registerTab.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.ImageList settingsImageList;
        private System.Windows.Forms.TabControl settingsTabControl;
        private System.Windows.Forms.TabPage excelMigratorTab;
        private System.Windows.Forms.Label lblExcelToDatabase_Setting;
        private System.Windows.Forms.Button btnExcelToDatabase_Setting;
        private System.Windows.Forms.Label lblChooseExcel_Setting;
        private System.Windows.Forms.Button btnBrowseExcel_Setting;
        private RoundPanel roundPanel1;
        private System.Windows.Forms.TabPage databaseTab;
        private System.Windows.Forms.TabControl differentDatabaseTabControl;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label ServerDetails;
        private System.Windows.Forms.TextBox txtBoxDatabaseNameSetting;
        private System.Windows.Forms.TextBox txtBoxServerName_Setting;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCreateNewDatabse_Setting;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label ConnectLabel;
        private System.Windows.Forms.TabPage registerTab;
        private System.Windows.Forms.Panel panel1;
        private RoundPanel roundPanel2;
        private RoundPanel roundPanel3;
        private System.Windows.Forms.Label label1;
        private RoundPanel roundPanel4;
        private System.Windows.Forms.Button btnRegisterUser_Settings;
        private System.Windows.Forms.TextBox txtBoxPassword_Settings;
        private System.Windows.Forms.TextBox txtBoxUserName_Settings;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboBoxDatabaseList_Setting;
        private System.Windows.Forms.ComboBox cboUserType;
    }
}
