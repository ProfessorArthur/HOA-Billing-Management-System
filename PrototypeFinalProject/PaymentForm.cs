using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;

namespace PrototypeFinalProject
{
    public partial class PaymentForm : Form
    {
        public Point mouseLocation;
        private static PaymentForm _instance;
        CrudOperationManager crud = CrudOperationManager.GetInstance();
        private string operationMethod;
        private string databaseName;
        private int homeowner = 0;
        private int property = 0;

        public PaymentForm()
        {
            InitializeComponent();
            SetEventHandlers();
            this.FormBorderStyle = FormBorderStyle.None;
            SetRoundedCorners(10);
        }



        /*
         *  EVENTS( NOW REVISED)
         */
        public void ControlHomeownerPaymentForm(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton.Text == "Next") 
            {
                ProcessHomeowner(operationMethod);
               
            }

            if (clickedButton.Text == "Confirm")
            {
                ProcessHomeowner(operationMethod);

            }

            // CHANGE IT BACK LATER DEBUGGING PURPOSES
            /*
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
             */
        }


        /*
         *  THE PROCESS WHERE INSERT AND UPDATE HAPPENS.
         */

        private bool UserNumberSanitation(string stringNumber)
        {
            float finalFloat;

            if(!float.TryParse(stringNumber, out finalFloat))
            {              
                return true;
            }

            return false; // Return false if it is not an invalid input
        }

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

                // TO SYNC THE OPERATION In InsertFullQuery
                /*
                 *  UNDER CONSTRUCTION! DUE TO THE REVISION OF GUI MECHANICS OF HOMEOWNERS.
                 */

                /*
                 
                if (UserNumberSanitation(txtLotSize_PaymentForm.Text))
                {
                    MessageBox.Show("UserNumberSanitation Error - The User entered non-numerical in the Lot Size textbox", "Error");
                    return;
                }

                if (UserNumberSanitation(txtBoxMembershipFee_PaymentForm.Text))
                {
                    MessageBox.Show("UserNumberSanitation Error - The User entered non-numerical in the Membership textbox", "Error");
                    return;
                }

                if (UserNumberSanitation(txtBoxHoaMonthly_PaymentForm.Text))
                {
                    MessageBox.Show("UserNumberSanitation Error - The User entered non-numerical in the Hoa Monthly textbox", "Error");
                    return;
                }

                if (UserNumberSanitation(txtBoxBalance_PaymentForm.Text))
                {
                    MessageBox.Show("UserNumberSanitation Error - The User entered non-numerical in the Balance textbox", "Error");
                    return;
                }

                if (UserNumberSanitation(txtBoxNOMonths_PaymentForm.Text))
                {
                    MessageBox.Show("UserNumberSanitation Error - The User entered non-numerical in the No Of Months textbox", "Error");
                    return;
                }

                // Putting it like this to debug, will restore it later after.
                 */



