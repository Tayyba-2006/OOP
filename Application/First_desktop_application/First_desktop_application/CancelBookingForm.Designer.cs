namespace First_desktop_application
{
    partial class CancelBookingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CancelBookingForm));
            pnlUpdateFlight = new Panel();
            btnCancelBooking = new Button();
            btnBack = new Button();
            txtEnterFlightID = new TextBox();
            lblEnterFlightID = new Label();
            lblHeading = new Label();
            pnlUpdateFlight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUpdateFlight
            // 
            pnlUpdateFlight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlUpdateFlight.BackColor = Color.MistyRose;
            pnlUpdateFlight.BorderStyle = BorderStyle.FixedSingle;
            pnlUpdateFlight.Controls.Add(btnCancelBooking);
            pnlUpdateFlight.Controls.Add(btnBack);
            pnlUpdateFlight.Controls.Add(txtEnterFlightID);
            pnlUpdateFlight.Controls.Add(lblEnterFlightID);
            pnlUpdateFlight.Location = new Point(22, 199);
            pnlUpdateFlight.Name = "pnlUpdateFlight";
            pnlUpdateFlight.Size = new Size(940, 192);
            pnlUpdateFlight.TabIndex = 3;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.BackColor = Color.Maroon;
            btnCancelBooking.Cursor = Cursors.Hand;
            btnCancelBooking.FlatStyle = FlatStyle.Flat;
            btnCancelBooking.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.Location = new Point(374, 86);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(170, 42);
            btnCancelBooking.TabIndex = 23;
            btnCancelBooking.Text = "CANCEL BOOKING";
            btnCancelBooking.UseVisualStyleBackColor = false;
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.RosyBrown;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(599, 86);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(170, 42);
            btnBack.TabIndex = 22;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // txtEnterFlightID
            // 
            txtEnterFlightID.BackColor = Color.White;
            txtEnterFlightID.BorderStyle = BorderStyle.FixedSingle;
            txtEnterFlightID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEnterFlightID.ForeColor = Color.Black;
            txtEnterFlightID.Location = new Point(60, 95);
            txtEnterFlightID.Name = "txtEnterFlightID";
            txtEnterFlightID.Size = new Size(250, 27);
            txtEnterFlightID.TabIndex = 1;
            // 
            // lblEnterFlightID
            // 
            lblEnterFlightID.BackColor = Color.Transparent;
            lblEnterFlightID.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnterFlightID.ForeColor = Color.SaddleBrown;
            lblEnterFlightID.Location = new Point(60, 65);
            lblEnterFlightID.Name = "lblEnterFlightID";
            lblEnterFlightID.Size = new Size(120, 30);
            lblEnterFlightID.TabIndex = 0;
            lblEnterFlightID.Text = "Enter Flight ID";
            lblEnterFlightID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHeading
            // 
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Segoe UI", 23.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.White;
            lblHeading.Location = new Point(334, 56);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(329, 40);
            lblHeading.TabIndex = 4;
            lblHeading.Text = "CANCEL BOOKING";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CancelBookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(lblHeading);
            Controls.Add(pnlUpdateFlight);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CancelBookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cancel Booking";
            pnlUpdateFlight.ResumeLayout(false);
            pnlUpdateFlight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUpdateFlight;
        private Button btnCancelBooking;
        private Button btnBack;
        private TextBox txtEnterFlightID;
        private Label lblEnterFlightID;
        private Label lblHeading;
    }
}