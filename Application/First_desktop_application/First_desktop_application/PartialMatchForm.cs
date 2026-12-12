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
    public partial class PartialMatchForm : Form
    {
        FlightService fs;
        public PartialMatchForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            fs = new FlightService(fr, hs);

            dgvPartialFlights.Visible = false;
            dgvPartialFlights.AutoGenerateColumns = false;
        }

        private void txtFlightID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlUpdateFlight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            List<FlightModel> flights = fs.PartialMatch(txtFlightID.Text);

            if (flights.Count > 0)
            {
                dgvPartialFlights.DataSource = flights;
                dgvPartialFlights.Visible = true;
            }
            else
            {
                MessageBox.Show("No matching flights found!");
                dgvPartialFlights.Visible = false;
            }
        }

        private void dgvPartialFlights_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
