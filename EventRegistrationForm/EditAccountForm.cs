using BusinessLogicEvent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace EventRegistrationForm
{
    public partial class EditAccountForm : Form
    {
        public EditAccountForm(string username)
        {
            InitializeComponent();
            dtpBday.MaxDate = DateTime.Today;

            var user = Methods.FindAccount(username);
            if (user != null)
            {
                txtUname.Text = user.Username;
                txtFname.Text = user.FirstName;
                txtLname.Text = user.LastName;
                cbRole.SelectedItem = user.Role;

                DateTime b = user.Birthdate;
                if (b < dtpBday.MinDate || b > dtpBday.MaxDate)
                {
                    b = dtpBday.MaxDate;
                }
                dtpBday.Value = b;
            }
            cbReset.Text = "Reset password to " + Methods.DefaultPassword;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string error = Methods.EditAccount(txtUname.Text, txtFname.Text, txtLname.Text,
                                                cbRole.Text, dtpBday.Value, cbReset.Checked);

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            if (cbReset.Checked)
            {
                MessageBox.Show("Saved. The password was reset to " + Methods.DefaultPassword);
            }

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cbReset_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dtpBday_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblLname_Click(object sender, EventArgs e)
        {

        }

        private void txtLname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }
    }
}
