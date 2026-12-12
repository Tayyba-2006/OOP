namespace First_desktop_application
{
    partial class SearchFlightForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchFlightForm));
            lblHeading = new Label();
            pnlUpdateFlight = new Panel();
            dgvFlights = new DataGridView();
            colFlightID = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colTotalSeats = new DataGridViewTextBoxColumn();
            colAvailableSeats = new DataGridViewTextBoxColumn();
            colArrival = new DataGridViewTextBoxColumn();
            colDeparture = new DataGridViewTextBoxColumn();
            btnSearch = new Button();
            txtDestination = new TextBox();
            lblDestination = new Label();
            txtOrigin = new TextBox();
            lblOrigin = new Label();
            btnBack = new Button();
            pnlUpdateFlight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFlights).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Font = new Font("Segoe UI", 23.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.White;
            lblHeading.Location = new Point(322, 9);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(354, 50);
            lblHeading.TabIndex = 2;
            lblHeading.Text = "SEARCH FLIGHTS";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            lblHeading.Click += lblHeading_Click;
            // 
            // pnlUpdateFlight
            // 
            pnlUpdateFlight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlUpdateFlight.BackColor = Color.MistyRose;
            pnlUpdateFlight.BorderStyle = BorderStyle.FixedSingle;
            pnlUpdateFlight.Controls.Add(dgvFlights);
            pnlUpdateFlight.Controls.Add(btnSearch);
            pnlUpdateFlight.Controls.Add(txtDestination);
            pnlUpdateFlight.Controls.Add(lblDestination);
            pnlUpdateFlight.Controls.Add(txtOrigin);
            pnlUpdateFlight.Controls.Add(lblOrigin);
            pnlUpdateFlight.Controls.Add(btnBack);
            pnlUpdateFlight.Location = new Point(32, 74);
            pnlUpdateFlight.Name = "pnlUpdateFlight";
            pnlUpdateFlight.Size = new Size(940, 535);
            pnlUpdateFlight.TabIndex = 3;
            pnlUpdateFlight.Paint += pnlUpdateFlight_Paint;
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
            dgvFlights.Location = new Point(20, 110);
            dgvFlights.MultiSelect = false;
            dgvFlights.Name = "dgvFlights";
            dgvFlights.ReadOnly = true;
            dgvFlights.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvFlights.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlights.Size = new Size(900, 420);
            dgvFlights.TabIndex = 28;
            dgvFlights.Visible = false;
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
            // btnSearch
            // 
            btnSearch.BackColor = Color.Maroon;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(549, 32);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(170, 42);
            btnSearch.TabIndex = 27;
            btnSearch.Text = "SEARCH ";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtDestination
            // 
            txtDestination.BackColor = Color.White;
            txtDestination.BorderStyle = BorderStyle.FixedSingle;
            txtDestination.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDestination.ForeColor = Color.Black;
            txtDestination.Location = new Point(276, 47);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(233, 27);
            txtDestination.TabIndex = 26;
            // 
            // lblDestination
            // 
            lblDestination.BackColor = Color.Transparent;
            lblDestination.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDestination.ForeColor = Color.SaddleBrown;
            lblDestination.Location = new Point(276, 19);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(330, 25);
            lblDestination.TabIndex = 25;
            lblDestination.Text = "Destination";
            lblDestination.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtOrigin
            // 
            txtOrigin.BackColor = Color.White;
            txtOrigin.BorderStyle = BorderStyle.FixedSingle;
            txtOrigin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrigin.ForeColor = Color.Black;
            txtOrigin.Location = new Point(24, 47);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.Size = new Size(233, 27);
            txtOrigin.TabIndex = 24;
            // 
            // lblOrigin
            // 
            lblOrigin.BackColor = Color.Transparent;
            lblOrigin.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigin.ForeColor = Color.SaddleBrown;
            lblOrigin.Location = new Point(24, 19);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(330, 25);
            lblOrigin.TabIndex = 23;
            lblOrigin.Text = "Origin";
            lblOrigin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.RosyBrown;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(735, 32);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(170, 42);
            btnBack.TabIndex = 22;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // SearchFlightForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(pnlUpdateFlight);
            Controls.Add(lblHeading);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SearchFlightForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Search Flight";
            Load += SearchFlightForm_Load;
            pnlUpdateFlight.ResumeLayout(false);
            pnlUpdateFlight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFlights).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeading;
        private Panel pnlUpdateFlight;
        private Button btnBack;
        private Label lblOrigin;
        private TextBox txtOrigin;
        private TextBox txtDestination;
        private Label lblDestination;
        private Button btnSearch;
        private DataGridView dgvFlights;
        private DataGridViewTextBoxColumn colFlightID;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colTotalSeats;
        private DataGridViewTextBoxColumn colAvailableSeats;
        private DataGridViewTextBoxColumn colArrival;
        private DataGridViewTextBoxColumn colDeparture;
    }
}