namespace EventRegistrationForm
{
    partial class EventForm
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
            lblEVN = new Label();
            lblSDate = new Label();
            lblSpots = new Label();
            lblEDate = new Label();
            txtEVN = new TextBox();
            txtSpots = new TextBox();
            dtpSdate = new DateTimePicker();
            dtpEDate = new DateTimePicker();
            dgvEvents = new DataGridView();
            colEVN = new DataGridViewTextBoxColumn();
            colSDate = new DataGridViewTextBoxColumn();
            colEDate = new DataGridViewTextBoxColumn();
            colSpots = new DataGridViewTextBoxColumn();
            colRegistered = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            // 
            // lblEVN
            // 
            lblEVN.AutoSize = true;
            lblEVN.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEVN.Location = new Point(44, 52);
            lblEVN.Name = "lblEVN";
            lblEVN.Size = new Size(101, 21);
            lblEVN.TabIndex = 0;
            lblEVN.Text = "Event Name: ";
            // 
            // lblSDate
            // 
            lblSDate.AutoSize = true;
            lblSDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSDate.Location = new Point(44, 108);
            lblSDate.Name = "lblSDate";
            lblSDate.Size = new Size(85, 21);
            lblSDate.TabIndex = 1;
            lblSDate.Text = "Start Date: ";
            // 
            // lblSpots
            // 
            lblSpots.AutoSize = true;
            lblSpots.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSpots.Location = new Point(415, 108);
            lblSpots.Name = "lblSpots";
            lblSpots.Size = new Size(132, 21);
            lblSpots.TabIndex = 2;
            lblSpots.Text = "Number of Spots:";
            // 
            // lblEDate
            // 
            lblEDate.AutoSize = true;
            lblEDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEDate.Location = new Point(415, 52);
            lblEDate.Name = "lblEDate";
            lblEDate.Size = new Size(79, 21);
            lblEDate.TabIndex = 3;
            lblEDate.Text = "End Date: ";
            // 
            // txtEVN
            // 
            txtEVN.BorderStyle = BorderStyle.FixedSingle;
            txtEVN.Location = new Point(151, 54);
            txtEVN.Name = "txtEVN";
            txtEVN.Size = new Size(216, 23);
            txtEVN.TabIndex = 4;
            // 
            // txtSpots
            // 
            txtSpots.BorderStyle = BorderStyle.FixedSingle;
            txtSpots.Location = new Point(553, 111);
            txtSpots.Name = "txtSpots";
            txtSpots.Size = new Size(157, 23);
            txtSpots.TabIndex = 7;
            // 
            // dtpSdate
            // 
            dtpSdate.Location = new Point(151, 108);
            dtpSdate.Name = "dtpSdate";
            dtpSdate.Size = new Size(200, 23);
            dtpSdate.TabIndex = 8;
            // 
            // dtpEDate
            // 
            dtpEDate.Location = new Point(510, 50);
            dtpEDate.Name = "dtpEDate";
            dtpEDate.Size = new Size(200, 23);
            dtpEDate.TabIndex = 9;
            // 
            // dgvEvents
            // 
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvents.Columns.AddRange(new DataGridViewColumn[] { colEVN, colSDate, colEDate, colSpots, colRegistered });
            dgvEvents.Location = new Point(44, 160);
            dgvEvents.MultiSelect = false;
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.Size = new Size(1146, 483);
            dgvEvents.TabIndex = 10;
            // 
            // colEVN
            // 
            colEVN.HeaderText = "Event Name";
            colEVN.Name = "colEVN";
            colEVN.ReadOnly = true;
            // 
            // colSDate
            // 
            colSDate.HeaderText = "Start Date";
            colSDate.Name = "colSDate";
            colSDate.ReadOnly = true;
            // 
            // colEDate
            // 
            colEDate.HeaderText = "End Date";
            colEDate.Name = "colEDate";
            colEDate.ReadOnly = true;
            // 
            // colSpots
            // 
            colSpots.HeaderText = "Spots";
            colSpots.Name = "colSpots";
            colSpots.ReadOnly = true;
            // 
            // colRegistered
            // 
            colRegistered.HeaderText = "Number of Registered";
            colRegistered.Name = "colRegistered";
            colRegistered.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.Location = new Point(44, 658);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(101, 33);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add Event";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.RosyBrown;
            btnDelete.Location = new Point(186, 658);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(101, 33);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete Event";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // EventForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1248, 703);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgvEvents);
            Controls.Add(dtpEDate);
            Controls.Add(dtpSdate);
            Controls.Add(txtSpots);
            Controls.Add(txtEVN);
            Controls.Add(lblEDate);
            Controls.Add(lblSpots);
            Controls.Add(lblSDate);
            Controls.Add(lblEVN);
            Name = "EventForm";
            Text = "Events";
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEVN;
        private Label lblSDate;
        private Label lblSpots;
        private Label lblEDate;
        private TextBox txtEVN;
        private TextBox txtSpots;
        private DateTimePicker dtpSdate;
        private DateTimePicker dtpEDate;
        private DataGridView dgvEvents;
        private DataGridViewTextBoxColumn colEVN;
        private DataGridViewTextBoxColumn colSDate;
        private DataGridViewTextBoxColumn colEDate;
        private DataGridViewTextBoxColumn colSpots;
        private DataGridViewTextBoxColumn colRegistered;
        private Button btnAdd;
        private Button btnDelete;
    }
}