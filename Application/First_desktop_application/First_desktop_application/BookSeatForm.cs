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
    public partial class BookSeatForm : Form
    {
        BookingService bs;

        public BookSeatForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            FlightService fs = new FlightService(fr, hs);

            BookingRepository br = new BookingRepository();

            bs = new BookingService(br, fs);
        }

        private void pnlUpdateFlight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBookSeat_Click(object sender, EventArgs e)
        {
            string id = txtEnterFlightID.Text;

            bool result = bs.BookSeat(id);

            if (result == true)
            {
                MessageBox.Show(
                    "Your seat has been booked successfully!",
                    "Booking Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtEnterFlightID.Clear();
            }
            else
            {
                MessageBox.Show(
                    "Flight not found or no seats available!",
                    "Booking Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
