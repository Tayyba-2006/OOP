namespace First_desktop_application
{
    partial class WelcomeForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WelcomeForm));
            lblTitle = new Label();
            lblTagline = new Label();
            Adminbutton = new Button();
            Customerbutton = new Button();
            Exitbutton = new Button();
            lblOption = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Maroon;
            lblTitle.Location = new Point(127, 85);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(700, 65);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "AIRLINE MANAGEMENT SYSTEM";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += label1_Click;
            // 
            // lblTagline
            // 
            lblTagline.BackColor = Color.Transparent;
            lblTagline.Font = new Font("Georgia", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTagline.ForeColor = Color.Maroon;
            lblTagline.Location = new Point(262, 150);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(438, 24);
            lblTagline.TabIndex = 4;
            lblTagline.Text = "♡ Fly High ....... Travel Easy ♡";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Adminbutton
            // 
            Adminbutton.Cursor = Cursors.Hand;
            Adminbutton.FlatStyle = FlatStyle.Flat;
            Adminbutton.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Adminbutton.ForeColor = Color.White;
            Adminbutton.Location = new Point(100, 320);
            Adminbutton.Name = "Adminbutton";
            Adminbutton.Size = new Size(220, 60);
            Adminbutton.TabIndex = 5;
            Adminbutton.Text = "Admin";
            Adminbutton.UseVisualStyleBackColor = true;
            Adminbutton.Click += Adminbutton_Click;
            // 
            // Customerbutton
            // 
            Customerbutton.Cursor = Cursors.Hand;
            Customerbutton.FlatStyle = FlatStyle.Flat;
            Customerbutton.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Customerbutton.ForeColor = Color.White;
            Customerbutton.Location = new Point(390, 320);
            Customerbutton.Name = "Customerbutton";
            Customerbutton.Size = new Size(220, 60);
            Customerbutton.TabIndex = 6;
            Customerbutton.Text = "Customer";
            Customerbutton.UseVisualStyleBackColor = true;
            Customerbutton.Click += Customerbutton_Click;
            // 
            // Exitbutton
            // 
            Exitbutton.Cursor = Cursors.Hand;
            Exitbutton.FlatStyle = FlatStyle.Flat;
            Exitbutton.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exitbutton.ForeColor = Color.White;
            Exitbutton.Location = new Point(680, 320);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(220, 60);
            Exitbutton.TabIndex = 7;
            Exitbutton.Text = "Exit";
            Exitbutton.UseVisualStyleBackColor = true;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // lblOption
            // 
            lblOption.BackColor = Color.Transparent;
            lblOption.Font = new Font("Georgia", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblOption.ForeColor = Color.Maroon;
            lblOption.Location = new Point(300, 430);
            lblOption.Name = "lblOption";
            lblOption.Size = new Size(400, 45);
            lblOption.TabIndex = 8;
            lblOption.Text = "♡ Choose an Option ♡";
            lblOption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 611);
            Controls.Add(lblOption);
            Controls.Add(Exitbutton);
            Controls.Add(Customerbutton);
            Controls.Add(Adminbutton);
            Controls.Add(lblTagline);
            Controls.Add(lblTitle);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Airline Management System";
            Load += WelcomeForm_Load;
            ResumeLayout(false);
        }

        #endregion
        private Label lblTitle;
        private Label lblTagline;
        private Button Adminbutton;
        private Button Customerbutton;
        private Button Exitbutton;
        private Label lblOption;
    }
}
