namespace First_desktop_application
{
    partial class SearchFilterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchFilterForm));
            pnlSearchFilter = new Panel();
            btnPartialMatch = new Button();
            btnExit = new Button();
            btnNumericRange = new Button();
            btnExactMatch = new Button();
            lblTitle = new Label();
            pnlSearchFilter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSearchFilter
            // 
            pnlSearchFilter.BackColor = Color.MistyRose;
            pnlSearchFilter.Controls.Add(btnPartialMatch);
            pnlSearchFilter.Controls.Add(btnExit);
            pnlSearchFilter.Controls.Add(btnNumericRange);
            pnlSearchFilter.Controls.Add(btnExactMatch);
            pnlSearchFilter.Controls.Add(lblTitle);
            pnlSearchFilter.Location = new Point(92, 45);
            pnlSearchFilter.Name = "pnlSearchFilter";
            pnlSearchFilter.Size = new Size(800, 520);
            pnlSearchFilter.TabIndex = 2;
            // 
            // btnPartialMatch
            // 
            btnPartialMatch.BackColor = Color.Maroon;
            btnPartialMatch.Cursor = Cursors.Hand;
            btnPartialMatch.FlatStyle = FlatStyle.Flat;
            btnPartialMatch.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPartialMatch.ForeColor = Color.White;
            btnPartialMatch.Location = new Point(65, 190);
            btnPartialMatch.Name = "btnPartialMatch";
            btnPartialMatch.Size = new Size(250, 55);
            btnPartialMatch.TabIndex = 7;
            btnPartialMatch.Text = "Partial Match";
            btnPartialMatch.UseVisualStyleBackColor = false;
            btnPartialMatch.Click += btnViewFlights_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Maroon;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(452, 323);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(250, 55);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnNumericRange
            // 
            btnNumericRange.BackColor = Color.Maroon;
            btnNumericRange.Cursor = Cursors.Hand;
            btnNumericRange.FlatStyle = FlatStyle.Flat;
            btnNumericRange.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNumericRange.ForeColor = Color.White;
            btnNumericRange.Location = new Point(452, 190);
            btnNumericRange.Name = "btnNumericRange";
            btnNumericRange.Size = new Size(250, 55);
            btnNumericRange.TabIndex = 5;
            btnNumericRange.Text = "Numeric Range";
            btnNumericRange.UseVisualStyleBackColor = false;
            btnNumericRange.Click += btnNumericRange_Click;
            // 
            // btnExactMatch
            // 
            btnExactMatch.BackColor = Color.Maroon;
            btnExactMatch.Cursor = Cursors.Hand;
            btnExactMatch.FlatStyle = FlatStyle.Flat;
            btnExactMatch.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExactMatch.ForeColor = Color.White;
            btnExactMatch.Location = new Point(65, 323);
            btnExactMatch.Name = "btnExactMatch";
            btnExactMatch.Size = new Size(250, 55);
            btnExactMatch.TabIndex = 2;
            btnExactMatch.Text = "Exact Match";
            btnExactMatch.UseVisualStyleBackColor = false;
            btnExactMatch.Click += btnExactMatch_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Maroon;
            lblTitle.Location = new Point(222, 68);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(385, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SEARCH AND FILTER";
            // 
            // SearchFilterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(pnlSearchFilter);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SearchFilterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Search & Filter";
            pnlSearchFilter.ResumeLayout(false);
            pnlSearchFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSearchFilter;
        private Button btnPartialMatch;
        private Button btnExit;
        private Button btnNumericRange;
        private Button btnExactMatch;
        private Label lblTitle;
    }
}