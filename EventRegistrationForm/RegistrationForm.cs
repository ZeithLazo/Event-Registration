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
            dgvLog.AllowUserToAddRows = false;
            dgvLog.ReadOnly = true;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            RefreshLog();
            LoadEvents();
        }

        

        private void RefreshLog()
        {
            dgvLog.Rows.Clear();
            foreach (string[] r in Methods.GetLog())
            {
                dgvLog.Rows.Add(r);
            }
        }
        //shows events in the listbox
        private void LoadEvents()
        {
            lstEvents.Items.Clear();
            List<string> events = Methods.GetEvents();

            foreach (string name in events)
            {
                lstEvents.Items.Add(name);
            }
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