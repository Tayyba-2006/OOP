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
    public partial class DeleteFlightForm : Form
    {
        FlightService fs;
        public DeleteFlightForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            fs = new FlightService(fr, hs);

            pnlFlightDetails.Visible = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeleteFlight_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
       "Are you sure you want to delete this flight?",
       "Confirm Delete",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (answer == DialogResult.Yes)
            {
                bool result = fs.DeleteFlight(txtSearchFlightID.Text);

                if (result == true)
                {
                    MessageBox.Show("Flight Deleted Successfully!");

                    pnlFlightDetails.Visible = false;
                    txtSearchFlightID.Clear();
                }
                else
                {
                    MessageBox.Show("Flight could not be deleted!");
                }
            }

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

        private void lblSearchFlightID_Click(object sender, EventArgs e)
        {

        }

        private void pnlUpdateFlight_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
