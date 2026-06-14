using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrototypeFinalProject
{
    internal class CrudOperationManager: IDisposable
    {
        private static CrudOperationManager _instance;
        private string connectionString;
        private string databaseName;
        private string userName;
        private string userType;      
        private bool _disposed = false;

        public static CrudOperationManager GetInstance()
        {
            if (_instance == null || _instance._disposed)
            {
                _instance = new CrudOperationManager();
            }

            return _instance;
        }

        public bool IsDisposed => _disposed;

        // Dispose method to clean up resources
        public void Dispose()
        {
            if (!_disposed)
            {
                // Dispose of any unmanaged resources (e.g., database connections)
                _disposed = true;
            }
        }

        public void SetConnectionCredentials(string paramConnectionString ,string paramDatabase)
        {
            connectionString = paramConnectionString;
            databaseName = paramDatabase;
            
        }

        public void SetConnectionCredentials(string paramConnectionString)
        {
            connectionString = paramConnectionString;
        }

        public void RecordUserActivity(string paramUsername, string paramAction, string paramChanged, int id,  string paramDatabase, string paramMachine, string paramUserType)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("InsertUserActivity"))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", paramUsername);
                    cmd.Parameters.AddWithValue("@action_type", paramAction);
                    cmd.Parameters.AddWithValue("@entity_type", paramChanged);
                    cmd.Parameters.AddWithValue("@entity_id", id);
                    cmd.Parameters.AddWithValue("@database_name", paramDatabase);
                    cmd.Parameters.AddWithValue("@machine_name", paramMachine);
                    cmd.Parameters.AddWithValue("@user_type", paramUserType);

                    ExecuteQuery(connectionString, cmd);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("RecordUserActivity - Record User Activity Failed: " + ex.Message, "Warning");
            }
        }

        /*
        *
        * THis is where CRUD operation of the system will take place to prevent duplicates and redundancy.
        *
        */


        /*
         *  INSERT/CREATE/ADD
         */
        public void ProcessInsertHomeowner(string paramName, string paramNumber, string paramEmail)
        {
           
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERTHomeowner"))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
                    cmd.Parameters.AddWithValue("@Name", paramName);
                    cmd.Parameters.AddWithValue("@ContactNo", paramNumber);
                    cmd.Parameters.AddWithValue("@Email", paramEmail);

                    ExecuteQuery(connectionString, cmd);

                    RecordUserActivity(userName, "INSERT", "Homeowner", CheckIfHomeownerExists(paramName), databaseName, GetMachineName(), userType);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during ProcessInsertHomeowner: " + ex.Message, "Error");
            }
        }

        public void ProcessUpdateHomeowner(int paramId, string paramName, string paramNumber, string paramEmail)
        {        
            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATEHomeowner"))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HomeownerId", paramId);
                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
                    cmd.Parameters.AddWithValue("@Name", paramName);
                    cmd.Parameters.AddWithValue("@ContactNo", paramNumber);
                    cmd.Parameters.AddWithValue("@Email", paramEmail);

                    ExecuteQuery(connectionString, cmd);
                    RecordUserActivity(userName, "UPDATE", "Homeowner", CheckIfHomeownerExists(paramName), databaseName, GetMachineName(), userType);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during ProcessUpdateHomeowner: " + ex.Message, "Error");
            }
        }

        public void ProcessInsertProperty(string paramName, string paramBlock, string paramLot, string paramLotSize, string paramStreet, DateTime? paramDateOfTurnOver)
        {
           

            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERTProperty"))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
                    cmd.Parameters.AddWithValue("@HomeownerId", CheckIfHomeownerExists(paramName));
                    cmd.Parameters.AddWithValue("@Block", paramBlock);
                    cmd.Parameters.AddWithValue("@lot", paramLot);
                    cmd.Parameters.AddWithValue("@LotSize", ToNullValues(paramLotSize));
                    cmd.Parameters.AddWithValue("@Street", paramStreet);
                    cmd.Parameters.AddWithValue("@DateOfTurnOver", ToNullDateTime(paramDateOfTurnOver));

                    ExecuteQuery(connectionString, cmd);

                    RecordUserActivity(userName, "INSERT", "Property", FetchPropertyId(CheckIfHomeownerExists(paramName)), databaseName, GetMachineName(), userType);
                }
            }
            catch (Exception sql)
            {
                MessageBox.Show("Error During ProcessInsertProperty - " + sql.Message, "Error");
                return;
            }
        }

        public void ProcessInsertPropertyStatus(string paramName, string paramRemarkStatus, string paramRenterAssumeStatus, string paramTieUp, string paramIssuesAndConcern)
        {
       
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERTPropertyStatus"))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
                    cmd.Parameters.AddWithValue("@property_id", FetchPropertyId(CheckIfHomeownerExists(paramName)));
                    cmd.Parameters.AddWithValue("@remarks_status", paramRemarkStatus);
                    cmd.Parameters.AddWithValue("@remarks_renter_assume", paramRenterAssumeStatus);
                    cmd.Parameters.AddWithValue("@tie_up_centralized", paramTieUp);
                    cmd.Parameters.AddWithValue("@issues_and_concerns", paramIssuesAndConcern);

                    ExecuteQuery(connectionString, cmd);

                    RecordUserActivity(userName, "INSERT", "Property Status", FetchPropertyId(CheckIfHomeownerExists(paramName)), databaseName, GetMachineName(), userType);
                }
            }
            catch (Exception sql)
            {
                MessageBox.Show("Error During ProcessInsertProopertyStatus - " + sql.Message, "Error");
                return;
            }
        }

        public void ProcessUpdateProperty(string paramName, string paramBlock, string paramLot, string paramLotSize, string paramStreet, DateTime? paramDateOfTurnOver)
        {
            

            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATEProperty"))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
                    cmd.Parameters.AddWithValue("@PropertyId", FetchPropertyId(CheckIfHomeownerExists(paramName)));
                    cmd.Parameters.AddWithValue("@Block", paramBlock);
                    cmd.Parameters.AddWithValue("@lot", paramLot);
                    cmd.Parameters.AddWithValue("@LotSize", ToNullValues(paramLotSize));
                    cmd.Parameters.AddWithValue("@Street", paramStreet);
                    cmd.Parameters.AddWithValue("@DateOfTurnOver", ToNullDateTime(paramDateOfTurnOver));

                    ExecuteQuery(connectionString, cmd);

                    RecordUserActivity(userName, "UPDATE", "Property", FetchPropertyId(CheckIfHomeownerExists(paramName)), databaseName, GetMachineName(), userType);
                }
            }
            catch (Exception sql)
            {
                MessageBox.Show("Error During ProcessInsertProperty - " + sql.Message, "Error");
                return;
            }
        }


        public void ProcessUpdatePropertyStatus(string paramName, string paramRemarkStatus, string paramRenterAssumeStatus, string paramTieUp, string paramIssuesAndConcern)
        {
           

            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATEPropertyStatus"))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
                    cmd.Parameters.AddWithValue("@PropertyId", FetchPropertyId(CheckIfHomeownerExists(paramName)));
                    cmd.Parameters.AddWithValue("@RemarksStatus", paramRemarkStatus);
                    cmd.Parameters.AddWithValue("@RemarksRenterAssume", paramRenterAssumeStatus);
                    cmd.Parameters.AddWithValue("@TieUpCentralized", paramTieUp);
                    cmd.Parameters.AddWithValue("@issues_and_concerns", paramIssuesAndConcern);

                    ExecuteQuery(connectionString, cmd);

                    RecordUserActivity(userName, "UPDATE", "Property Status", FetchPropertyId(CheckIfHomeownerExists(paramName)), databaseName, GetMachineName(), userType);
                }
            }
            catch (Exception sql)
            {
                MessageBox.Show("Error During ProcessUpdatePropertyStatus - " + sql.Message, "Error");
                return;
            }
        }

        // ProcessInsertPayment(name, recentPayment,membershipFee, hoaMonthly, balance, noOfMonths, lastPaymentDate);
        public void ProcessInsertPayment(string paramName, string paramRecentPayment, string paramMembershipFee, string paramHoaMonthly, string paramBalance, string paramNoOfMOnths, DateTime? paramLastPayment)
        {
     

            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERTPayment"))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName);  // Pass database name
                    cmd.Parameters.AddWithValue("@homeowner_id", CheckIfHomeownerExists(paramName));  // Check for homeowner ID
                    cmd.Parameters.AddWithValue("@property_id", FetchPropertyId(CheckIfHomeownerExists(paramName)));  // Check for property ID
                    cmd.Parameters.AddWithValue("@recent_payment", paramRecentPayment);
                    cmd.Parameters.AddWithValue("@membership_fee", StringToFloat(paramMembershipFee));
                    cmd.Parameters.AddWithValue("@hoa_monthly", StringToFloat(paramHoaMonthly));
                    cmd.Parameters.AddWithValue("@balance", StringToFloat(paramBalance));
                    cmd.Parameters.AddWithValue("@no_of_months", StringToInt(paramNoOfMOnths));
                    cmd.Parameters.AddWithValue("@last_payment", ToNullDateTime(paramLastPayment));

                    // Debugging
                    // PAYMENT LOGGING STILL NOT INCLUDED
                    RecordUserActivity(userName, "INSERT", "PAYMENT", FetchPropertyId(CheckIfHomeownerExists(paramName)), databaseName, GetMachineName(), userType);
                    
                    ExecuteQuery(connectionString, cmd);

                }

            }
            catch (Exception sql)
            {
                MessageBox.Show("Error During ProcessInsertPayment - " + sql.Message, "Error");
                return;
            }
        }

        public void ProcessUpdatePayment(string paramName, string paramRecentPayment, string paramMembershipFee, string paramHoaMonthly, string paramBalance, string paramNoOfMOnths, DateTime? paramLastPayment)
        {
          

            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATEPayment"))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DatabaseName", databaseName); 
                    cmd.Parameters.AddWithValue("@PropertyId", FetchPropertyId(CheckIfHomeownerExists(paramName)));
                    cmd.Parameters.AddWithValue("@HomeownerId", CheckIfHomeownerExists(paramName));
                    cmd.Parameters.AddWithValue("@RecentPayment", paramRecentPayment);
                    cmd.Parameters.AddWithValue("@MembershipFee", StringToFloat(paramMembershipFee));
                    cmd.Parameters.AddWithValue("@HoaMonthly", StringToFloat(paramHoaMonthly));
                    cmd.Parameters.AddWithValue("@Balance", StringToFloat(paramBalance));
                    cmd.Parameters.AddWithValue("@NoOfMonths", StringToInt(paramNoOfMOnths));
                    cmd.Parameters.AddWithValue("@LastPayment", ToNullDateTime(paramLastPayment));

                    RecordUserActivity(userName, "UPDATE", "PAYMENT", FetchPropertyId(CheckIfHomeownerExists(paramName)), databaseName, GetMachineName(), userType);
                    ExecuteQuery(connectionString, cmd);

                }

            }
            catch (Exception sql)
            {
                MessageBox.Show("Error During ProcessUpdatePayment - " + sql.Message, "Error");
                return;
            }
        }



        public void ExecuteQuery(string connectionString, SqlCommand command)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    conn.Open();
                    command.Connection = conn;

                    command.ExecuteNonQuery();
                    MessageBox.Show("Data Processed Successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Executing SQL Query Error: " + ex.Message, "Error");
                }
            }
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
                        cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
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
                        cmd.Parameters.AddWithValue("@DatabaseName", databaseName);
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

        public void RegisterUser(string paramUsername, string paramPassword, string paramUserType)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("InsertUser"))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", paramUsername);
                    cmd.Parameters.AddWithValue("@password_hash", HashPassword(paramPassword));
                    cmd.Parameters.AddWithValue("@user_type", paramUserType);


                    ExecuteQuery(connectionString, cmd);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("RegisterUser - Register User Error - " + ex.Message, "Error");
            }
        }

        /*
         *  MISC CHECKS
         */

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


        private string GetMachineName()
        {
            return Environment.MachineName;
        }


        public void SetUserType(string paramUserName, string paramUserType)
        {
            userName = paramUserName;
            userType = paramUserType;
        }

        private string HashPassword(string password)
        {
            // Create a new instance of SHA256
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert the password to a byte array and compute the hash
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convert the byte array to a hexadecimal string
                StringBuilder result = new StringBuilder();
                foreach (byte b in bytes)
                {
                    result.Append(b.ToString("x2"));
                }
                return result.ToString();
            }
        }

        /*
         *  SEARCH
         */

        public DataTable SearchHomeowner(string searchTerm, string paramDatabase, string paramTable)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SearchHomeowners", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);
                cmd.Parameters.AddWithValue("@DatabaseName", paramDatabase);
                cmd.Parameters.AddWithValue("@TableName", paramTable);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable SearchPropertiesAndStatus(string searchTerm, string paramDatabase)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SearchPropertiesAndStatus", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);
                cmd.Parameters.AddWithValue("@DatabaseName", paramDatabase);   

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }


    }
}
