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
    public partial class EventForm : Form
    {
        public EventForm()
        {
            InitializeComponent();
            btnAdd.Click += btnAddEvent_Click;
            btnDelete.Click += btnDeleteEvent_Click;
            RefreshGrid();

        }

        private void RefreshGrid()
        {
            MessageBox.Show("Events found: " + Methods.GetEventItems().Count);
            dgvEvents.Rows.Clear();
            foreach (var item in Methods.GetEventItems())
            {
                dgvEvents.Rows.Add(
                    item.Name,
                    item.StartDate.ToString("dd/MM/yyyy"),
                    item.EndDate.ToString("dd/MM/yyyy"),
                    item.Spots);
            }
            MessageBox.Show("Columns: " + dgvEvents.Columns.Count + ", Rows: " + dgvEvents.Rows.Count);
        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSpots.Text, out int spots))
            {
                MessageBox.Show("Spots must be a whole number.");
                return;
            }

            string error = Methods.CreateEvent(txtEVN.Text, dtpSdate.Value, dtpEDate.Value, spots);

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

          
            txtEVN.Clear();
            dtpSdate.Value = DateTime.Now;
            dtpEDate.Value = DateTime.Now;
            txtSpots.Clear();
            txtSpots.Text = "1";
            RefreshGrid();
        }

        private void btnDeleteEvent_Click(object sender, EventArgs e)
        {
            if (dgvEvents.CurrentRow == null)
            {
                MessageBox.Show("Select an event to delete.");
                return;
            }

            string name = dgvEvents.CurrentRow.Cells[0].Value?.ToString() ?? "";

            DialogResult answer = MessageBox.Show("Delete \"" + name + "\"?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            string error = Methods.DeleteEvent(name);
            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            RefreshGrid();
        }
    }
}
