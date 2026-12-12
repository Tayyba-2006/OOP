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
    public partial class AddFlightForm : Form
    {
        public AddFlightForm()
        {
            InitializeComponent();
        }

        private void AddFlightForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblDeparture_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlFlightDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSaveFlight_Click(object sender, EventArgs e)
        {
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            FlightService fs = new FlightService(fr, hs);

            FlightModel flight = new FlightModel();

            flight.FlightID = txtFlightID.Text;
            flight.Departure = txtOrigin.Text;
            flight.Arrival = txtDestination.Text;
            flight.Date = dtpFlightDate.Value.ToString("yyyy-MM-dd");
            flight.Time = dtpFlightTime.Value.ToString("HH:mm:ss");
            flight.TotalSeats = Convert.ToInt32(txtSeats.Text);
            flight.AvailableSeats = flight.TotalSeats;

            bool result = fs.AddFlight(flight);

            if (result == true)
            {
                MessageBox.Show("Flight Added Successfully!");
            }
            else
            {
                MessageBox.Show("Flight ID already exists!");
            }
        }
    }
    
}
