namespace PrototypeFinalProject
{
    partial class SelectDatabase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectDatabase));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.database_SelectDatabase = new System.Windows.Forms.DataGridView();
            this.btnUpdateHomeowner = new System.Windows.Forms.Button();
            this.txtSearchHomeowner = new System.Windows.Forms.TextBox();
            this.cboDatabaseList_Database = new System.Windows.Forms.ComboBox();
            this.btnRefresh_Database = new System.Windows.Forms.Button();
            this.btnInsertHomeowner = new System.Windows.Forms.Button();
            this.roundPanel2 = new PrototypeFinalProject.RoundPanel();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.database_SelectDatabase)).BeginInit();
            this.SuspendLayout();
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
            this.pnlTop.TabIndex = 4;
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlTop_MouseDown);
            // 
            // panel13
            // 
            this.panel13.Location = new System.Drawing.Point(236, 30);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(964, 570);
            this.panel13.TabIndex = 9;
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
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // database_SelectDatabase
            // 
            this.database_SelectDatabase.BackgroundColor = System.Drawing.Color.White;
            this.database_SelectDatabase.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.database_SelectDatabase.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.database_SelectDatabase.DefaultCellStyle = dataGridViewCellStyle1;
            this.database_SelectDatabase.Location = new System.Drawing.Point(30, 118);
            this.database_SelectDatabase.Name = "database_SelectDatabase";
            this.database_SelectDatabase.RowHeadersVisible = false;
            this.database_SelectDatabase.Size = new System.Drawing.Size(1140, 444);
            this.database_SelectDatabase.TabIndex = 5;
            // 
            // btnUpdateHomeowner
            // 
            this.btnUpdateHomeowner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnUpdateHomeowner.FlatAppearance.BorderSize = 0;
            this.btnUpdateHomeowner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateHomeowner.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateHomeowner.ForeColor = System.Drawing.Color.White;
            this.btnUpdateHomeowner.Location = new System.Drawing.Point(1075, 66);
            this.btnUpdateHomeowner.Name = "btnUpdateHomeowner";
            this.btnUpdateHomeowner.Size = new System.Drawing.Size(95, 30);
            this.btnUpdateHomeowner.TabIndex = 42;
            this.btnUpdateHomeowner.Text = "Update User";
            this.btnUpdateHomeowner.UseVisualStyleBackColor = false;
            // 
            // txtSearchHomeowner
            // 
            this.txtSearchHomeowner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.txtSearchHomeowner.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchHomeowner.Location = new System.Drawing.Point(358, 74);
            this.txtSearchHomeowner.Multiline = true;
            this.txtSearchHomeowner.Name = "txtSearchHomeowner";
            this.txtSearchHomeowner.Size = new System.Drawing.Size(410, 20);
            this.txtSearchHomeowner.TabIndex = 44;
            // 
            // cboDatabaseList_Database
            // 
            this.cboDatabaseList_Database.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDatabaseList_Database.FormattingEnabled = true;
            this.cboDatabaseList_Database.Location = new System.Drawing.Point(30, 73);
            this.cboDatabaseList_Database.Name = "cboDatabaseList_Database";
            this.cboDatabaseList_Database.Size = new System.Drawing.Size(260, 21);
            this.cboDatabaseList_Database.TabIndex = 46;
            // 
            // btnRefresh_Database
            // 
            this.btnRefresh_Database.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnRefresh_Database.FlatAppearance.BorderSize = 0;
            this.btnRefresh_Database.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh_Database.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh_Database.ForeColor = System.Drawing.Color.White;
            this.btnRefresh_Database.Location = new System.Drawing.Point(30, 37);
            this.btnRefresh_Database.Name = "btnRefresh_Database";
            this.btnRefresh_Database.Size = new System.Drawing.Size(95, 30);
            this.btnRefresh_Database.TabIndex = 48;
            this.btnRefresh_Database.Text = "Refresh";
            this.btnRefresh_Database.UseVisualStyleBackColor = false;
            // 
            // btnInsertHomeowner
            // 
            this.btnInsertHomeowner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(86)))), ((int)(((byte)(194)))));
            this.btnInsertHomeowner.FlatAppearance.BorderSize = 0;
            this.btnInsertHomeowner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertHomeowner.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertHomeowner.ForeColor = System.Drawing.Color.White;
            this.btnInsertHomeowner.Location = new System.Drawing.Point(974, 67);
            this.btnInsertHomeowner.Name = "btnInsertHomeowner";
            this.btnInsertHomeowner.Size = new System.Drawing.Size(95, 30);
            this.btnInsertHomeowner.TabIndex = 52;
            this.btnInsertHomeowner.Text = "Add User";
            this.btnInsertHomeowner.UseVisualStyleBackColor = false;
            // 
            // roundPanel2
            // 
            this.roundPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.roundPanel2.BorderColor = System.Drawing.Color.Black;
            this.roundPanel2.BorderWidth = 1;
            this.roundPanel2.CornerRadius = 5;
            this.roundPanel2.Location = new System.Drawing.Point(348, 66);
            this.roundPanel2.Name = "roundPanel2";
            this.roundPanel2.Size = new System.Drawing.Size(430, 34);
            this.roundPanel2.TabIndex = 45;
            // 
            // SelectDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(254)))));
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.btnInsertHomeowner);
            this.Controls.Add(this.btnRefresh_Database);
            this.Controls.Add(this.cboDatabaseList_Database);
            this.Controls.Add(this.txtSearchHomeowner);
            this.Controls.Add(this.btnUpdateHomeowner);
            this.Controls.Add(this.database_SelectDatabase);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.roundPanel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SelectDatabase";
            this.Text = "SelectDatabase";
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.database_SelectDatabase)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataGridView database_SelectDatabase;
        private System.Windows.Forms.Button btnUpdateHomeowner;
        private System.Windows.Forms.TextBox txtSearchHomeowner;
        private RoundPanel roundPanel2;
        private System.Windows.Forms.ComboBox cboDatabaseList_Database;
        private System.Windows.Forms.Button btnRefresh_Database;
        private System.Windows.Forms.Button btnInsertHomeowner;
    }
}