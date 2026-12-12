namespace First_desktop_application
{
    partial class SortingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SortingForm));
            lblHeading = new Label();
            dgvSortedFlights = new DataGridView();
            btnBack = new Button();
            FlightID = new DataGridViewTextBoxColumn();
            FlightOrigin = new DataGridViewTextBoxColumn();
            FlightDestination = new DataGridViewTextBoxColumn();
            AvailableSeats = new DataGridViewTextBoxColumn();
            TotalSeats = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            Time = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSortedFlights).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Font = new Font("Segoe UI", 23.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.White;
            lblHeading.Location = new Point(330, 24);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(354, 50);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "SORT FLIGHTS";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvSortedFlights
            // 
            dgvSortedFlights.AllowUserToAddRows = false;
            dgvSortedFlights.AllowUserToDeleteRows = false;
            dgvSortedFlights.AllowUserToResizeRows = false;
            dgvSortedFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSortedFlights.BackgroundColor = Color.MistyRose;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvSortedFlights.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSortedFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSortedFlights.Columns.AddRange(new DataGridViewColumn[] { FlightID, FlightOrigin, FlightDestination, AvailableSeats, TotalSeats, Date, Time });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSortedFlights.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSortedFlights.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvSortedFlights.EnableHeadersVisualStyles = false;
            dgvSortedFlights.Location = new Point(23, 101);
            dgvSortedFlights.MultiSelect = false;
            dgvSortedFlights.Name = "dgvSortedFlights";
            dgvSortedFlights.ReadOnly = true;
            dgvSortedFlights.RowHeadersVisible = false;
            dgvSortedFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSortedFlights.Size = new Size(940, 450);
            dgvSortedFlights.TabIndex = 3;
            dgvSortedFlights.CellContentClick += dgvSortedFlights_CellContentClick;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Maroon;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(421, 557);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 42);
            btnBack.TabIndex = 4;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // FlightID
            // 
            FlightID.DataPropertyName = "FlightID";
            FlightID.HeaderText = "Flight ID";
            FlightID.Name = "FlightID";
            FlightID.ReadOnly = true;
            FlightID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // FlightOrigin
            // 
            FlightOrigin.DataPropertyName = "Departure";
            FlightOrigin.HeaderText = "Origin";
            FlightOrigin.Name = "FlightOrigin";
            FlightOrigin.ReadOnly = true;
            FlightOrigin.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // FlightDestination
            // 
            FlightDestination.DataPropertyName = "Arrival";
            FlightDestination.HeaderText = "Destination";
            FlightDestination.Name = "FlightDestination";
            FlightDestination.ReadOnly = true;
            FlightDestination.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // AvailableSeats
            // 
            AvailableSeats.DataPropertyName = "AvailableSeats";
            AvailableSeats.HeaderText = "Available Seats";
            AvailableSeats.Name = "AvailableSeats";
            AvailableSeats.ReadOnly = true;
            AvailableSeats.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // TotalSeats
            // 
            TotalSeats.DataPropertyName = "TotalSeats";
            TotalSeats.HeaderText = "Total Seats";
            TotalSeats.Name = "TotalSeats";
            TotalSeats.ReadOnly = true;
            TotalSeats.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Date
            // 
            Date.DataPropertyName = "Date";
            Date.HeaderText = "Flight Date";
            Date.Name = "Date";
            Date.ReadOnly = true;
            Date.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Time
            // 
            Time.DataPropertyName = "Time";
            Time.HeaderText = "Flight Time";
            Time.Name = "Time";
            Time.ReadOnly = true;
            Time.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // SortingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(btnBack);
            Controls.Add(dgvSortedFlights);
            Controls.Add(lblHeading);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SortingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sorting Form";
            Load += SortingForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSortedFlights).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeading;
        private DataGridView dgvSortedFlights;
        private Button btnBack;
        private DataGridViewTextBoxColumn FlightID;
        private DataGridViewTextBoxColumn FlightOrigin;
        private DataGridViewTextBoxColumn FlightDestination;
        private DataGridViewTextBoxColumn AvailableSeats;
        private DataGridViewTextBoxColumn TotalSeats;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Time;
    }
}