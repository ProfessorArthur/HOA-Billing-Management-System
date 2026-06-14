using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PrototypeFinalProject
{
    public partial class ManageHomeowner : Form
    {
        public Point mouseLocation;
        private static ManageHomeowner _instance;
        private string operationMethod;
        private string databaseName;
        private int homeowner = 0;
        private int property = 0;

        public ManageHomeowner()
        {
            InitializeComponent();
            SetEventHandlers();
            this.FormBorderStyle = FormBorderStyle.None;
            SetRoundedCorners(10);
        }

        /*
         *  EVENTS
         */
        public void ControlHomeownerPaymentForm(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            
            if (clickedButton.Text == "Next")
            {
                tbControlPaymentForm_PaymentForm.SelectedIndex += 1;
            }
            else if (clickedButton.Text == "Confirm")
            {
                ProcessOperationMethod();
            }
            else if (clickedButton.Text == "Back")
            {
                tbControlPaymentForm_PaymentForm.SelectedIndex -= 1;
            }
            else
            {
                MessageBox.Show("Homeowner Process Error: NextHomeownerForm - Invalid Button", "Error");
            }
        }

       
        /*
         *  THE PROCESS WHERE INSERT AND UPDATE HAPPENS.
         */
        private void ProcessHomeowner(string operation)
        {
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to {operation} these values?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {

                DateTime? parsedDate = null;
                if (date_PaymentForm.Value != null && date_PaymentForm.Value != DateTime.MinValue)
                {
                    parsedDate = date_PaymentForm.Value;
                }

                float convertFloat = 0;

                if (!float.TryParse(txtLotSize_PaymentForm.Text, out convertFloat))
                {
                    MessageBox.Show("Invalid lot size entered. Please check the input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                StartCrudOperationProcessHomeowner(operation,txtName_PaymentForm.Text, txtNumber_PaymentForm.Text, txtEmail_PaymentForm.Text);
                StartCrudOperationProcessProperty(operation, txtName_PaymentForm.Text, txtBlock_PaymentForm.Text, convertFloat, txtStreet_PaymentForm.Text, parsedDate, txtLot_PaymentForm.Text);
                /*
                 * INSERT INTO Property_Status (property_id, remarks_status, issues_and_concerns, tie_up_centralized, remarks_renter_assume)
                    VALUES (@property_id, @remarks_status, @issues_and_concerns, @tie_up_centralized, @remarks_renter_assume);
                 */
                float convertMembership, convertHoa, convertBalance;
                int convertNoOfMonths;
                if (!float.TryParse(txtBoxMembershipFee_PaymentForm.Text, out convertMembership))
                {
                    MessageBox.Show("Invalid membership fee entered. Please check the input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!float.TryParse(txtBoxHoaMonthly_PaymentForm.Text, out convertHoa))
                {
                    MessageBox.Show("Invalid Hoa Monthly entered. Please check the input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!float.TryParse(txtBoxBalance_PaymentForm.Text, out convertBalance))
                {
                    MessageBox.Show("Invalid Balance entered. Please check the input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(txtBoxNOMonths_PaymentForm.Text, out convertNoOfMonths))
                {
                    MessageBox.Show("Invalid No Of Months entered. Please check the input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime? parsedLastPayment = null;
                if (date_PaymentForm.Value != null && date_PaymentForm.Value != DateTime.MinValue)
                {
                    parsedLastPayment = dateTimeLastPayment_PaymentForm.Value;
                }

                StartCrudOperationProcessPropertyStatus(operation, txtName_PaymentForm.Text, txtBoxRemarkStatus_PaymentForm.Text, txtBoxRenterAssume_PaymentForm.Text, txtBoxTieUp_PaymentForm.Text, txtBoxIssuesAndConcern_PaymentForm.Text);
                // private void StartCrudOperationInsertPayment(string name, string recentPayment, decimal membershipFee, decimal hoaMonthly, decimal balance, int noOfMonths, DateTime? lastPayment)
                StartCrudOperationProcessPayment(operation, txtName_PaymentForm.Text, txtBoxRecentPayment_PaymentForm.Text, convertMembership, convertHoa, convertBalance, convertNoOfMonths, parsedLastPayment);
            }
            else
            {
                return;
            }


        }

        private void StartCrudOperationProcessHomeowner(string operation, string paramName, string paramNumber, string paramEmail)
        {
            string selectedDatabase = databaseName; // Get the selected database name
            string name = paramName;
            string contactNo = paramNumber;
            string email = paramEmail;

            string connectionString = DatabaseCredentials();
            using (SqlConnection insertHomeowner = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand($"{operation}Homeowner", insertHomeowner);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                if (homeowner != 0)
                {
                    cmd.Parameters.AddWithValue("@HomeownerId", homeowner);
                }
                cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@ContactNo", contactNo);
                cmd.Parameters.AddWithValue("@Email", email);



                try
                {
                    insertHomeowner.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Insert New Homeowner Error: StartCrudOperationProcessHomeowner - " + ex.Message, "Error");
                    return;
                }
            }
        }

        private void StartCrudOperationProcessProperty(string operation, string name, string paramBlock, float paramLotSize, string paramStreet, DateTime? paramDate, string paramLot)
        {
            string selectedDatabase = databaseName;
            string block = paramBlock;
            float lotSize = paramLotSize;
            string street = paramStreet;
            DateTime? date = paramDate;
            string lot = paramLot;
            string connectionString = DatabaseCredentials();
            using (SqlConnection insertProperty = new SqlConnection(connectionString))
            {
                insertProperty.Open();
                SqlCommand cmd = new SqlCommand($"{operation}Property", insertProperty); // not using "using"
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                if (property != 0)
                {
                    cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                    cmd.Parameters.AddWithValue("@PropertyId", property);
                    cmd.Parameters.AddWithValue("@Block", block);
                    cmd.Parameters.AddWithValue("@LotSize", lotSize);
                    cmd.Parameters.AddWithValue("@Street", street);
                    cmd.Parameters.AddWithValue("@DateOfTurnOver", date);
                    cmd.Parameters.AddWithValue("@lot", lot);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                    cmd.Parameters.AddWithValue("@HomeownerId", CheckIfHomeownerExists(name));
                    cmd.Parameters.AddWithValue("@Block", block);
                    cmd.Parameters.AddWithValue("@LotSize", lotSize);
                    cmd.Parameters.AddWithValue("@Street", street);
                    cmd.Parameters.AddWithValue("@DateOfTurnOver", date);
                    cmd.Parameters.AddWithValue("@lot", lot);
                }
            
             


                try
                {

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data inserted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Insert New Property Error: StartCrudOperationProcessProperty - " + ex.Message, "Error");
                }


            }

        }
        //txtBoxRemarkStatus_PaymentForm.Text, txtBoxRenterAssume_PaymentForm.Text,
        //txtBoxTieUp_PaymentForm.Text, txtBoxIssuesAndConcern_PaymentForm.Text
        private void StartCrudOperationProcessPropertyStatus(string operation, string name, string paramRemark, string renters, string paramTieUp, string paramIssuesAndConcerns)
        {
      
            string selectedDatabase = databaseName;
            string connectionString = DatabaseCredentials();
                
            using (SqlConnection insertPropertyStatus = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand($"{operation}PropertyStatus", insertPropertyStatus))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    /*
                     *  @property_id INT,
                        @remarks_status VARCHAR(100),
                        @issues_and_concerns TEXT,
                        @tie_up_centralized VARCHAR(100),
                        @remarks_renter_assume VARCHAR(100)
                     */
                    /*
                     *   @DatabaseName NVARCHAR(100),
                            @PropertyId INT,   -- PropertyId to identify the property
                            @RemarksStatus VARCHAR(100),
                            @issues_and_concerns TEXT,
                            @TieUpCentralized VARCHAR(100),
                            @RemarksRenterAssume VARCHAR(100)
                     */
                    if (property != 0)
                    {
                        cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                        cmd.Parameters.AddWithValue("@PropertyId", property);
                        cmd.Parameters.AddWithValue("@RemarksStatus", paramRemark);
                        cmd.Parameters.AddWithValue("@issues_and_concerns", paramIssuesAndConcerns);
                        cmd.Parameters.AddWithValue("@TieUpCentralized", paramTieUp);
                        cmd.Parameters.AddWithValue("@RemarksRenterAssume", renters);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                        cmd.Parameters.AddWithValue("@property_id", FetchPropertyId(CheckIfHomeownerExists(name)));
                        cmd.Parameters.AddWithValue("@remarks_status", paramRemark);
                        cmd.Parameters.AddWithValue("@issues_and_concerns", paramIssuesAndConcerns);
                        cmd.Parameters.AddWithValue("@tie_up_centralized", paramTieUp);
                        cmd.Parameters.AddWithValue("@remarks_renter_assume", renters);
                    }

                       
                    try
                    {
                        insertPropertyStatus.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data inserted successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Insert New Property Status Error: StartCrudOperationInsertPropertyStatus - " + ex.Message, "Error");
                    }
                }
            }
        }

        private void StartCrudOperationProcessPayment(string operation, string name, string recentPayment, float membershipFee, float hoaMonthly, float balance, int noOfMonths, DateTime? lastPayment)
        {
            string selectedDatabase = databaseName;  // Database name that you want to insert data into
            string connectionString = DatabaseCredentials();

            using (SqlConnection insertPayment = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand($"{operation}Payment", insertPayment))
                {
                    insertPayment.Open();
                    cmd.CommandType = CommandType.StoredProcedure;


                  

                 
                    /*
                   *  @DatabaseName NVARCHAR(100),
                      @HomeownerId INT,  -- HomeownerId to identify the homeowner's payment record
                      @PropertyId INT,   -- PropertyId to identify the specific payment record for the property
                      @RecentPayment VARCHAR(40) = NULL,
                      @MembershipFee DECIMAL(10, 2),
                      @HoaMonthly DECIMAL(10, 2),
                      @Balance DECIMAL(10, 2),
                      @NoOfMonths INT,
                      @LastPayment DATE = NULL
                   */
                    // Pass parameters to the stored procedure

                    if (property != 0 || homeowner != 0)
                    {
                        cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);  // P
                        cmd.Parameters.AddWithValue("@PropertyId", property);
                        cmd.Parameters.AddWithValue("@HomeownerId", homeowner);


                        cmd.Parameters.AddWithValue("@MembershipFee", membershipFee);
                        cmd.Parameters.AddWithValue("@HoaMonthly", hoaMonthly);
                        cmd.Parameters.AddWithValue("@Balance", balance);
                        cmd.Parameters.AddWithValue("@NoOfMonths", noOfMonths);

                        /*
                         *  Note this can be redundant, it needs to be fixed later on.
                         */
                        if (!string.IsNullOrEmpty(recentPayment))
                        {
                            cmd.Parameters.AddWithValue("@RecentPayment", recentPayment);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@RecentPayment", DBNull.Value);  // Handle null value
                        }
                        if (lastPayment.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@LastPayment", lastPayment.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@LastPayment", DBNull.Value);  // Handle null value
                        }


                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(recentPayment))
                        {
                            cmd.Parameters.AddWithValue("@recent_payment", recentPayment);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@recent_payment", DBNull.Value);  // Handle null value
                        }

                        if (lastPayment.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@last_payment", lastPayment.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@last_payment", DBNull.Value);  // Handle null value
                        }
                        cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);  // Pass database name
                        cmd.Parameters.AddWithValue("@homeowner_id", CheckIfHomeownerExists(name));  // Check for homeowner ID
                        cmd.Parameters.AddWithValue("@property_id", FetchPropertyId(CheckIfHomeownerExists(name)));  // Check for property ID
                        cmd.Parameters.AddWithValue("@membership_fee", membershipFee);
                        cmd.Parameters.AddWithValue("@hoa_monthly", hoaMonthly);
                        cmd.Parameters.AddWithValue("@balance", balance);
                        cmd.Parameters.AddWithValue("@no_of_months", noOfMonths);
                    }
               

                    // Handle last_payment
                  

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data inserted successfully!"); // Remove later
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Insert New Property Status Error: StartCrudOperationInsertPayment - " + ex.Message, "Error");
                    }
                }
            }
        }


        /*
         *  FETCH Functions
         */

        public int FetchPropertyId(int homeowner_id)
        {
            string selectedDatabase = databaseName;
            string connectionString = DatabaseCredentials();
            SqlParameter propertyIdParam = new SqlParameter("@property_id", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };


            try
            {
                using (SqlConnection fetchProperty = new SqlConnection(connectionString))
                {
                    fetchProperty.Open();
                    using (SqlCommand cmd = new SqlCommand("FetchPropertyId", fetchProperty))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                        cmd.Parameters.AddWithValue("@homeowner_id", homeowner_id);

                        cmd.Parameters.Add(propertyIdParam);

                        cmd.ExecuteNonQuery();

                        Debug.WriteLine((int)propertyIdParam.Value);
                        return (int)propertyIdParam.Value;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Property Id Error: FetchPropertyId - " + ex.Message, "Error");
                return -1;
            }

        }

        public void FetchExistingHomeownerFullDetails(int homeowner_id, string database)
        {
            string connectionString = DatabaseCredentials();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetHomeownerPropertyDetails", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add the parameters
                    cmd.Parameters.AddWithValue("@database_name", database);
                    cmd.Parameters.AddWithValue("@homeowner_id", homeowner_id);
                    cmd.Parameters.AddWithValue("@property_id", FetchPropertyId(homeowner_id));
                    connection.Open();

                    try
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Homeowners
                                txtName_PaymentForm.Text = reader["name"].ToString();
                                txtNumber_PaymentForm.Text = reader["contact_no"].ToString();
                                txtEmail_PaymentForm.Text = reader["email"].ToString();

                                // Properties
                                txtBlock_PaymentForm.Text = reader["block"].ToString();
                                txtLotSize_PaymentForm.Text = reader["lot_size"].ToString();
                                txtStreet_PaymentForm.Text = reader["street"].ToString();
                                date_PaymentForm.Value = Convert.ToDateTime(reader["date_of_turn_over"]);
                                txtLot_PaymentForm.Text = reader["lot"].ToString();

                                //Property Status
                                txtBoxRemarkStatus_PaymentForm.Text = reader["remarks_status"].ToString();
                                txtBoxIssuesAndConcern_PaymentForm.Text = reader["issues_and_concerns"].ToString();                  
                                txtBoxTieUp_PaymentForm.Text = reader["tie_up_centralized"].ToString();
                                txtBoxRenterAssume_PaymentForm.Text = reader["remarks_renter_assume"].ToString();

                                // Payments
                                txtBoxRecentPayment_PaymentForm.Text = reader["recent_payment"].ToString();                         
                                txtBoxMembershipFee_PaymentForm.Text = reader["membership_fee"].ToString();
                                txtBoxHoaMonthly_PaymentForm.Text = reader["hoa_monthly"].ToString();
                                txtBoxBalance_PaymentForm.Text = reader["balance"].ToString();
                                txtBoxNOMonths_PaymentForm.Text = reader["no_of_months"].ToString();
                                dateTimeLastPayment_PaymentForm.Value = Convert.ToDateTime(reader["last_payment"]);

                                property = Convert.ToInt32(reader["property_id"]);
                                homeowner = Convert.ToInt32(reader["homeowner_id"]);
                            }
                        }


                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Fetching Homeowner Error: FetchExistingHomeownerFullDetails - {ex}", "Error");
                    }
                }

            }
        }

        /*
         * Conditional Functions
         */

        public int CheckIfHomeownerExists(string homeownerName)
        {
            string selectedDatabase = databaseName;
            string connectionString = DatabaseCredentials();
            // Declare an output parameter to hold the homeowner_id
            SqlParameter homeownerIdParam = new SqlParameter("@homeowner_id", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            using (SqlConnection checkExist = new SqlConnection(connectionString))
            {
                try
                {
                    checkExist.Open();
                    using (SqlCommand cmd = new SqlCommand("CheckIfHomeownerExists", checkExist))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add input parameter for the homeowner's name
                        cmd.Parameters.AddWithValue("@DatabaseName", selectedDatabase);
                        cmd.Parameters.AddWithValue("@homeowner_name", homeownerName);

                        // Add the output parameter for the homeowner_id
                        cmd.Parameters.Add(homeownerIdParam);

                        // Execute the command
                        cmd.ExecuteNonQuery();

                        // Retrieve the output parameter value
                        return (int)homeownerIdParam.Value;  // If no homeowner found, it will be -1
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Check Homeowner Error: CheckIfHomeownerExist - " + ex.Message, "Error");
                    return -1;
                }

            }

        }



        /*
         *  MISC
         */

        public void ProcessOperationMethod()
        {
            if (operationMethod == "INSERT")
            {
                ProcessHomeowner("INSERT");
            }
            else if (operationMethod == "UPDATE")
            {
                ProcessHomeowner("UPDATE");
            }
            else if (operationMethod == "DELETE")
            {

            }
        }

        public static ManageHomeowner GetInstance(string info = null)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new PaymentForm();
            }

            return _instance;
        }

        public static void ShowPaymentForm()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new PaymentForm();
            }
            _instance.Show();
            _instance.BringToFront();


        }

        public void SetEventHandlers()
        {
            this.btnNextHomeowner_PaymentForm.Click += ControlHomeownerPaymentForm;
            this.btnNextProperty_PaymentForm.Click += ControlHomeownerPaymentForm;
            this.btnConfirm_PaymentForm.Click += ControlHomeownerPaymentForm;

            this.btnBackwardProperty_PaymentForm.Click += ControlHomeownerPaymentForm;
            this.btnBackwardPayment_PaymentForm.Click += ControlHomeownerPaymentForm;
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
            Hide();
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

        private void btnCancel_PaymentForm_Click(object sender, EventArgs e)
        {
            Hide();
        }

        public void SetOperationMethod(string paramMethod)
        {
            operationMethod = paramMethod;
        }

        public void SetDatabase(string database)
        {
            databaseName = database;
        }

        public void SetChosenHomeowner(int homeowner_id)
        {
            homeowner = homeowner_id;
        }

        public string GetOperationMethod()
        {
            return operationMethod;
        }


        private void txtName_PaymentForm_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnClear_PaymentForm_Click(object sender, EventArgs e)
        {

        }

        public String DatabaseCredentials()
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = GetMachineName(),
                InitialCatalog = "master",
                TrustServerCertificate = true,
                IntegratedSecurity = true
            };

            return builder.ConnectionString;

        }

        private string GetMachineName()
        {
            return Environment.MachineName;

        }

       
    }
}
