namespace First_desktop_application
{
    partial class AdminMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMenuForm));
            pnlAdmin = new Panel();
            lblFooter = new Label();
            btnDeleteFlight = new Button();
            btnViewFlights = new Button();
            btnLogout = new Button();
            btnSearchFilter = new Button();
            btnSortFlights = new Button();
            btnUpdateFlight = new Button();
            btnHistory = new Button();
            btnAddFlight = new Button();
            lblTitle = new Label();
            pnlAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAdmin
            // 
            pnlAdmin.BackColor = Color.MistyRose;
            pnlAdmin.Controls.Add(lblFooter);
            pnlAdmin.Controls.Add(btnDeleteFlight);
            pnlAdmin.Controls.Add(btnViewFlights);
            pnlAdmin.Controls.Add(btnLogout);
            pnlAdmin.Controls.Add(btnSearchFilter);
            pnlAdmin.Controls.Add(btnSortFlights);
            pnlAdmin.Controls.Add(btnUpdateFlight);
            pnlAdmin.Controls.Add(btnHistory);
            pnlAdmin.Controls.Add(btnAddFlight);
            pnlAdmin.Controls.Add(lblTitle);
            pnlAdmin.Location = new Point(100, 50);
            pnlAdmin.Name = "pnlAdmin";
            pnlAdmin.Size = new Size(800, 520);
            pnlAdmin.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Georgia", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFooter.ForeColor = Color.Maroon;
            lblFooter.Location = new Point(299, 483);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(221, 16);
            lblFooter.TabIndex = 9;
            lblFooter.Text = "♡ Manage Your Flights with Ease ♡";
            // 
            // btnDeleteFlight
            // 
            btnDeleteFlight.BackColor = Color.Maroon;
            btnDeleteFlight.Cursor = Cursors.Hand;
            btnDeleteFlight.FlatStyle = FlatStyle.Flat;
            btnDeleteFlight.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteFlight.ForeColor = Color.White;
            btnDeleteFlight.Location = new Point(77, 406);
            btnDeleteFlight.Name = "btnDeleteFlight";
            btnDeleteFlight.Size = new Size(250, 55);
            btnDeleteFlight.TabIndex = 8;
            btnDeleteFlight.Text = "Delete Flight";
            btnDeleteFlight.UseVisualStyleBackColor = false;
            btnDeleteFlight.Click += btnDeleteFlight_Click;
            // 
            // btnViewFlights
            // 
            btnViewFlights.BackColor = Color.Maroon;
            btnViewFlights.Cursor = Cursors.Hand;
            btnViewFlights.FlatStyle = FlatStyle.Flat;
            btnViewFlights.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewFlights.ForeColor = Color.White;
            btnViewFlights.Location = new Point(77, 228);
            btnViewFlights.Name = "btnViewFlights";
            btnViewFlights.Size = new Size(250, 55);
            btnViewFlights.TabIndex = 7;
            btnViewFlights.Text = "View Flights";
            btnViewFlights.UseVisualStyleBackColor = false;
            btnViewFlights.Click += btnViewFlights_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Maroon;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(491, 406);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(250, 55);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnSearchFilter
            // 
            btnSearchFilter.BackColor = Color.Maroon;
            btnSearchFilter.Cursor = Cursors.Hand;
            btnSearchFilter.FlatStyle = FlatStyle.Flat;
            btnSearchFilter.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchFilter.ForeColor = Color.White;
            btnSearchFilter.Location = new Point(491, 320);
            btnSearchFilter.Name = "btnSearchFilter";
            btnSearchFilter.Size = new Size(250, 55);
            btnSearchFilter.TabIndex = 5;
            btnSearchFilter.Text = "Search And Filter";
            btnSearchFilter.UseVisualStyleBackColor = false;
            btnSearchFilter.Click += btnSearchFilter_Click;
            // 
            // btnSortFlights
            // 
            btnSortFlights.BackColor = Color.Maroon;
            btnSortFlights.Cursor = Cursors.Hand;
            btnSortFlights.FlatStyle = FlatStyle.Flat;
            btnSortFlights.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSortFlights.ForeColor = Color.White;
            btnSortFlights.Location = new Point(491, 136);
            btnSortFlights.Name = "btnSortFlights";
            btnSortFlights.Size = new Size(250, 55);
            btnSortFlights.TabIndex = 4;
            btnSortFlights.Text = "Sort Flights";
            btnSortFlights.UseVisualStyleBackColor = false;
            btnSortFlights.Click += btnSortFlights_Click;
            // 
            // btnUpdateFlight
            // 
            btnUpdateFlight.BackColor = Color.Maroon;
            btnUpdateFlight.Cursor = Cursors.Hand;
            btnUpdateFlight.FlatStyle = FlatStyle.Flat;
            btnUpdateFlight.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateFlight.ForeColor = Color.White;
            btnUpdateFlight.Location = new Point(77, 320);
            btnUpdateFlight.Name = "btnUpdateFlight";
            btnUpdateFlight.Size = new Size(250, 55);
            btnUpdateFlight.TabIndex = 3;
            btnUpdateFlight.Text = "Update Flight";
            btnUpdateFlight.UseVisualStyleBackColor = false;
            btnUpdateFlight.Click += btnUpdateFlight_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.Maroon;
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(491, 228);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(250, 55);
            btnHistory.TabIndex = 2;
            btnHistory.Text = "History";
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnAddFlight
            // 
            btnAddFlight.BackColor = Color.Maroon;
            btnAddFlight.Cursor = Cursors.Hand;
            btnAddFlight.FlatStyle = FlatStyle.Flat;
            btnAddFlight.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddFlight.ForeColor = Color.White;
            btnAddFlight.Location = new Point(77, 136);
            btnAddFlight.Name = "btnAddFlight";
            btnAddFlight.Size = new Size(250, 55);
            btnAddFlight.TabIndex = 1;
            btnAddFlight.Text = "Add Flight";
            btnAddFlight.UseVisualStyleBackColor = false;
            btnAddFlight.Click += btnAddFlight_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Maroon;
            lblTitle.Location = new Point(223, 61);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(378, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ADMIN DASHBOARD";
            lblTitle.Click += lblTitle_Click;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(pnlAdmin);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Menu";
            pnlAdmin.ResumeLayout(false);
            pnlAdmin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAdmin;
        private Label lblTitle;
        private Button btnAddFlight;
        private Button btnHistory;
        private Button btnDeleteFlight;
        private Button btnViewFlights;
        private Button btnLogout;
        private Button btnSearchFilter;
        private Button btnSortFlights;
        private Button btnUpdateFlight;
        private Label lblFooter;
    }
}