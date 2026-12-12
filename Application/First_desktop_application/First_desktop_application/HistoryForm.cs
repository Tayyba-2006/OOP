using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Airplane_management_system.History;

namespace First_desktop_application
{
    public partial class HistoryForm : Form
    {
        HistoryService hs;
        public HistoryForm()
        {
            InitializeComponent();
            HistoryRepository hr = new HistoryRepository();
            hs = new HistoryService(hr);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            dgvHistory.DataSource = hs.GetHistory();
        }
    }
    
}
