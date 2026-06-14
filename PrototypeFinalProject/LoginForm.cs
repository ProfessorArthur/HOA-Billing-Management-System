using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PrototypeFinalProject
{
    public partial class LoginForm : Form
    {
        public Point mouseLocation;

        public string connectionString;
        public bool userExist = false;
        CrudOperationManager crud = CrudOperationManager.GetInstance();

        public LoginForm()
        {
            InitializeComponent();
            EventHandlers();
            CheckIfUserAlreadyExist();
            txtServer_Setup.Text = GetMachineName();
            this.FormBorderStyle = FormBorderStyle.None;
            SetRoundedCorners(10);
        }

        private void SetRoundedCorners(int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(this.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(this.Width - radius, this.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, this.Height - radius, radius, radius), 90, 90);

            path.CloseFigure();

            this.Region = new Region(path);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            SetRoundedCorners(10);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pnlTop_MouseDown(object sender, MouseEventArgs e)
        {
            mouseLocation = new Point(-e.X, -e.Y);
        }

        private void pnlTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePose = Control.MousePosition;
                mousePose.Offset(mouseLocation.X, mouseLocation.Y);
                Location = mousePose;
            }
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            mouseLocation = new Point(-e.X, -e.Y);
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePose = Control.MousePosition;
                mousePose.Offset(mouseLocation.X, mouseLocation.Y);
                Location = mousePose;
            }

        }

        public void EventHandlers()
        {
            this.btnLogin_Login.Click += btnLogin_LoginForm_Click;
            this.tbControlLogin_Login.SelectedIndexChanged += SelectLogin;
            this.btnSetup_Setup.Click += ValidateFirstDatabaseCreation;
        }

        public void SelectLogin(object sender, EventArgs e)
        {
            if (tbControlLogin_Login.SelectedIndex == 1 && !userExist) // CHange to 1 Later
            {
                MessageBox.Show("Please Setup a Database First", "Warning");
                tbControlLogin_Login.SelectedIndex = 0;
                return;
            }
            if(tbControlLogin_Login.SelectedIndex == 0 && userExist)
            {
                tbControlLogin_Login.SelectedIndex = 1;
            }

        }





        /*
         *  Login System Process ~ SerenicuS
         */

        /*
         *  HUGE REMINDER: 
         *  THis will be overhauled to make sure that when the user uses this system the first time, it needs to create its own database 
         *  But can reuse the same scripts in the Setting Create Database or I could find something different? Will change this later on ~ SerenicuS
         *  
         *  Connect to the master instead of a already created database to ensure smoothness and scalability. 
         *  Questions:
         *  What about the admin/admin? We are going to add that in creating a new database before they migrate which we already have.
         *  In order to do that, they need to create a database first then create a credential before they log in.
         * 
         * 
         * Reminder: Currently WOrking on this...
         */

        private void CheckIfUserAlreadyExist()
        {
            connectionString = DatabaseCredentials();
            DatabaseManager db = new DatabaseManager();
            if (db.CheckSkipDatabase(connectionString))
            {
                userExist = true;
                tbControlLogin_Login.SelectedIndex = 1;
                
            }
            
        }
        private void btnLogin_LoginForm_Click(object sender, EventArgs e)
        {
            
            if (ValidateLoginCredentials(txtUsername_LoginForm.Text, txtPassword_LoginForm.Text))
            {
               

                MainForm df = new MainForm(txtUsername_LoginForm.Text, connectionString);
                Bridge bridge = Bridge.GetInstance();
                bridge.SetConnectionString(connectionString);
                crud.SetUserType(txtUsername_LoginForm.Text,GetUserType(txtUsername_LoginForm.Text, DatabaseCredentials()));
                df.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Incorrect Username or Password, please try again.", "Login Error");
                
            }
           
        }


        public void ValidateFirstDatabaseCreation(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtDatabase_Setup.Text))
            {
                MessageBox.Show("Database is Empty", "Warning");
                return;
            }
            if (String.IsNullOrEmpty(txtUsername_Setup.Text))
            {
                MessageBox.Show("Username is Empty", "Warning");
                return;
            }
            if (String.IsNullOrEmpty(txtPassword_Setup.Text))
            {
                MessageBox.Show("Password is Empty", "Warning");
                return;
            }

            CreateFirstDatabase(txtUsername_Setup.Text, txtPassword_Setup.Text);

        }

        public void CreateFirstDatabase(string username, string password)
        {
            string newDatabaseName = txtDatabase_Setup.Text;

            // Validate that the database name is not empty
            if (string.IsNullOrWhiteSpace(newDatabaseName))
            {
                MessageBox.Show("Database name cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the method if the name is invalid
            }

            // Validate that the database name only contains alphanumeric characters
            if (!IsValidDatabaseName(newDatabaseName))
            {
                MessageBox.Show("Database name must contain only alphanumeric characters (a-zA-Z0-9).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the method if the name is invalid
            }



            try
            {
                DatabaseManager dbManager = new DatabaseManager();
                connectionString = DatabaseCredentials();
                dbManager.CreateNewDatabase(newDatabaseName, connectionString);
               

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while creating the database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!userExist)
            {
                InjectUser(username, password, connectionString);
            }
        }
        private bool IsValidDatabaseName(string name)
        {
            // Regex to check if the name contains only letters (a-z, A-Z) and digits (0-9)
            return System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z0-9]+$");
        }


        public bool ValidateLoginCredentials(string username, string password)
        {
            bool isValidLogin = false;

            connectionString = DatabaseCredentials();

          
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("ValidateUserLogin", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                        
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                       
                        SqlParameter outputParam = new SqlParameter("@IsValid", System.Data.SqlDbType.Bit)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);

                       
                        command.ExecuteNonQuery();

                        
                        isValidLogin = Convert.ToBoolean(outputParam.Value);

                        
                    }
                }
            }
            catch (Exception ex)
            {
           
                MessageBox.Show("Error: " + ex.Message, "Login Error");
            }

            return isValidLogin;
        }

        public void InjectUser(string username, string password, string connectionString)
        {
            try
            {
                DatabaseManager injectUser = new DatabaseManager();

                injectUser.InjectFirstUser(connectionString, username, password);
                CheckIfUserAlreadyExist();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Injecting User Failed: {ex}");
            }
        }

        private static String DatabaseCredentials()
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = Environment.MachineName,
                InitialCatalog = "master",
                TrustServerCertificate = true,
                IntegratedSecurity = true
            };

            return builder.ConnectionString;

        }

        public string GetUserType(string paramUserName, string connectionString)
        {
            string userType;
           using(SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetUserTypeByUsername", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", paramUserName);

                    conn.Open();

                    userType = cmd.ExecuteScalar()?.ToString();

                    return userType;
                }
            }
        }

        private string GetMachineName()
        {
            return Environment.MachineName;
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {

        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtUsername_LoginForm_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
