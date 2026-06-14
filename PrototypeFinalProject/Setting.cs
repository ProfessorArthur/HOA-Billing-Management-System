using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace PrototypeFinalProject
{

    /*
     *  For some reason the visual studio would remove the event handlers, so to ease the issue. 
     *  I added this here to just copy and paste it. ~ SerenicuS
     *  
     *  //Event Handlers
        this.btnBrowseExcel_Setting.Click += SearchForExcelFile;
        this.btnCreateNewDatabse_Setting.Click += StartCreatingNewDatabase;
        this.checkBoxShowPass_Setting.CheckedChanged += ShowPassword;
     */
    public partial class Setting : UserControl
    {

        private string filePath;
        private string connectionString;
        private bool isConnectedToDatabase = false; // Same as here
        private bool hasFileChosen = false; // DEBUG Changed et to false later
        private string DatabaseName;
        readonly CrudOperationManager database = CrudOperationManager.GetInstance();
        public Setting()
        {
            InitializeComponent();
            AddListeners();
            connectionString = DatabaseCredentials();
            // connectionString = connectionStringParameter;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            txtBoxServerName_Setting.Text = GetMachineName();

        }

        /*
         *The IDE will remove the event handlers when the component is changed, so its annoying and i am just going to implement event handlers here 
         */
        private void AddListeners()
        {
            btnBrowseExcel_Setting.Click += SearchForExcelFile;
            btnCreateNewDatabse_Setting.Click += StartCreatingNewDatabase;


            btnExcelToDatabase_Setting.Click += ConfirmExcelMigration;

            cboBoxDatabaseList_Setting.Click += FetchExistingDatabase;
            btnRegisterUser_Settings.Click += ValidateRegisterUser;

            cboBoxDatabaseList_Setting.SelectedIndexChanged += SelectExistingDatabase;
        }

        private void Setting_Load(object sender, EventArgs e)
        {

        }

        /*
         *  UI Interaface ~ SerenicuS
         */



        /*
         * Searching for Excel FIle ~ SerenicuS
         */


        private void ConfirmExcelMigration(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to migrate the Excel file data to {DatabaseName}?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                connectionString = DatabaseCredentials(cboBoxDatabaseList_Setting.SelectedItem.ToString());
                StartExcelMigration();
            }
            else
            {
                return;
            }
        }


        private void SearchForExcelFile(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    filePath = openFileDialog.FileName;

                    btnBrowseExcel_Setting.Text = Path.GetFileName(filePath);
                    hasFileChosen = true;



                }
            }
        }

        private DataTable ReadExcelFile(string filePath)
        {
            // Set the license context for EPPlus (if using version 5 or higher)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Initialize a DataTable to hold the Excel data
            DataTable dataTable = new DataTable();

            // Load the Excel file
            using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
            {
                // Get the first worksheet
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                // Add columns to the DataTable based on the first row in Excel
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    string columnName = worksheet.Cells[1, col].Text;
                    dataTable.Columns.Add(columnName);
                }

                // Add rows to the DataTable starting from the second row (row index 2 in Excel)
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++) // Change 1 to 2 to skip header
                {
                    DataRow dataRow = dataTable.NewRow();
                    for (int col = 1; col <= worksheet.Dimension.End.Column; col++) // Change 1 to 2 to skip first column
                    {
                        // Access the correct cell based on row and column indices
                        dataRow[col - 1] = worksheet.Cells[row, col].Text; // Adjust index for dataRow
                    }
                    dataTable.Rows.Add(dataRow);
                }
            }

            return dataTable; // Return the filled DataTable
        }
     
        public void ExecuteQuery(SqlCommand command)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    command.Connection = conn;

                    command.ExecuteNonQuery();
                }
                catch(SqlException ex)
                {
                    if(ex.Number == 2627)
                    {
                        Console.WriteLine("Duplicate entry detected, skipping insertion.");
                        return;
                    }
                }
            }
        }

        public object StringToDate(string paramDate)
        {
            if (DateTime.TryParse(paramDate, out DateTime date))
            {
                return date;
            }

            return DBNull.Value;
        }

        private void StartExcelMigration()
        {
            int homeownerId = 0;
            int propertyId = 0;
            DataTable fetchedData = ReadExcelFile(filePath);

            for (int i = 0; i < fetchedData.Rows.Count; i++)
            {
                DataRow row = fetchedData.Rows[i];

                if (row.ItemArray.All(field => field == DBNull.Value || string.IsNullOrWhiteSpace(field.ToString())))
                    break;

                // Homeowner
                string homeownerName = GetValueOrDefault(row[0]); // HOMEOWNER'S NAME
                homeownerName.ToUpper();
                string contactNo = GetValueOrDefault(row[13]); // CONTACT NO.
                string email = GetValueOrDefault(row[14]); // EMAIL

                // Property               
                string block = GetValueOrDefault(row[1]); // BLOCK
                string lot = GetValueOrDefault(row[2]); // LOT
                string lotSize = GetValueOrDefault(row[3]); // LOT SIZE
                string streetName = GetValueOrDefault(row[5]);
                string dateOfTurnOver = GetValueOrDefault(row[10]);

                // Property Status        
                string remarks_status = GetValueOrDefault(row[4]);
                string issues_and_concerns = GetValueOrDefault(row[16]);
                string remarks_renter_assume = GetValueOrDefault(row[11]);
                string tie_up_centralized = GetValueOrDefault(row[17]);

                // Payments
                string recentPayment = GetValueOrDefault(row[15]);
                decimal membershipFee = ConvertToDecimalSafe(GetValueOrDefault(row[6]));
                decimal hoaMonthly = ConvertToDecimalSafe(GetValueOrDefault(row[7]));
                decimal balance = ConvertToDecimalSafe(GetValueOrDefault(row[8]));
                string noOfMonths = GetValueOrDefault(row[9]);
                string lastPayment = GetValueOrDefault(row[10]);
                // InsertPayment(CheckIfHomeownerExists(homeownerName), FetchPropertyId(CheckIfHomeownerExists(homeownerName)), recentPayment, membershipFee, balance, noOfMonths, lastPayment);

                /*
                 *  Still in progress, i will just temporarily add number to N/A because it  solves that problem of dupes for no reason.
                 */
                if (string.IsNullOrEmpty(homeownerName))
                {
                    homeownerName = $"N/A{i}";    
                    InsertHomeowner(homeownerName, contactNo, email);
                }

            
                else if(CheckIfHomeownerExists(homeownerName) < 0)
                {                                     
                    InsertHomeowner(homeownerName, contactNo, email);                    
                }

                homeownerId = CheckIfHomeownerExists(homeownerName);
              

                // UHH, CHeckIfHomeownerExists and FetchPropertyId is redundant, can we just call homeownerd_id = CheckIfHomeownerExist and Property_Id?.
                InsertProperty(homeownerId, block, lot, lotSize, streetName, dateOfTurnOver);

                propertyId = FetchPropertyId(CheckIfHomeownerExists(homeownerName));

                InsertPropertyStatus(propertyId, remarks_status, issues_and_concerns, remarks_renter_assume, tie_up_centralized);
                InsertPayment(homeownerId, propertyId, recentPayment, membershipFee, hoaMonthly, balance, noOfMonths, lastPayment);

             
            } 
        }

        /*
         *   using(SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@name", homeownerName);
                    cmd.Parameters.AddWithValue("@contact_no", contactNo);
                    cmd.Parameters.AddWithValue("@email", email);


                }

         */

        public void InsertHomeowner(string paramHomeownerName, string paramContactNo, string paramEmail)
        {
            using (SqlCommand cmd = new SqlCommand("InsertHomeowner"))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@name", paramHomeownerName);
                cmd.Parameters.AddWithValue("@contact_no", paramContactNo);
                cmd.Parameters.AddWithValue("@email", paramEmail);

                try
                {
                    ExecuteQuery(cmd);
                }
                catch (SqlException ex)
                {                    
                    MessageBox.Show("Insert Homeowner Error - " + ex.Message, "Error");
                    return;
                    
                }
            }
        }

        /*
         *   string block = GetValueOrDefault(row[1]); // BLOCK
            string lot = GetValueOrDefault(row[2]); // LOT
            string lotSize = GetValueOrDefault(row[3]); // LOT SIZE
            string streetName = GetValueOrDefault(row[5]);
            string dateOfTurnOver = GetValueOrDefault(row[10]);
         */


        public void InsertProperty(int paramHomeownerId, string paramBlock, string paramLot, string paramLotSize, string paramStreetName, string paramDateOfTurnOver)
        {
            using (SqlCommand cmd = new SqlCommand("InsertProperty"))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@homeowner_id", paramHomeownerId);
                cmd.Parameters.AddWithValue("@block", paramBlock);      // Block information
                cmd.Parameters.AddWithValue("@lot", paramLot);          // Lot information
                cmd.Parameters.AddWithValue("@lot_size", paramLotSize); // Lot size information
                cmd.Parameters.AddWithValue("@street", paramStreetName);
                cmd.Parameters.AddWithValue("@date_of_turn_over", StringToDate(paramDateOfTurnOver));

                try
                {
                    ExecuteQuery(cmd);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Insert Property Error - " + ex.Message, "Error");
                    return;

                }
            }
        }

        /*
         *  string remarks_status = GetValueOrDefault(row[15]);
            string issues_and_concerns = GetValueOrDefault(row[16]);
            string remarks_renter_assume = GetValueOrDefault(row[11]);
            string tie_up_centralized = GetValueOrDefault(row[17]);
         */

        public void InsertPropertyStatus(int paramPropertyId, string paramRemarks, string paramIssuesAndConcerns, string paramRentersAssume, string paramTieUpCentralized)
        {
            using (SqlCommand cmd = new SqlCommand("InsertPropertyStatus"))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@property_id", paramPropertyId);
                cmd.Parameters.AddWithValue("@remarks_status", paramRemarks);      // Block information
                cmd.Parameters.AddWithValue("@issues_and_concerns", paramIssuesAndConcerns);// Lot information
                cmd.Parameters.AddWithValue("@remarks_renter_assume", paramRentersAssume);
                cmd.Parameters.AddWithValue("@tie_up_centralized", paramTieUpCentralized); // Lot size information
               

                try
                {
                    ExecuteQuery(cmd);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Insert Property Status Error - " + ex.Message, "Error");
                    return;

                }
            }
        }

        /*
         * 
         *  string recentPayment = GetValueOrDefault(row[4]);
            decimal membershipFee = ConvertToDecimalSafe(GetValueOrDefault(row[6]));
            decimal hoaMonthly = ConvertToDecimalSafe(GetValueOrDefault(row[7]));
            decimal balance = ConvertToDecimalSafe(GetValueOrDefault(row[8]));
            int noOfMonths = GetNumericValueOrDefault(row[9]);
            string lastPayment = GetValueOrDefault(row[10]);          
         */

        public void InsertPayment(int paramHomeownerId, int paramPropertyId, string paramRecentPayment, decimal paramMembershipFee, decimal paramHoaMonthly, decimal paramBalance, string paramNoOfMonths, string paramLastPayment)
        {
            using (SqlCommand cmd = new SqlCommand("InsertPayment"))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@homeowner_id", paramHomeownerId);
                cmd.Parameters.AddWithValue("@property_id", paramPropertyId);
                cmd.Parameters.AddWithValue("@recent_payment", paramRecentPayment);
                cmd.Parameters.AddWithValue("@membership_fee", paramMembershipFee);
                cmd.Parameters.AddWithValue("@hoa_monthly", paramHoaMonthly);
                cmd.Parameters.AddWithValue("@balance", paramBalance);
                cmd.Parameters.AddWithValue("@no_of_months", StringDecimalInt(paramNoOfMonths));
                if (string.IsNullOrEmpty(paramLastPayment))
                {
                    cmd.Parameters.AddWithValue("@last_payment", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@last_payment", StringToDate(paramLastPayment));
                }

                try
                {
                    ExecuteQuery(cmd);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Insert Property Status Error - " + ex.Message, "Error");
                    return;

                }
            }
        }

        private float StringToFloat(string stringFloat)
        {
            float num = float.Parse(stringFloat);

            return num;
        }

        private object ToNullValues(string paramIsNull) // To return a null in sql if there is no stored information
        {
            if (string.IsNullOrEmpty(paramIsNull))
            {
                return DBNull.Value;
            }

            return paramIsNull;

        }

        private int StringToInt(string stringNum)
        {
            int num = int.Parse(stringNum);

            return num;
        }
        private object StringDecimalInt(string stringNum)
        {
            // Check if the input is null or empty
            if (string.IsNullOrWhiteSpace(stringNum))
            {
                // Return DBNull.Value if the input is empty
                return DBNull.Value;
            }

            // Handle accounting-style negative numbers (e.g., "(4.00)")
            if (stringNum.StartsWith("(") && stringNum.EndsWith(")"))
            {
                // Remove parentheses and treat as negative
                stringNum = "-" + stringNum.Trim('(', ')');
            }

            // Parse the string as a decimal
            if (decimal.TryParse(stringNum, out decimal decimalNum))
            {
                // Convert decimal to int (rounding if needed)
                return Convert.ToInt32(decimalNum);
            }

            // Return DBNull.Value if the input is invalid
            return DBNull.Value;
        }

        private object ToNullDateTime(DateTime? paramIsDate) // To return null or value in DateTime Objects
        {
            if (!paramIsDate.HasValue)
            {
                return DBNull.Value;
            }
            return paramIsDate.Value;
        }        

        public int FetchPropertyId(int homeowner_id)
        {
          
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

        private decimal ConvertToDecimalSafe(string value)
        {
            // If the value is null, empty, "N/A", or consists only of whitespace, return 0
            if (string.IsNullOrWhiteSpace(value) || value == "N/A")
            {
                return 0;
            }

            // Remove commas and try to parse the value as a decimal
            string cleanedValue = value.Replace(",", "").Trim();

            if (decimal.TryParse(cleanedValue, out decimal result))
            {
                return result; // Return the parsed decimal if valid
            }

            // Log the invalid value for debugging purposes
            Console.WriteLine($"Invalid decimal format: {value}");
            return 0; // Default value for invalid inputs
        }

        public int CheckIfHomeownerExists(string homeownerName)
        {
                   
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
                    Debug.WriteLine("CheckIfHomeownerExists - HomeownerAlreadyExistSkip: " + homeownerName);
                    return -1;
                }

            }

        }


        // Method to check if the homeowner_id exists in the database
        public int CheckIfHomeownerExists(SqlConnection conn, string homeownerName)
        {
            // Declare an output parameter to hold the homeowner_id
            SqlParameter homeownerIdParam = new SqlParameter("@homeowner_id", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            using (SqlCommand cmd = new SqlCommand("CheckIfHomeownerExists", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add input parameter for the homeowner's name
                cmd.Parameters.AddWithValue("@homeowner_name", homeownerName);

                // Add the output parameter for the homeowner_id
                cmd.Parameters.Add(homeownerIdParam);

                // Execute the command
                cmd.ExecuteNonQuery();

                // Retrieve the output parameter value
                return (int)homeownerIdParam.Value;  // If no homeowner found, it will be -1
            }
        }

        // Example of GetValueOrDefault method
        private string GetValueOrDefault(object value)
        {
            if (value == DBNull.Value || value == null)
            {
                return "N/A"; // Replace empty values with "N/A"
            }
            return value.ToString();
        }

        private int GetNumericValueOrDefault(object value)
        {
            if (value == DBNull.Value || value == null)
            {
                return 0;  // Default int value for null or DBNull
            }

            // If the value is already a numeric type, convert it to int
            if (value is float || value is decimal || value is double)
            {
                return Convert.ToInt32(value);  // Convert and return as int
            }

            // If the value is an int, return it as int
            if (value is int)
            {
                return (int)value;  // Return as int
            }

            // If it's a string, attempt to parse it as an int
            if (value is string stringValue && int.TryParse(stringValue, out int result))
            {
                return result;  // Return parsed int
            }

            return 0;  // Default value if it's not a valid numeric type
        }

        /*
         *  END EXCEL File migration
         */

        /*
         *  Creating New Database by using a schema copy ~ SerenicuS
         *  
         */

        // Helper method to validate database name
        private bool IsValidDatabaseName(string name)
        {
            // Regex to check if the name contains only letters (a-z, A-Z) and digits (0-9)
            return System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z0-9]+$");
        }

        private void StartCreatingNewDatabase(object sender, EventArgs e)
        {
            string newDatabaseName = txtBoxDatabaseNameSetting.Text;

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
                dbManager.CreateNewDatabase(newDatabaseName, connectionString);
                DatabaseName = dbManager.GetDatabaseName();
                isConnectedToDatabase = true;
                connectionString = DatabaseCredentials();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while creating the database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ValidateRegisterUser(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBoxUserName_Settings.Text))
            {
                MessageBox.Show("Username is Empty", "Warning");
                return;
            }
            if (string.IsNullOrEmpty(txtBoxPassword_Settings.Text))
            {
                MessageBox.Show("Username is Empty", "Warning");
                return;
            }

            RegisterUser();
           
        }

        public void RegisterUser()
        {
            try
            {
                database.SetConnectionCredentials(connectionString);
                database.RegisterUser(txtBoxUserName_Settings.Text, txtBoxPassword_Settings.Text, cboUserType.SelectedItem.ToString()); // GO TO CRUD OPERATION MANAGER

                MessageBox.Show("Register User Success", "Notification");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Register User Failed: RegisterUser - " + ex.Message, "Error");
            }
        }

        private void FetchExistingDatabase(object sender, EventArgs e)
        {
            cboBoxDatabaseList_Setting.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    Debug.WriteLine(connectionString);
                    conn.Open();
                    using (SqlCommand fetchData = new SqlCommand("GetDatabaseList", conn))
                    {
                        // Specify that the command is a stored procedure.
                        fetchData.CommandType = CommandType.StoredProcedure;

                        // Add parameters to the command if needed.

                        using (SqlDataReader reader = fetchData.ExecuteReader())
                        {
                            // Create a DataTable and load data from SqlDataReader
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            foreach (DataRow row in dataTable.Rows)
                            {
                                
                                cboBoxDatabaseList_Setting.Items.Add(row["name"].ToString());
                            }
                        }

                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Read Error: FetchExistingDatabase - " + ex.Message, "Error");
                }
            }
        }

        public void SelectExistingDatabase(object sender, EventArgs e)
        {
            DatabaseName = cboBoxDatabaseList_Setting.SelectedItem.ToString();
            connectionString = (DatabaseCredentials(DatabaseName));

        }


            /*
             *  MISC
             */

        // Automatically fetches the windows server name without user manually looking them up ~ SerenicuS
        private string GetMachineName()
        {
            return Environment.MachineName;

        }

      

        public string DatabaseCredentials()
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

        public string DatabaseCredentials(string databaseName)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = GetMachineName(),
                InitialCatalog = databaseName,
                TrustServerCertificate = true,
                IntegratedSecurity = true
            };

            return builder.ConnectionString;

        }

    }
}
