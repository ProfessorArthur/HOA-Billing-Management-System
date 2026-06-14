using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrototypeFinalProject
{
    public partial class PropertyForm : Form
    {
        private static PropertyForm _instance;
        private static PaymentForm inputForm = PaymentForm.GetInstance();
        private int homeownerid = 0;
        private int propertyid = 0;
        private string connectionString;
        private string databaseName;
        CrudOperationManager crud = CrudOperationManager.GetInstance();

        public PropertyForm()
        {
            InitializeComponent();
            EventHandlers();
        }

        private void PropertyForm_Load(object sender, EventArgs e)
        {

        }

        public void EventHandlers()
        {
            this.dataGridViewPropertyForm.CellContentDoubleClick += PropertyToPayment;
            this.dataGridViewPropertyForm.CellClick += PropertySelect;
            this.btnInsertProperty.Click += InsertHomeownerProperty;
            this.btnUpdateProperty.Click += UpdateHomeownerProperty;
            //this.btnUpdateProperty.Click += UpdateHomeownerProperty;
           
        }

        public static PropertyForm GetInstance(string info = null)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new PropertyForm();
            }

            return _instance;
        }

        public void SetHomeownerId(int paramHomeownerId)
        {
            homeownerid = paramHomeownerId;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void SetConnectionString(string paramConnectionString)
        {
            connectionString = paramConnectionString;
        }

        public void SetWorkingDatabase(string paramDatabase)
        {
            databaseName = paramDatabase;
        }

        public void InsertHomeownerProperty(object sender, EventArgs e)
        {

            /*
             *  GO TO PAYMENT FORM
             *  
             *  ALSO, why it requires to set databaseName and homeownerId, if it is already a parameter in FetchHomeownerWithoutPayment? confusing....
             */
            inputForm.SetOperationMethod("ADD PROPERTY");
            inputForm.SetDatabase(databaseName);
            inputForm.SetChosenHomeowner(homeownerid);
            inputForm.FetchHomeownerDetails(homeownerid, databaseName);
            inputForm.ShowDialog();

        }

        public void UpdateHomeownerProperty(object sender, EventArgs e)
        {

            /*
             *  GO TO PAYMENT FORM
             *  
             *  ALSO, why it requires to set databaseName and homeownerId, if it is already a parameter in FetchHomeownerWithoutPayment? confusing....
             */
            inputForm.SetOperationMethod("UPDATE PROPERTY");
            inputForm.SetDatabase(databaseName);
            inputForm.SetChosenHomeowner(homeownerid);
            inputForm.FetchHomeownerWithoutPayment(homeownerid, databaseName);
            inputForm.ShowDialog();

        }

        public void FetchChosenHomewnerProperty()
        {          
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                dataGridViewPropertyForm.Columns.Clear();
                try
                {
                    conn.Open();
                    using (SqlCommand fetchData = new SqlCommand("GetPropertyOfHomeowner", conn))
                    {
                        // Specify that the command is a stored procedure.
                        fetchData.CommandType = CommandType.StoredProcedure;

                        fetchData.Parameters.AddWithValue("@DatabaseName", databaseName);
                        fetchData.Parameters.AddWithValue("@HomeownerId", homeownerid);
                        using (SqlDataReader reader = fetchData.ExecuteReader())
                        {
                            // Create a DataTable and load data from SqlDataReader
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);


                            dataGridViewPropertyForm.DataSource = dataTable;
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Read Error: FetchDatabaseTables - " + ex.Message, "Error");
                }
            }
        }

        /*
         *  FOR SOME REASON, some columns in each row can trigger this :(
         */
        public void PropertySelect(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure it's not the header row
            {
                var selectedRow = dataGridViewPropertyForm.Rows[e.RowIndex];
                int propertyId = 0;
                foreach (DataGridViewColumn column in dataGridViewPropertyForm.Columns)
                {
                    // Check if the column header matches "homeowner_id"
                    if (column.HeaderText == "property_id")
                    {
                        var firstColumnCell = selectedRow.Cells[column.Index];



                         propertyid = int.Parse(firstColumnCell.Value.ToString());

                    
                                     
                    }
                }
            }
        }

        public void PropertyToPayment(object sender, EventArgs e)
        {
            PropertyTransitionToPayment(propertyid, databaseName, homeownerid);
        }

        public void PropertyTransitionToPayment(int paramPropertyId, string paramDatabase, int paramHomeownerId) // TODO Why it is still parameter when it is global? should it be not like that? choose only one
        {
            PaymentReal pr = PaymentReal.GetInstance();
            pr.SetPropertyId(paramPropertyId);
            pr.SetConnectionString(connectionString);
            pr.SetHomeownerId(paramHomeownerId);
            pr.SetWorkingDatabase(paramDatabase);
            pr.FetchChosenHomewnerProperty();
            pr.ShowDialog();
        }




    }
}
