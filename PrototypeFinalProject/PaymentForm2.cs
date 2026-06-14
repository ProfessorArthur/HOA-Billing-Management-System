using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrototypeFinalProject
{
    public partial class PaymentForm2 : Form
    {
        public PaymentForm2()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Hide();
        }


        private void btnCancel_PaymemnttForm2_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void btnPrevious_PaymentForm2_Click(object sender, EventArgs e)
        {
            PaymentForm paymentForm = new PaymentForm();
            paymentForm.Show();
            Hide();
        }
    }
}
