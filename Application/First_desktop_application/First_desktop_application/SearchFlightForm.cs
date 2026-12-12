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
using Airplane_management_system.Booking;


namespace First_desktop_application
{
    public partial class SearchFlightForm : Form
    {
        BookingService bs;
        public SearchFlightForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            FlightService fs = new FlightService(fr, hs);

            BookingRepository br = new BookingRepository();

            bs = new BookingService(br, fs);

            dgvFlights.AutoGenerateColumns = false;
            dgvFlights.Visible = false;
        }

        private void lblHeading_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchFlightForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlUpdateFlight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string dep = txtOrigin.Text;
            string arr = txtDestination.Text;

            List<FlightModel> flights = bs.SearchFlights(dep, arr);

            if (flights.Count > 0)
            {
                dgvFlights.DataSource = flights;
                dgvFlights.Visible = true;
            }
            else
            {
                MessageBox.Show(
                    "No flights are available for the selected origin and destination.",
                    "No Flights Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                dgvFlights.Visible = false;
            }
        }
    }
    
}
