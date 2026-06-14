using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace PrototypeFinalProject
{
    public partial class SelectDatabase : Form
    {
        public Point mouseLocation;
        private string connectionString = DatabaseCredentials();
        private int chosenHomeowner;
        private string process;
        PaymentForm inputForm = PaymentForm.GetInstance(); // Its for the PaymentForm, i would need to add this on the last or in the payment
        private static SelectDatabase _instance;
        CrudOperationManager crud = CrudOperationManager.GetInstance();
        public SelectDatabase()
        {
            InitializeComponent();
            EventHandlers();

            inputForm.Hide();
            this.FormBorderStyle = FormBorderStyle.None;
            SetRoundedCorners(10);
        }

        public static SelectDatabase GetInstance(string info = null)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new SelectDatabase();
            }

            return _instance;
        }

        public static void ShowSelectDatabase()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new SelectDatabase();
            }
            _instance.Show();
            _instance.BringToFront();


        }

        private void FetchExistingDatabase(object sender, EventArgs e)
        {
            cboDatabaseList_Database.Items.Clear();
            crud.SetConnectionCredentials(connectionString); // TO SYNCH THE CONNECTION STRING TO THE CRUD BECAUSE CRUD OPERATION IN SEARCH FUNCTION WONT WORK, although the placement of this is still unknown but this works for now
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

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
                                cboDatabaseList_Database.Items.Add(row["name"].ToString());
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

        private void GetHomeownerList(object sender, EventArgs e)
        {
            FetchDataFromTable(cboDatabaseList_Database.SelectedItem.ToString());
        }

        
        private void EventHandlers()
        {
            this.btnRefresh_Database.Click += FetchExistingDatabase; 
            this.cboDatabaseList_Database.SelectedIndexChanged += GetHomeownerList;
            this.database_SelectDatabase.CellContentDoubleClick += HomeownerToProperty;
            this.database_SelectDatabase.CellClick += HomeownerSelect;
            this.txtSearchHomeowner.TextChanged += SearchData;

            this.btnInsertHomeowner.Click += InsertHomeowner;
            this.btnUpdateHomeowner.Click += UpdateHomeowner;
        }

        public void FetchDataFromTable(string paramDatabase)
        {
            string tableName = "Homeowners";
          
            
            // Open a SQL connection
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Create a SqlCommand to execute the stored procedure
                    using (SqlCommand fetchData = new SqlCommand("FetchAllDataFromTable", conn))
                    {
                        // Specify that the command is a stored procedure
                        fetchData.CommandType = CommandType.StoredProcedure;

                        // Add parameters for the database and table name
                        fetchData.Parameters.AddWithValue("@DatabaseName", paramDatabase);
                        fetchData.Parameters.AddWithValue("@TableName", tableName);

                        // Execute the command and get the data
                        using (SqlDataReader reader = fetchData.ExecuteReader())
                        {
                            // Check if the table has any data
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("No data found in the selected table.", "Info");
                                return;
                            }

                            // Create a DataTable to hold the result
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            // Now you can process the data in dataTable
                            // For example, displaying data in a DataGridView or other control
                            // Assuming you have a DataGridView called dgvData
                            database_SelectDatabase.DataSource = dataTable;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Show error message if an exception occurs
                    MessageBox.Show("Read Error: FetchDataFromTable - " + ex.Message, "Error");
                }
            }
        }

        public void InsertHomeowner(object sender, EventArgs e)
        {
            inputForm.SetDatabase(cboDatabaseList_Database.SelectedItem.ToString());
            inputForm.SetChosenHomeowner(chosenHomeowner); // Fetch the homeowner in update or delete using an id                 
            inputForm.SetOperationMethod("ADD USER");
            inputForm.DisablePropertyAndPaymentForInsertHomeowner();
            PaymentForm.ShowPaymentForm();
            
        }

        public void UpdateHomeowner(object sender, EventArgs e)
        {
            if(chosenHomeowner <= 0)
            {
                MessageBox.Show("You didn't choose a homeowner to update", "WARNING");
                return;
            }

            inputForm.SetDatabase(cboDatabaseList_Database.SelectedItem.ToString());
            inputForm.SetChosenHomeowner(chosenHomeowner); // Fetch the homeowner in update or delete using an id
            inputForm.SetOperationMethod("UPDATE USER");
            inputForm.FetchHomeownerDetails(chosenHomeowner, cboDatabaseList_Database.SelectedItem.ToString());          
            PaymentForm.ShowPaymentForm();            

        }


       
            
        public void HomeownerSelect(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure it's not the header row
            {
                var selectedRow = database_SelectDatabase.Rows[e.RowIndex];
                int homeownerId = 0;
                foreach (DataGridViewColumn column in database_SelectDatabase.Columns)
                {
                    // Check if the column header matches "homeowner_id"
                    if (column.HeaderText == "homeowner_id")
                    {
                        var firstColumnCell = selectedRow.Cells[column.Index];



                        chosenHomeowner = int.Parse(firstColumnCell.Value.ToString());
                                                                                    
                    }
                }
            }
        }


        public void HomeownerToProperty(object sender, EventArgs e)
        {
            HomeownerTransitionToProperty(chosenHomeowner, cboDatabaseList_Database.SelectedItem.ToString());
        }

        public void HomeownerTransitionToProperty(int paramHomeownerId, string paramDatabase)
        {
            PropertyForm pf = PropertyForm.GetInstance();            
            pf.SetHomeownerId(paramHomeownerId);
            pf.SetConnectionString(connectionString);
            crud.SetConnectionCredentials(connectionString);
            pf.SetWorkingDatabase(paramDatabase);
            pf.FetchChosenHomewnerProperty();
            pf.ShowDialog();
        }

        /*
                 * SELECT ps.property_status, p.property_id
        FROM Homeowner h
        JOIN Property p ON h.homeowner_id = p.homeowner_id
        JOIN Property_Status ps ON p.property_id = ps.property_id
        WHERE h.homeowner_id = X;
         */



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

     

        /*
         *  THE SEARCH FUNCTION IS STILL UNDER REVISION
         */
       
        private void SearchData(object sender, EventArgs e)
        {
            DataTable dt = crud.SearchHomeowner(txtSearchHomeowner.Text, cboDatabaseList_Database.SelectedItem.ToString(), "Homeowners");
            database_SelectDatabase.DataSource = dt;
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

        
    }
}
