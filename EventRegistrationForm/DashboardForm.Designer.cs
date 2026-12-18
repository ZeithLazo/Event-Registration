namespace EventRegistrationForm
{
    partial class DashboardForm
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
            panel1 = new Panel();
            lblEvents = new Label();
            lblName1 = new Label();
            panel2 = new Panel();
            lblStaff = new Label();
            lblName2 = new Label();
            panel3 = new Panel();
            lblRegistration = new Label();
            lblName3 = new Label();
            dgvDashbboard = new DataGridView();
            colEvent = new DataGridViewTextBoxColumn();
            colStart = new DataGridViewTextBoxColumn();
            colEnd = new DataGridViewTextBoxColumn();
            colSpots = new DataGridViewTextBoxColumn();
            colRegistered = new DataGridViewTextBoxColumn();
            colRemaining = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDashbboard).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblEvents);
            panel1.Controls.Add(lblName1);
            panel1.Location = new Point(64, 74);
            panel1.Name = "panel1";
            panel1.Size = new Size(230, 113);
            panel1.TabIndex = 1;
            // 
            // lblEvents
            // 
            lblEvents.AutoSize = true;
            lblEvents.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEvents.Location = new Point(13, 61);
            lblEvents.Name = "lblEvents";
            lblEvents.Size = new Size(95, 30);
            lblEvents.TabIndex = 5;
            lblEvents.Text = "lblEvents";
            // 
            // lblName1
            // 
            lblName1.AutoSize = true;
            lblName1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName1.Location = new Point(13, 10);
            lblName1.Name = "lblName1";
            lblName1.Size = new Size(189, 32);
            lblName1.TabIndex = 4;
            lblName1.Text = "NO. OF EVENTS";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblStaff);
            panel2.Controls.Add(lblName2);
            panel2.Location = new Point(418, 74);
            panel2.Name = "panel2";
            panel2.Size = new Size(230, 113);
            panel2.TabIndex = 2;
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStaff.Location = new Point(16, 61);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(77, 30);
            lblStaff.TabIndex = 6;
            lblStaff.Text = "lblStaff";
            // 
            // lblName2
            // 
            lblName2.AutoSize = true;
            lblName2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName2.Location = new Point(16, 10);
            lblName2.Name = "lblName2";
            lblName2.Size = new Size(167, 32);
            lblName2.TabIndex = 5;
            lblName2.Text = "NO. OF STAFF";
            lblName2.Click += lblName2_Click;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblRegistration);
            panel3.Controls.Add(lblName3);
            panel3.Location = new Point(789, 74);
            panel3.Name = "panel3";
            panel3.Size = new Size(230, 113);
            panel3.TabIndex = 3;
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegistration.Location = new Point(15, 61);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(145, 30);
            lblRegistration.TabIndex = 6;
            lblRegistration.Text = "lblRegistration";
            // 
            // lblName3
            // 
            lblName3.AutoSize = true;
            lblName3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName3.Location = new Point(15, 10);
            lblName3.Name = "lblName3";
            lblName3.Size = new Size(155, 32);
            lblName3.TabIndex = 6;
            lblName3.Text = "REGISTERED";
            // 
            // dgvDashbboard
            // 
            dgvDashbboard.AllowUserToAddRows = false;
            dgvDashbboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDashbboard.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvDashbboard.BorderStyle = BorderStyle.Fixed3D;
            dgvDashbboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDashbboard.Columns.AddRange(new DataGridViewColumn[] { colEvent, colStart, colEnd, colSpots, colRegistered, colRemaining });
            dgvDashbboard.Location = new Point(64, 237);
            dgvDashbboard.Name = "dgvDashbboard";
            dgvDashbboard.ReadOnly = true;
            dgvDashbboard.Size = new Size(955, 323);
            dgvDashbboard.TabIndex = 4;
            // 
            // colEvent
            // 
            colEvent.HeaderText = "Event Name";
            colEvent.Name = "colEvent";
            colEvent.ReadOnly = true;
            // 
            // colStart
            // 
            colStart.HeaderText = "Start Date";
            colStart.Name = "colStart";
            colStart.ReadOnly = true;
            // 
            // colEnd
            // 
            colEnd.HeaderText = "End Date";
            colEnd.Name = "colEnd";
            colEnd.ReadOnly = true;
            // 
            // colSpots
            // 
            colSpots.HeaderText = "Spots ";
            colSpots.Name = "colSpots";
            colSpots.ReadOnly = true;
            // 
            // colRegistered
            // 
            colRegistered.HeaderText = "No. of Registered";
            colRegistered.Name = "colRegistered";
            colRegistered.ReadOnly = true;
            // 
            // colRemaining
            // 
            colRemaining.HeaderText = "Remaining Spots";
            colRemaining.Name = "colRemaining";
            colRemaining.ReadOnly = true;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1076, 595);
            Controls.Add(dgvDashbboard);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "DashboardForm";
            Text = "Events";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDashbboard).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label lblName1;
        private Panel panel2;
        private Panel panel3;
        private Label lblName2;
        private Label lblName3;
        private Label lblEvents;
        private Label lblStaff;
        private Label lblRegistration;
        private DataGridView dgvDashbboard;
        private DataGridViewTextBoxColumn colEvent;
        private DataGridViewTextBoxColumn colStart;
        private DataGridViewTextBoxColumn colEnd;
        private DataGridViewTextBoxColumn colSpots;
        private DataGridViewTextBoxColumn colRegistered;
        private DataGridViewTextBoxColumn colRemaining;
    }
}