using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrototypeFinalProject
{
    public partial class Dashboard : UserControl
    {

        private string userName;

        public string GetUser
        {
            get {
                return userName; }
            set { 
                userName = value; }


        }

        public Dashboard()
        {
            
            InitializeComponent();
           


        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            SetDashboardUser();
        }

 
        private void SetDashboardUser()
        {
            Debug.WriteLine(userName);
            lblName_Dashboard.Text += " " + userName;
        }
    }
}
