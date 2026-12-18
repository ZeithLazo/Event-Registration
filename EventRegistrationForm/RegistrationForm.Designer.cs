namespace EventRegistrationForm
{
    partial class RegistrationForm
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
            lstEvents = new ListBox();
            lblEvent = new Label();
            FnameLbl = new Label();
            LnameLbl = new Label();
            txtFname = new TextBox();
            txtLname = new TextBox();
            TLPform = new TableLayoutPanel();
            FLPleft = new FlowLayoutPanel();
            btnRegister = new Button();
            btnCancel = new Button();
            btnSave = new Button();
            pnlRight = new Panel();
            btnClear = new Button();
            lblFevent = new Label();
            lblSearch = new Label();
            cbEventFilter = new ComboBox();
            txtSearch = new TextBox();
            txtTicket = new TextBox();
            txtLabel = new Label();
            panel1 = new Panel();
            dgvLog = new DataGridView();
            TLPform.SuspendLayout();
            FLPleft.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // lstEvents
            // 
            lstEvents.Dock = DockStyle.Top;
            lstEvents.FormattingEnabled = true;
            lstEvents.Location = new Point(2, 141);
            lstEvents.Margin = new Padding(2);
            lstEvents.Name = "lstEvents";
            lstEvents.Size = new Size(266, 72);
            lstEvents.TabIndex = 0;
            // 
            // lblEvent
            // 
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(2, 120);
            lblEvent.Margin = new Padding(2, 0, 2, 0);
            lblEvent.Name = "lblEvent";
            lblEvent.Size = new Size(59, 19);
            lblEvent.TabIndex = 3;
            lblEvent.Text = "EVENTS:";
            // 
            // FnameLbl
            // 
            FnameLbl.AutoSize = true;
            FnameLbl.Dock = DockStyle.Top;
            FnameLbl.Location = new Point(3, 0);
            FnameLbl.Name = "FnameLbl";
            FnameLbl.Padding = new Padding(0, 0, 0, 6);
            FnameLbl.Size = new Size(264, 25);
            FnameLbl.TabIndex = 5;
            FnameLbl.Text = "First Name:";
            // 
            // LnameLbl
            // 
            LnameLbl.AutoSize = true;
            LnameLbl.Dock = DockStyle.Top;
            LnameLbl.Location = new Point(3, 60);
            LnameLbl.Name = "LnameLbl";
            LnameLbl.Padding = new Padding(0, 0, 0, 6);
            LnameLbl.Size = new Size(264, 25);
            LnameLbl.TabIndex = 6;
            LnameLbl.Text = "Last Name:";
            LnameLbl.Click += LnameLbl_Click;
            // 
            // txtFname
            // 
            txtFname.BorderStyle = BorderStyle.FixedSingle;
            txtFname.Location = new Point(3, 30);
            txtFname.Margin = new Padding(3, 5, 3, 5);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(260, 25);
            txtFname.TabIndex = 7;
            // 
            // txtLname
            // 
            txtLname.BorderStyle = BorderStyle.FixedSingle;
            txtLname.Location = new Point(3, 90);
            txtLname.Margin = new Padding(3, 5, 3, 5);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(260, 25);
            txtLname.TabIndex = 8;
            // 
            // TLPform
            // 
            TLPform.BackColor = Color.FromArgb(241, 245, 249);
            TLPform.ColumnCount = 2;
            TLPform.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            TLPform.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            TLPform.Controls.Add(FLPleft, 0, 0);
            TLPform.Controls.Add(pnlRight, 1, 0);
            TLPform.Dock = DockStyle.Fill;
            TLPform.Location = new Point(0, 0);
            TLPform.Name = "TLPform";
            TLPform.Padding = new Padding(16);
            TLPform.RowCount = 1;
            TLPform.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TLPform.Size = new Size(1166, 554);
            TLPform.TabIndex = 10;
            TLPform.Paint += TLPform_Paint;
            // 
            // FLPleft
            // 
            FLPleft.Controls.Add(FnameLbl);
            FLPleft.Controls.Add(txtFname);
            FLPleft.Controls.Add(LnameLbl);
            FLPleft.Controls.Add(txtLname);
            FLPleft.Controls.Add(lblEvent);
            FLPleft.Controls.Add(lstEvents);
            FLPleft.Controls.Add(btnRegister);
            FLPleft.Controls.Add(btnCancel);
            FLPleft.Controls.Add(btnSave);
            FLPleft.Dock = DockStyle.Fill;
            FLPleft.FlowDirection = FlowDirection.TopDown;
            FLPleft.Location = new Point(19, 19);
            FLPleft.Name = "FLPleft";
            FLPleft.Size = new Size(334, 516);
            FLPleft.TabIndex = 0;
            FLPleft.WrapContents = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(0, 120, 215);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = SystemColors.ButtonFace;
            btnRegister.Location = new Point(5, 220);
            btnRegister.Margin = new Padding(5);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(260, 37);
            btnRegister.TabIndex = 1;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(220, 38, 38);
            btnCancel.ForeColor = SystemColors.Control;
            btnCancel.Location = new Point(3, 265);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(260, 37);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel Registration";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Silver;
            btnSave.Location = new Point(3, 308);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(260, 37);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Ticket";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(btnClear);
            pnlRight.Controls.Add(lblFevent);
            pnlRight.Controls.Add(lblSearch);
            pnlRight.Controls.Add(cbEventFilter);
            pnlRight.Controls.Add(txtSearch);
            pnlRight.Controls.Add(txtTicket);
            pnlRight.Controls.Add(txtLabel);
            pnlRight.Controls.Add(panel1);
            pnlRight.Controls.Add(dgvLog);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(359, 19);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(788, 516);
            pnlRight.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(684, 221);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 17;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lblFevent
            // 
            lblFevent.AutoSize = true;
            lblFevent.Location = new Point(359, 221);
            lblFevent.Name = "lblFevent";
            lblFevent.Size = new Size(99, 19);
            lblFevent.TabIndex = 16;
            lblFevent.Text = "Filter by Event:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(17, 221);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(111, 19);
            lblSearch.TabIndex = 15;
            lblSearch.Text = "Search by Name:";
            // 
            // cbEventFilter
            // 
            cbEventFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEventFilter.FormattingEnabled = true;
            cbEventFilter.Location = new Point(464, 217);
            cbEventFilter.Name = "cbEventFilter";
            cbEventFilter.Size = new Size(180, 25);
            cbEventFilter.TabIndex = 14;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(134, 218);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(184, 25);
            txtSearch.TabIndex = 13;
            // 
            // txtTicket
            // 
            txtTicket.BackColor = Color.FromArgb(30, 41, 59);
            txtTicket.BorderStyle = BorderStyle.FixedSingle;
            txtTicket.Dock = DockStyle.Top;
            txtTicket.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTicket.ForeColor = Color.White;
            txtTicket.Location = new Point(0, 19);
            txtTicket.Margin = new Padding(2);
            txtTicket.Multiline = true;
            txtTicket.Name = "txtTicket";
            txtTicket.ReadOnly = true;
            txtTicket.Size = new Size(788, 160);
            txtTicket.TabIndex = 12;
            // 
            // txtLabel
            // 
            txtLabel.AutoSize = true;
            txtLabel.Dock = DockStyle.Top;
            txtLabel.Location = new Point(0, 0);
            txtLabel.Margin = new Padding(2, 0, 2, 0);
            txtLabel.Name = "txtLabel";
            txtLabel.Size = new Size(110, 19);
            txtLabel.TabIndex = 11;
            txtLabel.Text = "TICKET PRINTER:";
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 180);
            panel1.Name = "panel1";
            panel1.Size = new Size(788, 106);
            panel1.TabIndex = 18;
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(0, 280);
            dgvLog.Margin = new Padding(3, 5, 3, 5);
            dgvLog.Name = "dgvLog";
            dgvLog.RowHeadersWidth = 62;
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.Size = new Size(788, 236);
            dgvLog.TabIndex = 10;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1166, 554);
            Controls.Add(TLPform);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(2);
            Name = "RegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EventRegistrationSystem";
            Load += Form1_Load_1;
            TLPform.ResumeLayout(false);
            FLPleft.ResumeLayout(false);
            FLPleft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstEvents;
        private Label lblEvent;
        private Label FnameLbl;
        private Label LnameLbl;
        private TextBox txtFname;
        private TextBox txtLname;
        private TableLayoutPanel TLPform;
        private FlowLayoutPanel FLPleft;
        private Button btnRegister;
        private Panel pnlRight;
        private Label txtLabel;
        private DataGridView dgvLog;
        private TextBox txtTicket;
        private ComboBox cbEventFilter;
        private TextBox txtSearch;
        private Label lblFevent;
        private Label lblSearch;
        private Button btnCancel;
        private Button btnSave;
        private Button btnClear;
        private Panel panel1;
    }
}
