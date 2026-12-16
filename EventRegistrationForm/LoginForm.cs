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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            var user = Methods.Login(txtUsername.Text.Trim(), txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            else
            {
                MessageBox.Show("Login Approved! Welcome, " + user.Username);
            }
            DialogResult = DialogResult.OK;


            MainForm main = new MainForm(user.Username, user.Role);
            this.Hide();
            main.FormClosed += (s, args) => this.Close();
            main.Show();


        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
