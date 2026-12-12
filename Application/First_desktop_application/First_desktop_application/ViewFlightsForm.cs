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
    public partial class ViewFlightsForm : Form
    {
        FlightService fs;
        public ViewFlightsForm()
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

        private void ViewFlightsForm_Load(object sender, EventArgs e)
        {
            dgvFlights.DataSource = fs.GetAllFlights();
        }
       
    }
}
