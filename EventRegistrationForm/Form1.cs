using BusinessLogicEvent;

namespace EventRegistrationForm
{
    public partial class Form1 : Form
    {
        //constructor
        public Form1()
        {
            InitializeComponent();
            dgvLog.Columns.Add("colName", "Name");
            dgvLog.Columns.Add("colEvent", "Event");
            dgvLog.Columns.Add("colDate", "Date");
            dgvLog.AllowUserToAddRows = false;
            dgvLog.ReadOnly = true;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach(var registration in Methods.GetLog())
            {
                dgvLog.Rows.Add(registration);
            }
            LoadEvents();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEvents();
        }

        //shows events in the listbox
        private void LoadEvents()
        {
            lstEvents.Items.Clear();
            List<string> events = Methods.TicketService.GetEvents();

            foreach (string name in events)
            {
                lstEvents.Items.Add(name);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            int index = lstEvents.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Please select an event.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFname.Text) || string.IsNullOrWhiteSpace(txtLname.Text))
            {
                MessageBox.Show("Please enter your first and last name.");
                return;
            }

            List<string> events = Methods.TicketService.GetEvents();
            string date = DateTime.Now.ToString("dd/MM/yyyy");

            dgvLog.Rows.Add(txtFname.Text.Trim() + " " + txtLname.Text.Trim(), events[index], date);
            txtTicket.Text = Methods.TicketService.TicketInfo(txtFname.Text.Trim(), txtLname.Text.Trim(), events[index], date);
            Methods.SaveRegistration(txtFname.Text.Trim(), txtLname.Text.Trim(), events[index], date);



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