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
    public partial class CancelBookingForm : Form
    {
        BookingService bs;

        public CancelBookingForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            FlightService fs = new FlightService(fr, hs);

            BookingRepository br = new BookingRepository();

            bs = new BookingService(br, fs);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            string id = txtEnterFlightID.Text;

            bool result = bs.CancelBooking(id);

            if (result == true)
            {
                MessageBox.Show(
                    "Your booking has been cancelled successfully!",
                    "Cancellation Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtEnterFlightID.Clear();
            }
            else
            {
                MessageBox.Show(
                    "No booking found for this Flight ID!",
                    "Cancellation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
