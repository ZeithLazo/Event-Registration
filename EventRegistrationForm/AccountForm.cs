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

namespace EventRegistrationForm
{
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
            cbRole.SelectedIndex = 0;
            dtpBday.MaxDate = DateTime.Today;


            btnCreate.Click += btnCreate_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvAccounts.Rows.Clear();
            foreach (var user in Methods.GetAccounts())
            {
                string bday = (user.Birthdate.Year < 1900 ? "" : user.Birthdate.ToString("dd/MM/yyyy"));
                dgvAccounts.Rows.Add(user.Username, user.Role, user.FirstName, user.LastName, bday);
            }
        }

        private string? SelectedUsername()
        {
            if (dgvAccounts.CurrentRow == null)
            {
                MessageBox.Show("Select an account first.");
                return null;
            }
            return dgvAccounts.CurrentRow.Cells[0].Value?.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string error = Methods.CreateAccount(txtUname.Text, cbRole.Text, txtFname.Text, txtLname.Text, dtpBday.Value);

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            MessageBox.Show("Account created. The default password is " + Methods.DefaultPassword);

            txtUname.Clear();
            txtFname.Clear();
            txtLname.Clear();
            cbRole.SelectedIndex = 0;
            dtpBday.Value = DateTime.Today;
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string? username = SelectedUsername();
            if (username == null)
            {
                return;
            }

            using (EditAccountForm edit = new EditAccountForm(username))
            {
                if (edit.ShowDialog() == DialogResult.OK)
                {
                    RefreshGrid();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string? username = SelectedUsername();
            if (username == null)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Delete \"" + username + "\"?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            string error = Methods.DeleteAccount(username);
            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            RefreshGrid();
        }
    }
}
