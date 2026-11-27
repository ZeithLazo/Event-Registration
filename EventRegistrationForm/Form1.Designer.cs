namespace EventRegistrationForm
{
    partial class Form1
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
            btnRegister = new Button();
            txtTicket = new TextBox();
            lblEvent = new Label();
            txtLabel = new Label();
            FnameLbl = new Label();
            LnameLbl = new Label();
            txtFname = new TextBox();
            txtLname = new TextBox();
            dgvLog = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // lstEvents
            // 
            lstEvents.FormattingEnabled = true;
            lstEvents.Location = new Point(185, 42);
            lstEvents.Margin = new Padding(2);
            lstEvents.Name = "lstEvents";
            lstEvents.Size = new Size(127, 79);
            lstEvents.TabIndex = 0;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(25, 149);
            btnRegister.Margin = new Padding(2);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(78, 20);
            btnRegister.TabIndex = 1;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtTicket
            // 
            txtTicket.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTicket.Location = new Point(24, 207);
            txtTicket.Margin = new Padding(2);
            txtTicket.Multiline = true;
            txtTicket.Name = "txtTicket";
            txtTicket.ReadOnly = true;
            txtTicket.Size = new Size(288, 112);
            txtTicket.TabIndex = 2;
            txtTicket.TextChanged += textBox1_TextChanged;
            // 
            // lblEvent
            // 
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(185, 25);
            lblEvent.Margin = new Padding(2, 0, 2, 0);
            lblEvent.Name = "lblEvent";
            lblEvent.Size = new Size(51, 15);
            lblEvent.TabIndex = 3;
            lblEvent.Text = "EVENTS:";
            // 
            // txtLabel
            // 
            txtLabel.AutoSize = true;
            txtLabel.Location = new Point(21, 190);
            txtLabel.Margin = new Padding(2, 0, 2, 0);
            txtLabel.Name = "txtLabel";
            txtLabel.Size = new Size(97, 15);
            txtLabel.TabIndex = 4;
            txtLabel.Text = "TICKET PRINTER:";
            txtLabel.Click += label1_Click_1;
            // 
            // FnameLbl
            // 
            FnameLbl.AutoSize = true;
            FnameLbl.Location = new Point(21, 22);
            FnameLbl.Name = "FnameLbl";
            FnameLbl.Size = new Size(67, 15);
            FnameLbl.TabIndex = 5;
            FnameLbl.Text = "First Name:";
            // 
            // LnameLbl
            // 
            LnameLbl.AutoSize = true;
            LnameLbl.Location = new Point(24, 84);
            LnameLbl.Name = "LnameLbl";
            LnameLbl.Size = new Size(66, 15);
            LnameLbl.TabIndex = 6;
            LnameLbl.Text = "Last Name:";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(25, 42);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(100, 23);
            txtFname.TabIndex = 7;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(24, 102);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(100, 23);
            txtLname.TabIndex = 8;
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(361, 42);
            dgvLog.Name = "dgvLog";
            dgvLog.Size = new Size(473, 277);
            dgvLog.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(846, 365);
            Controls.Add(dgvLog);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(LnameLbl);
            Controls.Add(FnameLbl);
            Controls.Add(txtLabel);
            Controls.Add(lblEvent);
            Controls.Add(txtTicket);
            Controls.Add(btnRegister);
            Controls.Add(lstEvents);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "EventRegistrationSystem";
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstEvents;
        private Button btnRegister;
        private TextBox txtTicket;
        private Label lblEvent;
        private Label txtLabel;
        private Label FnameLbl;
        private Label LnameLbl;
        private TextBox txtFname;
        private TextBox txtLname;
        private DataGridView dgvLog;
    }
}
