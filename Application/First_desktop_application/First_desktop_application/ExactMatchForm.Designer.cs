namespace First_desktop_application
{
    partial class ExactMatchForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExactMatchForm));
            pnlUpdateFlight = new Panel();
            txtFlightID = new TextBox();
            lblFlightID = new Label();
            dgvExactFlights = new DataGridView();
            btnSearch = new Button();
            btnBack = new Button();
            FlightID = new DataGridViewTextBoxColumn();
            pnlUpdateFlight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExactFlights).BeginInit();
            SuspendLayout();
            // 
            // pnlUpdateFlight
            // 
            pnlUpdateFlight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlUpdateFlight.BackColor = Color.MistyRose;
            pnlUpdateFlight.BorderStyle = BorderStyle.FixedSingle;
            pnlUpdateFlight.Controls.Add(txtFlightID);
            pnlUpdateFlight.Controls.Add(lblFlightID);
            pnlUpdateFlight.Controls.Add(dgvExactFlights);
            pnlUpdateFlight.Controls.Add(btnSearch);
            pnlUpdateFlight.Controls.Add(btnBack);
            pnlUpdateFlight.Location = new Point(22, 38);
            pnlUpdateFlight.Name = "pnlUpdateFlight";
            pnlUpdateFlight.Size = new Size(940, 535);
            pnlUpdateFlight.TabIndex = 5;
            pnlUpdateFlight.Paint += pnlUpdateFlight_Paint;
            // 
            // txtFlightID
            // 
            txtFlightID.BackColor = Color.White;
            txtFlightID.BorderStyle = BorderStyle.FixedSingle;
            txtFlightID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFlightID.ForeColor = Color.Black;
            txtFlightID.Location = new Point(17, 60);
            txtFlightID.Name = "txtFlightID";
            txtFlightID.Size = new Size(330, 27);
            txtFlightID.TabIndex = 30;
            txtFlightID.TextChanged += txtFlightID_TextChanged;
            // 
            // lblFlightID
            // 
            lblFlightID.BackColor = Color.Transparent;
            lblFlightID.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFlightID.ForeColor = Color.SaddleBrown;
            lblFlightID.Location = new Point(17, 32);
            lblFlightID.Name = "lblFlightID";
            lblFlightID.Size = new Size(330, 25);
            lblFlightID.TabIndex = 29;
            lblFlightID.Text = "Enter Flight ID";
            lblFlightID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvExactFlights
            // 
            dgvExactFlights.AllowUserToAddRows = false;
            dgvExactFlights.AllowUserToDeleteRows = false;
            dgvExactFlights.AllowUserToResizeRows = false;
            dgvExactFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExactFlights.BackgroundColor = Color.MistyRose;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvExactFlights.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvExactFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExactFlights.Columns.AddRange(new DataGridViewColumn[] { FlightID });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvExactFlights.DefaultCellStyle = dataGridViewCellStyle2;
            dgvExactFlights.EnableHeadersVisualStyles = false;
            dgvExactFlights.Location = new Point(17, 121);
            dgvExactFlights.MultiSelect = false;
            dgvExactFlights.Name = "dgvExactFlights";
            dgvExactFlights.ReadOnly = true;
            dgvExactFlights.RowHeadersVisible = false;
            dgvExactFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExactFlights.Size = new Size(897, 400);
            dgvExactFlights.TabIndex = 28;
            dgvExactFlights.Visible = false;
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
            // FlightID
            // 
            FlightID.DataPropertyName = "FlightID";
            FlightID.HeaderText = "Flight ID";
            FlightID.Name = "FlightID";
            FlightID.ReadOnly = true;
            FlightID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ExactMatchForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(pnlUpdateFlight);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ExactMatchForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exact Match";
            Load += ExactMatchForm_Load;
            pnlUpdateFlight.ResumeLayout(false);
            pnlUpdateFlight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExactFlights).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUpdateFlight;
        private TextBox txtFlightID;
        private Label lblFlightID;
        private DataGridView dgvExactFlights;
        private Button btnSearch;
        private Button btnBack;
        private DataGridViewTextBoxColumn FlightID;
    }
}