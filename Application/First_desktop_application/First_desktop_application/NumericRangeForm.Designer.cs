namespace First_desktop_application
{
    partial class NumericRangeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NumericRangeForm));
            pnlFlightDetails = new Panel();
            dgvNumericFlights = new DataGridView();
            btnBack = new Button();
            btnSearch = new Button();
            txtMaxSeats = new TextBox();
            lblMaxSeats = new Label();
            txtMinSeats = new TextBox();
            lblMinSeats = new Label();
            colFlightID = new DataGridViewTextBoxColumn();
            colTotalSeats = new DataGridViewTextBoxColumn();
            pnlFlightDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNumericFlights).BeginInit();
            SuspendLayout();
            // 
            // pnlFlightDetails
            // 
            pnlFlightDetails.BackColor = Color.MistyRose;
            pnlFlightDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlFlightDetails.Controls.Add(dgvNumericFlights);
            pnlFlightDetails.Controls.Add(btnBack);
            pnlFlightDetails.Controls.Add(btnSearch);
            pnlFlightDetails.Controls.Add(txtMaxSeats);
            pnlFlightDetails.Controls.Add(lblMaxSeats);
            pnlFlightDetails.Controls.Add(txtMinSeats);
            pnlFlightDetails.Controls.Add(lblMinSeats);
            pnlFlightDetails.Location = new Point(29, 41);
            pnlFlightDetails.Name = "pnlFlightDetails";
            pnlFlightDetails.Size = new Size(940, 535);
            pnlFlightDetails.TabIndex = 1;
            // 
            // dgvNumericFlights
            // 
            dgvNumericFlights.AllowUserToAddRows = false;
            dgvNumericFlights.AllowUserToDeleteRows = false;
            dgvNumericFlights.AllowUserToOrderColumns = true;
            dgvNumericFlights.AllowUserToResizeRows = false;
            dgvNumericFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNumericFlights.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvNumericFlights.BackgroundColor = Color.MistyRose;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvNumericFlights.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvNumericFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNumericFlights.Columns.AddRange(new DataGridViewColumn[] { colFlightID, colTotalSeats });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvNumericFlights.DefaultCellStyle = dataGridViewCellStyle2;
            dgvNumericFlights.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvNumericFlights.EnableHeadersVisualStyles = false;
            dgvNumericFlights.Location = new Point(13, 105);
            dgvNumericFlights.MultiSelect = false;
            dgvNumericFlights.Name = "dgvNumericFlights";
            dgvNumericFlights.ReadOnly = true;
            dgvNumericFlights.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvNumericFlights.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvNumericFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNumericFlights.Size = new Size(900, 420);
            dgvNumericFlights.TabIndex = 30;
            dgvNumericFlights.Visible = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.RosyBrown;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(755, 57);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(170, 42);
            btnBack.TabIndex = 29;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Maroon;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(755, 9);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(170, 42);
            btnSearch.TabIndex = 28;
            btnSearch.Text = "SEARCH ";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtMaxSeats
            // 
            txtMaxSeats.BackColor = Color.White;
            txtMaxSeats.BorderStyle = BorderStyle.FixedSingle;
            txtMaxSeats.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaxSeats.ForeColor = Color.Black;
            txtMaxSeats.Location = new Point(386, 54);
            txtMaxSeats.Name = "txtMaxSeats";
            txtMaxSeats.Size = new Size(330, 27);
            txtMaxSeats.TabIndex = 17;
            // 
            // lblMaxSeats
            // 
            lblMaxSeats.BackColor = Color.Transparent;
            lblMaxSeats.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaxSeats.ForeColor = Color.SaddleBrown;
            lblMaxSeats.Location = new Point(386, 26);
            lblMaxSeats.Name = "lblMaxSeats";
            lblMaxSeats.Size = new Size(330, 25);
            lblMaxSeats.TabIndex = 16;
            lblMaxSeats.Text = "Enter maximum Total Seats:";
            lblMaxSeats.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMinSeats
            // 
            txtMinSeats.BackColor = Color.White;
            txtMinSeats.BorderStyle = BorderStyle.FixedSingle;
            txtMinSeats.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMinSeats.ForeColor = Color.Black;
            txtMinSeats.Location = new Point(25, 54);
            txtMinSeats.Name = "txtMinSeats";
            txtMinSeats.Size = new Size(330, 27);
            txtMinSeats.TabIndex = 10;
            // 
            // lblMinSeats
            // 
            lblMinSeats.BackColor = Color.Transparent;
            lblMinSeats.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMinSeats.ForeColor = Color.SaddleBrown;
            lblMinSeats.Location = new Point(25, 26);
            lblMinSeats.Name = "lblMinSeats";
            lblMinSeats.Size = new Size(330, 25);
            lblMinSeats.TabIndex = 3;
            lblMinSeats.Text = "Enter minimum Total Seats:";
            lblMinSeats.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // colFlightID
            // 
            colFlightID.DataPropertyName = "FlightID";
            colFlightID.HeaderText = "Flight ID";
            colFlightID.Name = "colFlightID";
            colFlightID.ReadOnly = true;
            colFlightID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotalSeats
            // 
            colTotalSeats.DataPropertyName = "TotalSeats";
            colTotalSeats.HeaderText = "Total Seats";
            colTotalSeats.Name = "colTotalSeats";
            colTotalSeats.ReadOnly = true;
            colTotalSeats.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // NumericRangeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(pnlFlightDetails);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "NumericRangeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Numeric Range";
            pnlFlightDetails.ResumeLayout(false);
            pnlFlightDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNumericFlights).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFlightDetails;
        private TextBox txtMaxSeats;
        private Label lblMaxSeats;
        private TextBox txtMinSeats;
        private Label lblMinSeats;
        private Button btnSearch;
        private Button btnBack;
        private DataGridView dgvNumericFlights;
        private DataGridViewTextBoxColumn colFlightID;
        private DataGridViewTextBoxColumn colTotalSeats;
    }
}