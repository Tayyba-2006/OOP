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
    public partial class NumericRangeForm : Form
    {
        FlightService fs;
        public NumericRangeForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            fs = new FlightService(fr, hs);

            dgvNumericFlights.AutoGenerateColumns = false;
            dgvNumericFlights.Visible = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int min = Convert.ToInt32(txtMinSeats.Text);
            int max = Convert.ToInt32(txtMaxSeats.Text);

            if (min > max)
            {
                MessageBox.Show("Minimum seats cannot be greater than maximum seats!");
                dgvNumericFlights.Visible = false;
            }
            else
            {
                List<FlightModel> flights = fs.NumericRange(min, max);

                if (flights.Count > 0)
                {
                    dgvNumericFlights.DataSource = flights;
                    dgvNumericFlights.Visible = true;
                }
                else
                {
                    MessageBox.Show("No flights found in this range!");
                    dgvNumericFlights.Visible = false;
                }
            }

        }
    }
}
