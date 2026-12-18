using BusinessLogicEvent;

namespace EventRegistrationForm
{
    public partial class RegistrationForm : Form
    {
        //constructor
        public RegistrationForm()
        {
            InitializeComponent();
            dgvLog.Columns.Add("colName", "Name");
            dgvLog.Columns.Add("colEvent", "Event");
            dgvLog.Columns.Add("colDate", "Date");
            dgvLog.Columns.Add("colId", "RegId");
            dgvLog.Columns["colId"].Visible = true;
            dgvLog.AllowUserToAddRows = false;
            dgvLog.ReadOnly = true;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            
            txtSearch.TextChanged += (s, e) => RefreshLog();
            cbEventFilter.SelectedIndexChanged += (s, e) => RefreshLog();
            btnSave.Click += SaveTicket_Click;
            btnCancel.Click += btnCancel_Click;
            btnClear.Click += btnClear_Click;

            RefreshLog();
            LoadEvents();
        }

        

        private void RefreshLog()
        {
            string filter = cbEventFilter.SelectedItem?.ToString() ?? "";
            if (filter == "All events") filter = "";

            dgvLog.Rows.Clear();
            foreach (string[] r in Methods.GetLog(txtSearch.Text, filter))
            {
                dgvLog.Rows.Add(r);
            }
        }
        
        private void LoadEvents()
        {
            lstEvents.Items.Clear();
            cbEventFilter.Items.Clear();
            cbEventFilter.Items.Add("All events");

            foreach (string name in Methods.GetEvents())
            {
                lstEvents.Items.Add(name);
                cbEventFilter.Items.Add(name);
            }
            cbEventFilter.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string eventName = lstEvents.SelectedItem?.ToString() ?? "";

            string error = Methods.Register(txtFname.Text, txtLname.Text, eventName, out string ticket);
            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            txtTicket.Text = ticket;
            RefreshLog();

            txtFname.Clear();
            txtLname.Clear();
            txtFname.Focus();
        }

        public void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvLog.CurrentRow == null)
            {
                MessageBox.Show("Select a registration to cancel.");
                return;
            }

            string name = dgvLog.CurrentRow.Cells["colName"].Value?.ToString() ?? "";
            string ev = dgvLog.CurrentRow.Cells["colEvent"].Value?.ToString() ?? "";
            string id = dgvLog.CurrentRow.Cells["colId"].Value?.ToString() ?? "";

            DialogResult answer = MessageBox.Show(
                $"Cancel the registration of {name} for \"{ev}\"?",
                "Confirm cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            string error = Methods.CancelRegistration(id);
            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            txtTicket.Clear();
            RefreshLog();
        
        }

        public void SaveTicket_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Text file (*.txt)|*.txt";
            dlg.FileName = "Ticket.txt";
            if (dlg.ShowDialog() != DialogResult.OK) return;

            string error = Methods.SaveTicketToFile(dlg.FileName, txtTicket.Text);
            MessageBox.Show(error == "" ? "Ticket saved." : error);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cbEventFilter.SelectedIndex = 0;   
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void LnameLbl_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void TLPform_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}