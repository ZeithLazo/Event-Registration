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
            pnlRight = new Panel();
            dgvLog = new DataGridView();
            txtTicket = new TextBox();
            txtLabel = new Label();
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
            lstEvents.Size = new Size(262, 140);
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
            FnameLbl.Size = new Size(260, 25);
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
            LnameLbl.Size = new Size(260, 25);
            LnameLbl.TabIndex = 6;
            LnameLbl.Text = "Last Name:";
            LnameLbl.Click += LnameLbl_Click;
            // 
            // txtFname
            // 
            txtFname.Location = new Point(3, 30);
            txtFname.Margin = new Padding(3, 5, 3, 5);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(260, 25);
            txtFname.TabIndex = 7;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(3, 90);
            txtLname.Margin = new Padding(3, 5, 3, 5);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(260, 25);
            txtLname.TabIndex = 8;
            // 
            // TLPform
            // 
            TLPform.BackColor = SystemColors.ActiveCaption;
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
            btnRegister.Location = new Point(2, 285);
            btnRegister.Margin = new Padding(2);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(260, 37);
            btnRegister.TabIndex = 1;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(dgvLog);
            pnlRight.Controls.Add(txtTicket);
            pnlRight.Controls.Add(txtLabel);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(359, 19);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(788, 516);
            pnlRight.TabIndex = 1;
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.BackgroundColor = Color.White;
            dgvLog.BorderStyle = BorderStyle.None;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Dock = DockStyle.Fill;
            dgvLog.Location = new Point(0, 169);
            dgvLog.Margin = new Padding(3, 5, 3, 5);
            dgvLog.Name = "dgvLog";
            dgvLog.RowHeadersWidth = 62;
            dgvLog.Size = new Size(788, 347);
            dgvLog.TabIndex = 10;
            // 
            // txtTicket
            // 
            txtTicket.Dock = DockStyle.Top;
            txtTicket.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTicket.Location = new Point(0, 19);
            txtTicket.Margin = new Padding(2);
            txtTicket.Multiline = true;
            txtTicket.Name = "txtTicket";
            txtTicket.ReadOnly = true;
            txtTicket.Size = new Size(788, 150);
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
    }
}
