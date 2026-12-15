using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogicEvent;

namespace EventRegistrationForm
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            lblEvents.Text = "Total Events: " + Methods.GetEvents().Count.ToString();
            lblRegistration.Text = "Total Registrations: " + Methods.GetTotalRegistrations().ToString();
            lblStaff.Text = "Total Staff: " + Methods.GetStaffCount().ToString();

            foreach (string[] eventInfo in Methods.GetDashboardRows())
            {
                dgvDashbboard.Rows.Add(eventInfo);
            }
        }

        private void lblName2_Click(object sender, EventArgs e)
        {

        }
    }
}
