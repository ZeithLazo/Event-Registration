using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventRegistrationForm
{
    public partial class MainForm : Form
    {
        public MainForm() : this("Guest", "")
        {
        }

        public MainForm(string username, string role)
        {
            InitializeComponent();
            bool isAdmin = (role == "Admin");
            btnAccounts.Visible = isAdmin;
            btnEvents.Visible = isAdmin;
            lblUser.Text = "LOGGED IN AS:\r\n" + username + (role != "" ? " (" + role + ")" : "");

            btnRegistration.Click += btnRegistration_Click;
            btnDashboard.Click += btnDashboard_Click;
            btnEvents.Click += btnEvents_Click;
            btnAccounts.Click += btnAccounts_Click;
            ShowPage(new RegistrationForm());
        }

        private void ShowPage(Control page)
        {
            pnlContent.Controls.Clear();

            if (page is Form form)
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.Show();
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {

            ShowPage(new RegistrationForm());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

            ShowPage(new DashboardForm());
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            ShowPage(new EventForm());
        }
        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistration_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {

        }

        private void btnAccounts_Click(object sender, EventArgs e)
        {
            ShowPage(new AccountForm());
        }

        private void btnAccounts_Click_1(object sender, EventArgs e)
        {

        }
    }
}
