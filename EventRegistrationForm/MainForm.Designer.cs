namespace EventRegistrationForm
{
    partial class MainForm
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
            pnlNav = new Panel();
            lblName = new Label();
            lblUser = new Label();
            btnEvents = new Button();
            btnRegistration = new Button();
            btnDashboard = new Button();
            btnAccounts = new Button();
            pnlContent = new Panel();
            pnlNav.SuspendLayout();
            SuspendLayout();
            // 
            // pnlNav
            // 
            pnlNav.BackColor = Color.FromArgb(30, 41, 59);
            pnlNav.BorderStyle = BorderStyle.FixedSingle;
            pnlNav.Controls.Add(lblName);
            pnlNav.Controls.Add(lblUser);
            pnlNav.Controls.Add(btnEvents);
            pnlNav.Controls.Add(btnRegistration);
            pnlNav.Controls.Add(btnDashboard);
            pnlNav.Controls.Add(btnAccounts);
            pnlNav.Dock = DockStyle.Left;
            pnlNav.Location = new Point(0, 0);
            pnlNav.Margin = new Padding(3, 2, 3, 2);
            pnlNav.Name = "pnlNav";
            pnlNav.Size = new Size(267, 694);
            pnlNav.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Variable Display", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = SystemColors.Control;
            lblName.Location = new Point(11, 42);
            lblName.Name = "lblName";
            lblName.Size = new Size(244, 26);
            lblName.TabIndex = 0;
            lblName.Text = "Event Registration System";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.ForeColor = SystemColors.ControlLight;
            lblUser.Location = new Point(27, 631);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(76, 30);
            lblUser.TabIndex = 0;
            lblUser.Text = "lblUser";
            // 
            // btnEvents
            // 
            btnEvents.BackColor = Color.FromArgb(37, 99, 235);
            btnEvents.FlatAppearance.BorderSize = 0;
            btnEvents.FlatStyle = FlatStyle.Flat;
            btnEvents.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnEvents.ForeColor = Color.FromArgb(203, 213, 225);
            btnEvents.Location = new Point(27, 236);
            btnEvents.Margin = new Padding(3, 2, 3, 2);
            btnEvents.Name = "btnEvents";
            btnEvents.Size = new Size(207, 30);
            btnEvents.TabIndex = 4;
            btnEvents.Text = "Events";
            btnEvents.UseVisualStyleBackColor = false;
            // 
            // btnRegistration
            // 
            btnRegistration.BackColor = Color.FromArgb(37, 99, 235);
            btnRegistration.FlatAppearance.BorderSize = 0;
            btnRegistration.FlatStyle = FlatStyle.Flat;
            btnRegistration.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRegistration.ForeColor = Color.FromArgb(203, 213, 225);
            btnRegistration.Location = new Point(27, 151);
            btnRegistration.Margin = new Padding(3, 2, 3, 2);
            btnRegistration.Name = "btnRegistration";
            btnRegistration.Size = new Size(207, 27);
            btnRegistration.TabIndex = 2;
            btnRegistration.Text = "Event Registration";
            btnRegistration.UseVisualStyleBackColor = false;
            btnRegistration.Click += btnRegistration_Click_1;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(203, 213, 225);
            btnDashboard.Location = new Point(27, 108);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(207, 30);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click_1;
            // 
            // btnAccounts
            // 
            btnAccounts.BackColor = Color.FromArgb(37, 99, 235);
            btnAccounts.FlatAppearance.BorderSize = 0;
            btnAccounts.FlatStyle = FlatStyle.Flat;
            btnAccounts.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAccounts.ForeColor = Color.FromArgb(203, 213, 225);
            btnAccounts.Location = new Point(27, 194);
            btnAccounts.Margin = new Padding(3, 2, 3, 2);
            btnAccounts.Name = "btnAccounts";
            btnAccounts.Size = new Size(207, 27);
            btnAccounts.TabIndex = 3;
            btnAccounts.Text = "Accounts";
            btnAccounts.UseVisualStyleBackColor = false;
            btnAccounts.Click += btnAccounts_Click_1;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(267, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1049, 694);
            pnlContent.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1316, 694);
            Controls.Add(pnlContent);
            Controls.Add(pnlNav);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Event Registration System";
            Load += Form3_Load;
            pnlNav.ResumeLayout(false);
            pnlNav.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlNav;
        private Button btnEvents;
        private Button btnDashboard;
        private Button btnAccounts;
        private Button btnRegistration;
        private Panel pnlContent;
        private Label lblUser;
        private Label lblName;
    }
}