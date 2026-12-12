using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace First_desktop_application
{
    public partial class AdminLoginForm : Form
    {
        int attempts = 0;
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void labelUsername_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void AdminLoginForm_Load(object sender, EventArgs e)
        {

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Admin" && txtPassword.Text == "456")
            {
                MessageBox.Show("Login successful!");

                attempts = 0;
                this.Hide();

                AdminMenuForm admin = new AdminMenuForm();
                admin.ShowDialog();

                this.Close();
            }
            else
            {
                attempts++;

                MessageBox.Show("Incorrect login credentials. Please try again.");

                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();

                if (attempts == 3)
                {
                    MessageBox.Show("Login failed! Maximum attempts reached.");
                    this.Close();
                }
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
