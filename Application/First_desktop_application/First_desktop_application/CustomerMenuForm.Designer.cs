namespace First_desktop_application
{
    partial class CustomerMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerMenuForm));
            pnlCustomer = new Panel();
            lblFooter = new Label();
            btnViewFlights = new Button();
            btnExit = new Button();
            btnSearchFlight = new Button();
            btnBookSeat = new Button();
            btnCancelBooking = new Button();
            lblTitle = new Label();
            pnlCustomer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCustomer
            // 
            pnlCustomer.BackColor = Color.MistyRose;
            pnlCustomer.Controls.Add(lblFooter);
            pnlCustomer.Controls.Add(btnViewFlights);
            pnlCustomer.Controls.Add(btnExit);
            pnlCustomer.Controls.Add(btnSearchFlight);
            pnlCustomer.Controls.Add(btnBookSeat);
            pnlCustomer.Controls.Add(btnCancelBooking);
            pnlCustomer.Controls.Add(lblTitle);
            pnlCustomer.Location = new Point(92, 45);
            pnlCustomer.Name = "pnlCustomer";
            pnlCustomer.Size = new Size(800, 520);
            pnlCustomer.TabIndex = 1;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Georgia", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFooter.ForeColor = Color.Maroon;
            lblFooter.Location = new Point(307, 478);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(185, 16);
            lblFooter.TabIndex = 9;
            lblFooter.Text = "♡ Your Journey Starts Here ♡";
            // 
            // btnViewFlights
            // 
            btnViewFlights.BackColor = Color.Maroon;
            btnViewFlights.Cursor = Cursors.Hand;
            btnViewFlights.FlatStyle = FlatStyle.Flat;
            btnViewFlights.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewFlights.ForeColor = Color.White;
            btnViewFlights.Location = new Point(65, 148);
            btnViewFlights.Name = "btnViewFlights";
            btnViewFlights.Size = new Size(250, 55);
            btnViewFlights.TabIndex = 7;
            btnViewFlights.Text = "View Flights";
            btnViewFlights.UseVisualStyleBackColor = false;
            btnViewFlights.Click += btnViewFlights_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Maroon;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(65, 356);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(250, 55);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnSearchFlight
            // 
            btnSearchFlight.BackColor = Color.Maroon;
            btnSearchFlight.Cursor = Cursors.Hand;
            btnSearchFlight.FlatStyle = FlatStyle.Flat;
            btnSearchFlight.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchFlight.ForeColor = Color.White;
            btnSearchFlight.Location = new Point(452, 148);
            btnSearchFlight.Name = "btnSearchFlight";
            btnSearchFlight.Size = new Size(250, 55);
            btnSearchFlight.TabIndex = 5;
            btnSearchFlight.Text = "Search Flight";
            btnSearchFlight.UseVisualStyleBackColor = false;
            btnSearchFlight.Click += btnSearchFlight_Click;
            // 
            // btnBookSeat
            // 
            btnBookSeat.BackColor = Color.Maroon;
            btnBookSeat.Cursor = Cursors.Hand;
            btnBookSeat.FlatStyle = FlatStyle.Flat;
            btnBookSeat.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookSeat.ForeColor = Color.White;
            btnBookSeat.Location = new Point(65, 254);
            btnBookSeat.Name = "btnBookSeat";
            btnBookSeat.Size = new Size(250, 55);
            btnBookSeat.TabIndex = 2;
            btnBookSeat.Text = "Book Seat";
            btnBookSeat.UseVisualStyleBackColor = false;
            btnBookSeat.Click += btnBookSeat_Click;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.BackColor = Color.Maroon;
            btnCancelBooking.Cursor = Cursors.Hand;
            btnCancelBooking.FlatStyle = FlatStyle.Flat;
            btnCancelBooking.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.Location = new Point(452, 254);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(250, 55);
            btnCancelBooking.TabIndex = 1;
            btnCancelBooking.Text = "Cancel Booking";
            btnCancelBooking.UseVisualStyleBackColor = false;
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Maroon;
            lblTitle.Location = new Point(179, 66);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(454, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CUSTOMER DASHBOARD";
            // 
            // CustomerMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(pnlCustomer);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CustomerMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Menu";
            pnlCustomer.ResumeLayout(false);
            pnlCustomer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCustomer;
        private Label lblFooter;
        private Button btnViewFlights;
        private Button btnExit;
        private Button btnSearchFlight;
        private Button btnBookSeat;
        private Button btnCancelBooking;
        private Label lblTitle;
    }
}