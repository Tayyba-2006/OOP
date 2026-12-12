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
    public partial class CustomerMenuForm : Form
    {
        public CustomerMenuForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnViewFlights_Click(object sender, EventArgs e)
        {
            ViewFlightsForm viewFlights = new ViewFlightsForm();
            viewFlights.ShowDialog();
        }

        private void btnSearchFlight_Click(object sender, EventArgs e)
        {
            SearchFlightForm search = new SearchFlightForm();
            search.ShowDialog();
        }

        private void btnBookSeat_Click(object sender, EventArgs e)
        {
            BookSeatForm book = new BookSeatForm();
            book.ShowDialog();
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            CancelBookingForm cancel = new CancelBookingForm();
            cancel.ShowDialog();

        }
    }
}