                InsertFullQuery(
                    txtName_PaymentForm.Text,
                    txtNumber_PaymentForm.Text,
                    txtEmail_PaymentForm.Text,
                    txtBlock_PaymentForm.Text,
                    txtLot_PaymentForm.Text,
                    txtLotSize_PaymentForm.Text,
                    txtStreet_PaymentForm.Text,
                    date_PaymentForm.Value,
                    txtBoxRemarkStatus_PaymentForm.Text,
                    txtBoxRenterAssume_PaymentForm.Text,
                    txtBoxTieUp_PaymentForm.Text,
                    txtBoxIssuesAndConcern_PaymentForm.Text,
                    txtBoxRecentPayment_PaymentForm.Text,
                    txtBoxMembershipFee_PaymentForm.Text,
                    txtBoxHoaMonthly_PaymentForm.Text,
                    txtBoxBalance_PaymentForm.Text,
                    txtBoxNOMonths_PaymentForm.Text,
                    dateTimeLastPayment_PaymentForm.Value);
            }
            else
            {
                return;
            }
        }


        private void InsertFullQuery(
            string name,
            string phoneNumber,                
            string email,   
            
            string block,
            string lot,
            string lotSize,
            string street,
            DateTime? dateOfTurnOver,

            string remarkStatus,
            string renterAssumeStatus,                                                                                                          
            string tieUpStatus,            
            string issuesAndConcern,  
            
            string recentPayment,
            string membershipFee,
            string hoaMonthly,             
            string balance,               
            string noOfMonths,                   
            DateTime? lastPaymentDate)
        {
            /*
             *  TESTED HERE
             */

            PassConnectionStringToCrudOperation();
            if (operationMethod == "ADD USER")
            {
                /*
                 *  GOING TO CrudOperationManager
                 */
                crud.ProcessInsertHomeowner(name, phoneNumber, email);                          
                return;
            }

            if (operationMethod == "UPDATE USER")
            {
                crud.ProcessUpdateHomeowner(homeowner, name, phoneNumber, email);
                return;
            }

            if (operationMethod == "ADD PROPERTY")
            {
                /*
                   * GOING TO CrudOperationManager
                 */
                crud.ProcessInsertProperty(name, block, lot, lotSize, street, dateOfTurnOver);
                crud.ProcessInsertPropertyStatus(name, remarkStatus, renterAssumeStatus, tieUpStatus, issuesAndConcern);
                return;
            }

            if (operationMethod == "UPDATE PROPERTY")
            {
                crud.ProcessUpdateProperty(name, block, lot, lotSize, street, dateOfTurnOver);
                crud.ProcessUpdatePropertyStatus(name, remarkStatus, renterAssumeStatus, tieUpStatus, issuesAndConcern);
                return;
            }


            if (operationMethod == "ADD PAYMENT")
            {

                crud.ProcessInsertPayment(name, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
                return;
            }

            if (operationMethod == "UPDATE PAYMENT")
            {

                crud.ProcessUpdatePayment(name, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
                return;
            }

        }
                         
        private float StringToFloat(string stringFloat)
        {
            float num = float.Parse(stringFloat);

            return num;
        }

        private string ToNullValues(string paramIsNull) // To return a null in sql if there is no stored information
        {
            if (string.IsNullOrEmpty(paramIsNull))
            {
                return DBNull.Value.ToString();
            }

            return paramIsNull;

        }

        private int StringToInt(string stringNum)
        {
            int num = int.Parse(stringNum);

            return num;                       
        }

        private object ToNullDateTime(DateTime? paramIsDate) // To return null or value in DateTime Objects
        {
            if (!paramIsDate.HasValue)
            {
                return DBNull.Value;
            }
            return paramIsDate.Value;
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
            ResetTxtBox();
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
                            if (reader.Read())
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

                                // Property Status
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

                                // Property and Homeowner IDs
                                property = Convert.ToInt32(reader["property_id"]);
                                homeowner = Convert.ToInt32(reader["homeowner_id"]);

                                
                            }
                            DisableHomeownerAndPropertyForInsertPayment();
                        }



                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Fetching Homeowner Error: FetchExistingHomeownerFullDetails - {ex}", "Error");
                    }
                }

            }
        }

        public void ResetTxtBox()
        {
            // Clear the fields
            txtName_PaymentForm.Clear();
            txtNumber_PaymentForm.Clear();
            txtEmail_PaymentForm.Clear();

            // Reset Property Information
            txtBlock_PaymentForm.Clear();
            txtLotSize_PaymentForm.Clear();
            txtStreet_PaymentForm.Clear();
            date_PaymentForm.Value = DateTime.Now;
            txtLot_PaymentForm.Clear();

            // Reset Property Status
            txtBoxRemarkStatus_PaymentForm.Clear();
            txtBoxIssuesAndConcern_PaymentForm.Clear();
            txtBoxTieUp_PaymentForm.Clear();
            txtBoxRenterAssume_PaymentForm.Clear();

            // Reset Payments
            txtBoxRecentPayment_PaymentForm.Clear();
            txtBoxMembershipFee_PaymentForm.Clear();
            txtBoxHoaMonthly_PaymentForm.Clear();
            txtBoxBalance_PaymentForm.Clear();
            txtBoxNOMonths_PaymentForm.Clear();
            dateTimeLastPayment_PaymentForm.Value = DateTime.Now;

            // Enable the fields after clearing
            txtName_PaymentForm.Enabled = true;
            txtNumber_PaymentForm.Enabled = true;
            txtEmail_PaymentForm.Enabled = true;

            // Enable Property Information
            txtBlock_PaymentForm.Enabled = true;
            txtLotSize_PaymentForm.Enabled = true;
            txtStreet_PaymentForm.Enabled = true;
            date_PaymentForm.Enabled = true;
            txtLot_PaymentForm.Enabled = true;

            // Enable Property Status
            txtBoxRemarkStatus_PaymentForm.Enabled = true;
            txtBoxIssuesAndConcern_PaymentForm.Enabled = true;
            txtBoxTieUp_PaymentForm.Enabled = true;
            txtBoxRenterAssume_PaymentForm.Enabled = true;

            // Enable Payments
            txtBoxRecentPayment_PaymentForm.Enabled = true;
            txtBoxMembershipFee_PaymentForm.Enabled = true;
            txtBoxHoaMonthly_PaymentForm.Enabled = true;
            txtBoxBalance_PaymentForm.Enabled = true;
            txtBoxNOMonths_PaymentForm.Enabled = true;
            dateTimeLastPayment_PaymentForm.Enabled = true;

        }



        public void FetchHomeownerDetails(int homeowner_id, string database)
        {
            string connectionString = DatabaseCredentials();
            ResetTxtBox();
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
                                property = Convert.ToInt32(reader["property_id"]);
                                homeowner = Convert.ToInt32(reader["homeowner_id"]);
                            }
                        }

                        /*
                         *  THIS IS TEMPORARY FOR NOW 
                         */
                        if (operationMethod == "UPDATE USER")
                        {
                            DisablePropertyAndPaymentForInsertHomeowner();
                        }
                        else
                        {
                            DisablePaymentFormFieldsForInsertProperty();
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Fetching Homeowner Error: FetchHomeownerDetails - {ex}", "Error");
                    }
                }

            }
        }

       

        public void FetchHomeownerWithoutPayment(int homeowner_id, string database)
        {
            string connectionString = DatabaseCredentials();
            ResetTxtBox();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetHomeownerPropertyDetails", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add the parameters
                    cmd.Parameters.AddWithValue("@database_name", database);
                    cmd.Parameters.AddWithValue("@homeowner_id", homeowner_id);
                    cmd.Parameters.AddWithValue("@property_id", FetchPropertyId(homeowner_id)); // Needs to be changed because it is not good enough we need to handle 1 per table, not everything at once.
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

                                //Property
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

                                property = Convert.ToInt32(reader["property_id"]);
                                homeowner = Convert.ToInt32(reader["homeowner_id"]);


                         
                            }

                           if(operationMethod == "UPDATE PROPERTY")
                            {
                                DisablePaymentFormFieldsForInsertProperty();
                            }
                            else
                            {
                                DisableHomeownerAndPropertyForInsertPayment();
                            }
                                
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Fetching Homeowner Error: FetchHomeownerWithoutPayment - {ex}", "Error");
                    }
                }

            }
        }


        public void DisablePaymentFormFieldsForInsertProperty() // THIS IS DISABLING THE PAYMENTFORM Not the Payment "FORM"
        {
            txtName_PaymentForm.Enabled = false;
            txtNumber_PaymentForm.Enabled = false;
            txtEmail_PaymentForm.Enabled = false;

            txtBoxRecentPayment_PaymentForm.Enabled = false;
            txtBoxMembershipFee_PaymentForm.Enabled = false;
            txtBoxHoaMonthly_PaymentForm.Enabled = false;
            txtBoxBalance_PaymentForm.Enabled = false;
            txtBoxNOMonths_PaymentForm.Enabled = false;
            dateTimeLastPayment_PaymentForm.Enabled = false;


        }

        public void DisablePropertyAndPaymentForInsertHomeowner() // THIS IS DISABLING THE PAYMENTFORM Not the Payment "FORM"
        {
            
            txtBoxRecentPayment_PaymentForm.Enabled = false;
            txtBoxMembershipFee_PaymentForm.Enabled = false;
            txtBoxHoaMonthly_PaymentForm.Enabled = false;
            txtBoxBalance_PaymentForm.Enabled = false;
            txtBoxNOMonths_PaymentForm.Enabled = false;
            dateTimeLastPayment_PaymentForm.Enabled = false;

            txtBlock_PaymentForm.Enabled = false;
            txtLotSize_PaymentForm.Enabled = false;
            txtStreet_PaymentForm.Enabled = false;
            date_PaymentForm.Enabled = false;
            txtLot_PaymentForm.Enabled = false;
            txtBoxRemarkStatus_PaymentForm.Enabled = false;
            txtBoxIssuesAndConcern_PaymentForm.Enabled = false;
            txtBoxTieUp_PaymentForm.Enabled = false;
            txtBoxRenterAssume_PaymentForm.Enabled = false;


        }

        public void DisableHomeownerAndPropertyForInsertPayment() // THIS IS DISABLING THE PAYMENTFORM Not the Payment "FORM"
        {
            // Homeowners
            txtName_PaymentForm.Enabled = false;
            txtNumber_PaymentForm.Enabled = false;
            txtEmail_PaymentForm.Enabled = false;

            //Property
            txtBlock_PaymentForm.Enabled = false;
            txtLotSize_PaymentForm.Enabled = false;
            txtStreet_PaymentForm.Enabled = false;
            date_PaymentForm.Enabled = false;
            txtLot_PaymentForm.Enabled = false;

            //Property Status
            txtBoxRemarkStatus_PaymentForm.Enabled = false;
            txtBoxIssuesAndConcern_PaymentForm.Enabled = false;
            txtBoxTieUp_PaymentForm.Enabled = false;
            txtBoxRenterAssume_PaymentForm.Enabled = false;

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

        public void SetPropertyId(int paramPropertyId) // New one, needs to change later on to correctly pick the property
        {
            property = paramPropertyId;
        }



        /*
         *  MISC
         */

        /*
         *   if (operationMethod == "INSERT USER")
            {
                ProcessInsertHomeowner(name, phoneNumber, email);
                ProcessInsertProperty(name, block, lot, lotSize, street, dateOfTurnOver);
                ProcessInsertPropertyStatus(name, remarkStatus, renterAssumeStatus, tieUpStatus, issuesAndConcern);
                ProcessInsertPayment(name, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
            }

            if (operationMethod == "UPDATE USER") 
            {
                ProcessUpdateHomeowner(name, phoneNumber, email);
                ProcessUpdateProperty(name, block, lot, lotSize, street, dateOfTurnOver);
                ProcessUpdatePropertyStatus(name, remarkStatus, renterAssumeStatus, tieUpStatus, issuesAndConcern);
                ProcessUpdatePayment(name, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
            }

            if(operationMethod == "DELETE USER")
            {

            }


            if (operationMethod == "ADD PROPERTY")
            {               
                ProcessInsertProperty(name, block, lot, lotSize, street, dateOfTurnOver);
                ProcessInsertPropertyStatus(name, remarkStatus, renterAssumeStatus, tieUpStatus, issuesAndConcern);             
            }

            if (operationMethod == "UPDATE PROPERTY")
            {                
                ProcessUpdateProperty(name, block, lot, lotSize, street, dateOfTurnOver);
                ProcessUpdatePropertyStatus(name, remarkStatus, renterAssumeStatus, tieUpStatus, issuesAndConcern);              
            }

            if (operationMethod == "DELETE PROPERTY")
            {

            }

            if (operationMethod == "ADD PAYMENT")
            {
                
                ProcessInsertPayment(name, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
            }

            if (operationMethod == "UPDATE PAYMENT")
            {
               
                ProcessUpdatePayment(name, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
            }

            if (operationMethod == "DELETE PAYMENT")
            {

            }
         */
     
        public static PaymentForm GetInstance(string info = null)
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
            this.printDocument_PaymentForm.Click += PrintHomeowner;
        }

        public void PrintHomeowner(object sender, EventArgs e)
        {            
            PrinterManagement print = new PrinterManagement("Bullzip PDF Printer"); // Change the name later on
            print.Print(FetchHomeownerToPrint());

        }

        public string FetchHomeownerToPrint() // Printing process
        {
            StringBuilder detailsBuilder = new StringBuilder();

            detailsBuilder.AppendLine("=== Homeowner Details ===");
            detailsBuilder.AppendLine($"Name: {txtName_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Contact Number: {txtNumber_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Email: {txtEmail_PaymentForm.Text}");

            detailsBuilder.AppendLine("\n=== Property Details ===");
            detailsBuilder.AppendLine($"Block: {txtBlock_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Lot: {txtLot_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Street: {txtStreet_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Lot Size: {txtLotSize_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Date of Turn Over: {date_PaymentForm.Value.ToShortDateString()}");

            detailsBuilder.AppendLine("\n=== Property Status ===");
            detailsBuilder.AppendLine($"Remarks Status: {txtBoxRemarkStatus_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Issues and Concerns: {txtBoxIssuesAndConcern_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Tie-Up Centralized: {txtBoxTieUp_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Remarks Renter Assume: {txtBoxRenterAssume_PaymentForm.Text}");

            detailsBuilder.AppendLine("\n=== Payment Details ===");
            detailsBuilder.AppendLine($"Recent Payment: {txtBoxRecentPayment_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Membership Fee: {txtBoxMembershipFee_PaymentForm.Text}");
            detailsBuilder.AppendLine($"HOA Monthly: {txtBoxHoaMonthly_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Balance: {txtBoxBalance_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Number of Months: {txtBoxNOMonths_PaymentForm.Text}");
            detailsBuilder.AppendLine($"Last Payment Date: {dateTimeLastPayment_PaymentForm.Value.ToShortDateString()}");

            detailsBuilder.AppendLine("\n=== Database Name ===");
            detailsBuilder.AppendLine($"FROM: {databaseName}");

            return detailsBuilder.ToString();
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

        public void PassConnectionStringToCrudOperation()
        {
            crud.SetConnectionCredentials(DatabaseCredentials(), databaseName); // Still working, why is it being passed like a blunt though? This is getting confusing.
            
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
