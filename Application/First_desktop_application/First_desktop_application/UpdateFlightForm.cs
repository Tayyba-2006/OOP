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
    public partial class UpdateFlightForm : Form
    {
        FlightService fs;
        public UpdateFlightForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            fs = new FlightService(fr, hs);

            pnlFlightDetails.Visible = false;
        }

        private void pnlFlightDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSaveFlight_Click(object sender, EventArgs e)
        {
            FlightModel flight = new FlightModel();

            flight.FlightID = txtFlightID.Text;
            flight.Departure = txtOrigin.Text;
            flight.Arrival = txtDestination.Text;
            flight.Date = dtpFlightDate.Value.ToString("yyyy-MM-dd");
            flight.Time = dtpFlightTime.Value.ToString("HH:mm:ss");
            flight.TotalSeats = Convert.ToInt32(txtSeats.Text);

            bool result = fs.UpdateFlight(txtSearchFlightID.Text, flight);

            if (result == true)
            {
                MessageBox.Show("Flight Updated Successfully!");
            }
            else
            {
                MessageBox.Show("Flight could not be updated!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtSearchFlightID.Text;

            FlightModel flight = fs.GetFlightById(id);

            if (flight == null)
            {
                MessageBox.Show("Flight does not exist!");
                pnlFlightDetails.Visible = false;
            }
            else
            {
                pnlFlightDetails.Visible = true;

                txtFlightID.Text = flight.FlightID;
                txtOrigin.Text = flight.Departure;
                txtDestination.Text = flight.Arrival;
                txtSeats.Text = flight.TotalSeats.ToString();

                dtpFlightDate.Value = Convert.ToDateTime(flight.Date);
                dtpFlightTime.Value = DateTime.Parse(flight.Time);
            }

        }
    }
}
