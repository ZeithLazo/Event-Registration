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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var user = BusinessLogicEvent.Methods.Login(txtUsername.Text, txtPassword.Text);
            if(user != null)
            {
                if (user.Role == "Admin")
                {
                    MessageBox.Show("Login successful! Welcome, Admin.");
                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Hide();
                }
                else if (user.Role == "Staff")
                {
                    MessageBox.Show("Login successful! Welcome, Staff.");
                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
            DialogResult = DialogResult.OK;
        }
    }
}
