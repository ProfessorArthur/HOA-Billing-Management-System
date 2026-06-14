using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrototypeFinalProject
{
    public partial class PaymentReal : Form
    {

        private static PaymentReal _instance;
        private static readonly PaymentForm inputForm = PaymentForm.GetInstance();
        private int homeownerid = 0;
        private int propertyid = 0;
        private string connectionString;
        private string databaseName;

        public PaymentReal()
        {
            InitializeComponent();
            EventHandlers();
        }


        public static PaymentReal GetInstance(string info = null)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new PaymentReal();
            }

            return _instance;
        }
        public void EventHandlers()
        {
            btnInsertPayment.Click += InsertHomeownerPayment;
            btnUpdatePayment.Click += UpdateHomeownerPayment;
            btnExit.Click += BtnExit_Click;
        }

        public void SetPropertyId(int paramPropertyId)
        {
            propertyid = paramPropertyId;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void SetConnectionString(string paramConnectionString)
        {
            connectionString = paramConnectionString;
        }

        public void SetWorkingDatabase(string paramDatabase)
        {
            databaseName = paramDatabase;
        }

        public void FetchChosenHomewnerProperty()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                dataGridViewPaymentForm.Columns.Clear();
                try
                {
                    conn.Open();
                    using (SqlCommand fetchData = new SqlCommand("GetPaymentOfProperty", conn))
                    {
                        // Specify that the command is a stored procedure.
                        fetchData.CommandType = CommandType.StoredProcedure;

                        fetchData.Parameters.AddWithValue("@DatabaseName", databaseName);
                        fetchData.Parameters.AddWithValue("@property_id", propertyid);
                        using (SqlDataReader reader = fetchData.ExecuteReader())
                        {
                            // Create a DataTable and load data from SqlDataReader
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);


                            dataGridViewPaymentForm.DataSource = dataTable;
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Read Error: FetchDatabaseTables - " + ex.ToString(), "Error");
                }
            }
        }

        public void InsertHomeownerPayment(object sender, EventArgs e)
        {

            /*
             *  GO TO PAYMENT FORM
             *  
             *  ALSO, why it requires to set databaseName and homeownerId, if it is already a parameter in FetchHomeownerWithoutPayment? confusing....
             */
            inputForm.SetOperationMethod("ADD PAYMENT");
            inputForm.SetPropertyId(propertyid);
            inputForm.SetDatabase(databaseName);
            inputForm.SetChosenHomeowner(homeownerid);
            inputForm.FetchHomeownerWithoutPayment(homeownerid, databaseName);
            inputForm.ShowDialog();

        }

        public void UpdateHomeownerPayment(object sender, EventArgs e)
        {

            /*
             *  GO TO PAYMENT FORM
             *  
             *  ALSO, why it requires to set databaseName and homeownerId, if it is already a parameter in FetchHomeownerWithoutPayment? confusing....
             */
            inputForm.SetOperationMethod("UPDATE PAYMENT");
            inputForm.SetPropertyId(propertyid);
            inputForm.SetDatabase(databaseName);
            inputForm.SetChosenHomeowner(homeownerid);
            inputForm.FetchExistingHomeownerFullDetails(homeownerid, databaseName);
            inputForm.ShowDialog();

        }

        public void SetHomeownerId(int paramHomeownerId)
        {
            homeownerid = paramHomeownerId;
        }

    }


}
