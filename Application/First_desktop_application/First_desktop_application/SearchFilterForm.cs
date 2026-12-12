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
    public partial class SearchFilterForm : Form
    {
        public SearchFilterForm()
        {
            InitializeComponent();
        }

        private void btnViewFlights_Click(object sender, EventArgs e)
        {
            PartialMatchForm form = new PartialMatchForm();
            form.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNumericRange_Click(object sender, EventArgs e)
        {
            NumericRangeForm form = new NumericRangeForm();
            form.ShowDialog();

        }

        private void btnExactMatch_Click(object sender, EventArgs e)
        {
            ExactMatchForm form = new ExactMatchForm();
            form.ShowDialog();
        }
    }
}
