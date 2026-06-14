using OfficeOpenXml.Packaging.Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PrototypeFinalProject
{

    /*
     *  This Class is to allow the use Database Script so that they can create new Databases similar to the HomeownerDatabase. ~ SerenicuS
     */
    internal class DatabaseManager
    {
        private string DatabaseName;
        public void CreateNewDatabase(string newDatabaseName, string paramConnectionString)
        {
            try
            {
                // Step 1: Create the database if it doesn't exist
                string createDatabaseScript = ReadEmbeddedSqlFile("CreateDatabase"); // We assume this file only contains the CREATE DATABASE script
                createDatabaseScript = createDatabaseScript.Replace("[DatabaseName]", newDatabaseName);

                // Execute the script to create the database
                ExecuteSqlScript(createDatabaseScript, paramConnectionString);

                // Step 2: Run the script to create tables, procedures, etc.
                string generateDatabaseScript = ReadEmbeddedSqlFile("GenerateDatabaseScript");  // This contains the script for tables, procedures, etc.
                generateDatabaseScript = generateDatabaseScript.Replace("[DatabaseName]", newDatabaseName);

                ExecuteSqlScript(generateDatabaseScript, paramConnectionString);

                string procedureScript = ReadEmbeddedSqlFile("Procedure");  // This file contains the stored procedures
                procedureScript = procedureScript.Replace("[DatabaseName]", newDatabaseName);

                // Execute the script for stored procedures
                ExecuteSqlScript(procedureScript, paramConnectionString);

               

                DatabaseName = newDatabaseName;

                MessageBox.Show($"Database '{newDatabaseName}' created successfully with tables and procedures.", "Database Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating new database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void InjectFirstUser(string paramConnectionString, string username, string password)
        {
            try
            {
            
                string generateDatabaseScript = ReadEmbeddedSqlFile("InjectUserFirst");  // This contains the script for tables, procedures, etc
                generateDatabaseScript = generateDatabaseScript.Replace("[username]", username);
                generateDatabaseScript = generateDatabaseScript.Replace("[password]", HashPassword(password));
                ExecuteSqlScript(generateDatabaseScript, paramConnectionString);

                MessageBox.Show($"Account created successfully", "Account Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating new Account: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public bool CheckSkipDatabase(string paramConnectionString)
        {
            try
            {
                // Execute the stored procedure to check if the Users table exists and has records
                return ExecuteCheckUsersTableProcedure(paramConnectionString);
            }
            catch (Exception ex)
            {
                // Handle the exception (log it or show a message)
                MessageBox.Show("Checking of Existing User Fails: Check Skip Error: " + ex, "Error");
                Debug.WriteLine($"Error: {ex.Message}"); // Log the exception for debugging purposes
            }

            // Return false if an error occurs
            return false;
        }

        public bool ExecuteCheckUsersTableProcedure(string paramConnectionString)
        {
            using (SqlConnection connection = new SqlConnection(paramConnectionString))
            {
                try
                {
                    // Open connection
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("CheckUsersTableExistence", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        try
                        {
                            // Execute the stored procedure and get the result
                            var result = command.ExecuteScalar();

                            // If result is 1, it means the table exists and has records
                            return result != null && (int)result == 1;
                        }
                        catch (SqlException sqlEx)
                        {
                            // Log specific SQL exceptions, if any
                            Debug.WriteLine($"SQL Error executing stored procedure: {sqlEx.Message}");
                            Debug.WriteLine($"SQL Error Stack Trace: {sqlEx.StackTrace}");
                            throw;  // Re-throw the exception to be handled higher up
                        }
                        catch (Exception ex)
                        {
                            // Log any other type of exception
                            Debug.WriteLine($"General Error executing stored procedure: {ex.Message}");
                            Debug.WriteLine($"Error Stack Trace: {ex.StackTrace}");
                            throw;  // Re-throw the exception to be handled higher up
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle connection-level issues or general errors
                    MessageBox.Show("Checking of Existing User Fails: Check Skip Error", "Error");
                    Debug.WriteLine($"Error: {ex.Message}");
                    Debug.WriteLine($"Error Stack Trace: {ex.StackTrace}");
                    return false;  // Return false if an error occurs
                }
            }
        }

        private string ReadEmbeddedSqlFile(string scriptName)
        {
            string resourceName = $"PrototypeFinalProject.script.{scriptName}.sql";
            var assembly = Assembly.GetExecutingAssembly();

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new Exception($"SQL script resource '{scriptName}' not found.");

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
        private void ExecuteSqlScript(string sqlScript, string paramConnectionString)
        {
            // Split the script into individual commands based on the 'GO' separator
            var commands = sqlScript.Split(new string[] { "\nGO", "\r\nGO" }, StringSplitOptions.RemoveEmptyEntries);

            using (SqlConnection connection = new SqlConnection(paramConnectionString))
            {
                connection.Open();

                foreach (var commandText in commands)
                {
                    // Check if the command contains a 'USE' statement
                    if (commandText.Trim().StartsWith("USE", StringComparison.OrdinalIgnoreCase))
                    {
                        // Execute the 'USE' statement to switch database context
                        Debug.WriteLine("Executing USE statement:");
                        Debug.WriteLine(commandText);  // Log the 'USE' command for debugging

                        using (SqlCommand command = new SqlCommand(commandText, connection))
                        {
                            try
                            {
                                command.ExecuteNonQuery();  // Execute USE command separately
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Error executing USE command: {ex.Message}");
                                throw;  // Rethrow the exception for external handling
                            }
                        }
                    }
                    else
                    {
                        // Execute the other commands (like CREATE PROCEDURE, INSERT, etc.)
                        Debug.WriteLine("Executing SQL Command:");
                        Debug.WriteLine(commandText);  // Log each command for debugging

                        using (SqlCommand command = new SqlCommand(commandText, connection))
                        {
                            try
                            {
                                command.ExecuteNonQuery();  // Execute the other SQL commands
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Error executing command: {ex.Message}");
                                throw;  // Rethrow the exception for external handling
                            }
                        }
                    }
                }
            }
        }

        public void RegisterUser(string userName, string passWord, string paramConnectionString)
        {

            // Execute the script for creating the default/first user
            string userCreationScript = ReadEmbeddedSqlFile("RegisterUser");
            userCreationScript = userCreationScript.Replace("[username]", userName);
            userCreationScript = userCreationScript.Replace("[password]", HashPassword(passWord));

            ExecuteSqlScript(userCreationScript, paramConnectionString);
        }

        /*
         *  MISC
         */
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

        public string GetDatabaseName()
        {
            return DatabaseName;
        }
    }
}
