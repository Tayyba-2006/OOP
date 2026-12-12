namespace First_desktop_application
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {

        }

        private void Adminbutton_Click(object sender, EventArgs e)
        {
            this.Hide();

            AdminLoginForm login = new AdminLoginForm();
            login.ShowDialog();

            this.Show();
        }

        private void Customerbutton_Click(object sender, EventArgs e)
        {
            this.Hide();

            CustomerMenuForm customer = new CustomerMenuForm();
            customer.ShowDialog();

            this.Show();
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thanks for using Airline Management System!");

            Application.Exit();
        }
    }
}
