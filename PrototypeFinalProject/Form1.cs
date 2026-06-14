using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.Design;
using System.Windows.Forms;

//
//
// Subdivision Billing Receipt Management System (Pending)
//
//
//
//
/* 
 * Team Members: Capax Triumvirātus
 * Team Leader/Programmer: CODEX (Humphrey Lozano)
 * Programmer: SerenicuS (Harold Alonsagay)
 * UI/UX Designer: Yusuf (James Cortes)
 * 
 * 
 * Date Start(Logic Development): Novemeber 11, 2024
 * Approx Finish: November 25, 2024
 * 
 * 
 * PROBLEMS HERE:
 *  None So Far...
 */

namespace PrototypeFinalProject
{
    public partial class MainForm : Form
    {
       

        public Point mouseLocation;
        private readonly string userName;
        private readonly string connectionString;
        public MainForm(string paramUserName, string paramConnectionString)
        {
            connectionString = paramConnectionString;

            userName = paramUserName;

            InitializeComponent();
            PassUserName();

           
            FormBorderStyle = FormBorderStyle.None;
            SetRoundedCorners(10);

        }


        private void BtnAccount_MainForm_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlSetting.Visible = false;
            pnlAccount.Visible = true;
        }

        private void PassUserName()
        {
            pnlDashboard.GetUser = userName;
        }


        private void SetRoundedCorners(int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(Width - radius, Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, Height - radius, radius, radius), 90, 90);

            path.CloseFigure();

            Region = new Region(path);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            SetRoundedCorners(10);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void PnlTop_MouseDown(object sender, MouseEventArgs e)
        {
            mouseLocation = new Point(-e.X, -e.Y);
        }

        private void PnlTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePose = MousePosition;
                mousePose.Offset(mouseLocation.X, mouseLocation.Y);
                Location = mousePose;
            }
        }

        public void LoadForm(object Form)
        {
            
        }

        private void BtnDashboard_MainForm_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = true;
            pnlSetting.Visible = false;
            pnlAccount.Visible = false;
        }

        private void BtnSetting_MainForm_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlSetting.Visible = true;
            pnlAccount.Visible = false;
        }

        private void BtnAccount_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlSetting.Visible = false;
            pnlAccount.Visible = true;
        }

        private void PnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtnAdd_MainFormm_Click(object sender, EventArgs e)
        {
            SelectDatabase selectDatabase = SelectDatabase.GetInstance();          
            selectDatabase.Show();
        }      

        private void PnlTop_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
