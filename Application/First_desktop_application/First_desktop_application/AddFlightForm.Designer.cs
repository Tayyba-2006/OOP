namespace First_desktop_application
{
    partial class AddFlightForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddFlightForm));
            pnlFlightDetails = new Panel();
            btnBack = new Button();
            btnSaveFlight = new Button();
            dtpFlightTime = new DateTimePicker();
            dtpFlightDate = new DateTimePicker();
            txtSeats = new TextBox();
            txtDestination = new TextBox();
            txtOrigin = new TextBox();
            lblDestination = new Label();
            lblOrigin = new Label();
            lblFlightTime = new Label();
            lblSeats = new Label();
            lblFlightDate = new Label();
            txtFlightID = new TextBox();
            lblFlightID = new Label();
            lblHeading = new Label();
            pnlFlightDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFlightDetails
            // 
            pnlFlightDetails.BackColor = Color.MistyRose;
            pnlFlightDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlFlightDetails.Controls.Add(btnBack);
            pnlFlightDetails.Controls.Add(btnSaveFlight);
            pnlFlightDetails.Controls.Add(dtpFlightTime);
            pnlFlightDetails.Controls.Add(dtpFlightDate);
            pnlFlightDetails.Controls.Add(txtSeats);
            pnlFlightDetails.Controls.Add(txtDestination);
            pnlFlightDetails.Controls.Add(txtOrigin);
            pnlFlightDetails.Controls.Add(lblDestination);
            pnlFlightDetails.Controls.Add(lblOrigin);
            pnlFlightDetails.Controls.Add(lblFlightTime);
            pnlFlightDetails.Controls.Add(lblSeats);
            pnlFlightDetails.Controls.Add(lblFlightDate);
            pnlFlightDetails.Controls.Add(txtFlightID);
            pnlFlightDetails.Controls.Add(lblFlightID);
            pnlFlightDetails.Location = new Point(50, 100);
            pnlFlightDetails.Name = "pnlFlightDetails";
            pnlFlightDetails.Size = new Size(900, 470);
            pnlFlightDetails.TabIndex = 0;
            pnlFlightDetails.Paint += pnlFlightDetails_Paint;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.RosyBrown;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(500, 410);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 42);
            btnBack.TabIndex = 15;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSaveFlight
            // 
            btnSaveFlight.BackColor = Color.Maroon;
            btnSaveFlight.Cursor = Cursors.Hand;
            btnSaveFlight.FlatStyle = FlatStyle.Flat;
            btnSaveFlight.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveFlight.ForeColor = Color.White;
            btnSaveFlight.Location = new Point(250, 410);
            btnSaveFlight.Name = "btnSaveFlight";
            btnSaveFlight.Size = new Size(170, 42);
            btnSaveFlight.TabIndex = 14;
            btnSaveFlight.Text = "SAVE FLIGHT";
            btnSaveFlight.UseVisualStyleBackColor = false;
            btnSaveFlight.Click += btnSaveFlight_Click;
            // 
            // dtpFlightTime
            // 
            dtpFlightTime.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFlightTime.CalendarMonthBackground = Color.White;
            dtpFlightTime.CustomFormat = "";
            dtpFlightTime.Format = DateTimePickerFormat.Time;
            dtpFlightTime.Location = new Point(500, 265);
            dtpFlightTime.Name = "dtpFlightTime";
            dtpFlightTime.ShowUpDown = true;
            dtpFlightTime.Size = new Size(330, 23);
            dtpFlightTime.TabIndex = 13;
            // 
            // dtpFlightDate
            // 
            dtpFlightDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFlightDate.CalendarMonthBackground = Color.White;
            dtpFlightDate.CustomFormat = "dd-MM-yyyy";
            dtpFlightDate.Format = DateTimePickerFormat.Custom;
            dtpFlightDate.Location = new Point(55, 265);
            dtpFlightDate.Name = "dtpFlightDate";
            dtpFlightDate.Size = new Size(330, 23);
            dtpFlightDate.TabIndex = 12;
            // 
            // txtSeats
            // 
            txtSeats.BackColor = Color.White;
            txtSeats.BorderStyle = BorderStyle.FixedSingle;
            txtSeats.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSeats.ForeColor = Color.Black;
            txtSeats.Location = new Point(500, 175);
            txtSeats.Name = "txtSeats";
            txtSeats.Size = new Size(330, 27);
            txtSeats.TabIndex = 10;
            // 
            // txtDestination
            // 
            txtDestination.BackColor = Color.White;
            txtDestination.BorderStyle = BorderStyle.FixedSingle;
            txtDestination.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDestination.ForeColor = Color.Black;
            txtDestination.Location = new Point(500, 85);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(330, 27);
            txtDestination.TabIndex = 9;
            // 
            // txtOrigin
            // 
            txtOrigin.BackColor = Color.White;
            txtOrigin.BorderStyle = BorderStyle.FixedSingle;
            txtOrigin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrigin.ForeColor = Color.Black;
            txtOrigin.Location = new Point(55, 175);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.Size = new Size(330, 27);
            txtOrigin.TabIndex = 8;
            // 
            // lblDestination
            // 
            lblDestination.BackColor = Color.Transparent;
            lblDestination.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDestination.ForeColor = Color.SaddleBrown;
            lblDestination.Location = new Point(500, 55);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(330, 25);
            lblDestination.TabIndex = 7;
            lblDestination.Text = "Destination";
            lblDestination.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOrigin
            // 
            lblOrigin.BackColor = Color.Transparent;
            lblOrigin.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigin.ForeColor = Color.SaddleBrown;
            lblOrigin.Location = new Point(55, 145);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(330, 25);
            lblOrigin.TabIndex = 6;
            lblOrigin.Text = "Origin";
            lblOrigin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFlightTime
            // 
            lblFlightTime.BackColor = Color.Transparent;
            lblFlightTime.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFlightTime.ForeColor = Color.SaddleBrown;
            lblFlightTime.Location = new Point(500, 235);
            lblFlightTime.Name = "lblFlightTime";
            lblFlightTime.Size = new Size(330, 25);
            lblFlightTime.TabIndex = 5;
            lblFlightTime.Text = "Flight Time";
            lblFlightTime.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSeats
            // 
            lblSeats.BackColor = Color.Transparent;
            lblSeats.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeats.ForeColor = Color.SaddleBrown;
            lblSeats.Location = new Point(500, 145);
            lblSeats.Name = "lblSeats";
            lblSeats.Size = new Size(330, 25);
            lblSeats.TabIndex = 3;
            lblSeats.Text = "Total Seats";
            lblSeats.TextAlign = ContentAlignment.MiddleLeft;
            lblSeats.Click += label2_Click;
            // 
            // lblFlightDate
            // 
            lblFlightDate.BackColor = Color.Transparent;
            lblFlightDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFlightDate.ForeColor = Color.SaddleBrown;
            lblFlightDate.Location = new Point(55, 235);
            lblFlightDate.Name = "lblFlightDate";
            lblFlightDate.Size = new Size(330, 25);
            lblFlightDate.TabIndex = 2;
            lblFlightDate.Text = "Flight Date";
            lblFlightDate.TextAlign = ContentAlignment.MiddleLeft;
            lblFlightDate.Click += lblDeparture_Click;
            // 
            // txtFlightID
            // 
            txtFlightID.BackColor = Color.White;
            txtFlightID.BorderStyle = BorderStyle.FixedSingle;
            txtFlightID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFlightID.ForeColor = Color.Black;
            txtFlightID.Location = new Point(55, 85);
            txtFlightID.Name = "txtFlightID";
            txtFlightID.Size = new Size(330, 27);
            txtFlightID.TabIndex = 1;
            // 
            // lblFlightID
            // 
            lblFlightID.BackColor = Color.Transparent;
            lblFlightID.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFlightID.ForeColor = Color.SaddleBrown;
            lblFlightID.Location = new Point(55, 55);
            lblFlightID.Name = "lblFlightID";
            lblFlightID.Size = new Size(330, 25);
            lblFlightID.TabIndex = 0;
            lblFlightID.Text = "Flight ID";
            lblFlightID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHeading
            // 
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Segoe UI", 23.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.White;
            lblHeading.Location = new Point(300, 25);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(400, 50);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "ADD NEW FLIGHT";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AddFlightForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(lblHeading);
            Controls.Add(pnlFlightDetails);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AddFlightForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New Flight";
            Load += AddFlightForm_Load;
            pnlFlightDetails.ResumeLayout(false);
            pnlFlightDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFlightDetails;
        private Label lblHeading;
        private TextBox txtFlightID;
        private Label lblFlightID;
        private Label lblFlightTime;
        private Label lblPrice;
        private Label lblSeats;
        private Label lblFlightDate;
        private Label lblDestination;
        private Label lblOrigin;
        private TextBox txtPrice;
        private TextBox txtSeats;
        private TextBox txtDestination;
        private TextBox txtOrigin;
        private DateTimePicker dtpFlightTime;
        private DateTimePicker dtpFlightDate;
        private Button btnSaveFlight;
        private Button btnBack;
    }
}