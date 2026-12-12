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
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You have successfully logged out!");

            this.Close();
        }

        private void btnAddFlight_Click(object sender, EventArgs e)
        {
            AddFlightForm addFlight = new AddFlightForm();
            addFlight.ShowDialog();
        }

        private void btnViewFlights_Click(object sender, EventArgs e)
        {
            ViewFlightsForm viewFlights = new ViewFlightsForm();
            viewFlights.ShowDialog();
        }

        private void btnSearchFilter_Click(object sender, EventArgs e)
        {
            SearchFilterForm searchFilter = new SearchFilterForm();
            searchFilter.ShowDialog();
        }

        private void btnUpdateFlight_Click(object sender, EventArgs e)
        {
            UpdateFlightForm updateForm = new UpdateFlightForm();
            updateForm.ShowDialog();
        }

        private void btnDeleteFlight_Click(object sender, EventArgs e)
        {
            DeleteFlightForm form = new DeleteFlightForm();
            form.ShowDialog();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HistoryForm history = new HistoryForm();
            history.ShowDialog();
        }

        private void btnSortFlights_Click(object sender, EventArgs e)
        {
            SortingForm sorting = new SortingForm();
            sorting.ShowDialog();
        }
    }
}
