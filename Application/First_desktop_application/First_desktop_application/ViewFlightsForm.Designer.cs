namespace First_desktop_application
{
    partial class ViewFlightsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewFlightsForm));
            lblHeading = new Label();
            dgvFlights = new DataGridView();
            colFlightID = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colTotalSeats = new DataGridViewTextBoxColumn();
            colAvailableSeats = new DataGridViewTextBoxColumn();
            colArrival = new DataGridViewTextBoxColumn();
            colDeparture = new DataGridViewTextBoxColumn();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFlights).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Font = new Font("Segoe UI", 23.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.White;
            lblHeading.Location = new Point(302, 27);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(400, 50);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "ALL FLIGHTS";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvFlights
            // 
            dgvFlights.AllowUserToAddRows = false;
            dgvFlights.AllowUserToDeleteRows = false;
            dgvFlights.AllowUserToOrderColumns = true;
            dgvFlights.AllowUserToResizeRows = false;
            dgvFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFlights.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvFlights.BackgroundColor = Color.MistyRose;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvFlights.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlights.Columns.AddRange(new DataGridViewColumn[] { colFlightID, colDate, colTime, colTotalSeats, colAvailableSeats, colArrival, colDeparture });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvFlights.DefaultCellStyle = dataGridViewCellStyle2;
            dgvFlights.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvFlights.EnableHeadersVisualStyles = false;
            dgvFlights.Location = new Point(50, 110);
            dgvFlights.MultiSelect = false;
            dgvFlights.Name = "dgvFlights";
            dgvFlights.ReadOnly = true;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvFlights.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlights.Size = new Size(900, 420);
            dgvFlights.TabIndex = 1;
            // 
            // colFlightID
            // 
            colFlightID.DataPropertyName = "FlightID";
            colFlightID.HeaderText = "Flight ID";
            colFlightID.Name = "colFlightID";
            colFlightID.ReadOnly = true;
            colFlightID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDate
            // 
            colDate.DataPropertyName = "Date";
            colDate.HeaderText = "Flight Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTime
            // 
            colTime.DataPropertyName = "Time";
            colTime.HeaderText = "Flight Time";
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotalSeats
            // 
            colTotalSeats.DataPropertyName = "TotalSeats";
            colTotalSeats.HeaderText = "Total Seats";
            colTotalSeats.Name = "colTotalSeats";
            colTotalSeats.ReadOnly = true;
            colTotalSeats.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAvailableSeats
            // 
            colAvailableSeats.DataPropertyName = "AvailableSeats";
            colAvailableSeats.HeaderText = "Available Seats";
            colAvailableSeats.Name = "colAvailableSeats";
            colAvailableSeats.ReadOnly = true;
            colAvailableSeats.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colArrival
            // 
            colArrival.DataPropertyName = "Arrival";
            colArrival.HeaderText = "Destination";
            colArrival.Name = "colArrival";
            colArrival.ReadOnly = true;
            colArrival.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDeparture
            // 
            colDeparture.DataPropertyName = "Departure";
            colDeparture.HeaderText = "Origin";
            colDeparture.Name = "colDeparture";
            colDeparture.ReadOnly = true;
            colDeparture.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Maroon;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(425, 555);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 42);
            btnBack.TabIndex = 2;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // ViewFlightsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(btnBack);
            Controls.Add(dgvFlights);
            Controls.Add(lblHeading);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ViewFlightsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "View All Flights";
            Load += ViewFlightsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFlights).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeading;
        private DataGridView dgvFlights;
        private Button btnBack;
        private DataGridViewTextBoxColumn colFlightID;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colTotalSeats;
        private DataGridViewTextBoxColumn colAvailableSeats;
        private DataGridViewTextBoxColumn colArrival;
        private DataGridViewTextBoxColumn colDeparture;
    }
}