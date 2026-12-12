using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Airplane_management_system.Flight;
using Airplane_management_system.History;

namespace First_desktop_application
{
    public partial class ExactMatchForm : Form
    {
        FlightService fs;
        public ExactMatchForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            fs = new FlightService(fr, hs);

            dgvExactFlights.AutoGenerateColumns = false;
            dgvExactFlights.Visible = false;
        }

        private void ExactMatchForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlUpdateFlight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtFlightID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            FlightModel flight = fs.ExactMatch(txtFlightID.Text);

            if (flight != null)
            {
                List<FlightModel> flights = new List<FlightModel>();
                flights.Add(flight);

                dgvExactFlights.DataSource = flights;
                dgvExactFlights.Visible = true;
            }
            else
            {
                MessageBox.Show("Flight does not exist!");
                dgvExactFlights.Visible = false;
            }
        }
    }
}
