using Airplane_management_system.Flight;
using Airplane_management_system.History;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace First_desktop_application
{
    public partial class SortingForm : Form
    {
        FlightService fs;
        public SortingForm()
        {
            InitializeComponent();
            FlightRepository fr = new FlightRepository();

            HistoryRepository hr = new HistoryRepository();
            HistoryService hs = new HistoryService(hr);

            fs = new FlightService(fr, hs);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SortingForm_Load(object sender, EventArgs e)
        {
            dgvSortedFlights.DataSource = fs.SortFlights();
        }

        private void dgvSortedFlights_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
