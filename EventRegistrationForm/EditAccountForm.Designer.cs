namespace EventRegistrationForm
{
    partial class EditAccountForm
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
            lblUname = new Label();
            lblFname = new Label();
            lblLname = new Label();
            lblBday = new Label();
            cbReset = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            txtUname = new TextBox();
            txtLname = new TextBox();
            txtFname = new TextBox();
            dtpBday = new DateTimePicker();
            lbllHeader = new Label();
            lblRole = new Label();
            cbRole = new ComboBox();
            SuspendLayout();
            // 
            // lblUname
            // 
            lblUname.AutoSize = true;
            lblUname.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUname.Location = new Point(38, 99);
            lblUname.Name = "lblUname";
            lblUname.Size = new Size(101, 25);
            lblUname.TabIndex = 0;
            lblUname.Text = "Username:";
            // 
            // lblFname
            // 
            lblFname.AutoSize = true;
            lblFname.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFname.Location = new Point(38, 194);
            lblFname.Name = "lblFname";
            lblFname.Size = new Size(106, 25);
            lblFname.TabIndex = 1;
            lblFname.Text = "First Name:";
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLname.Location = new Point(38, 243);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(104, 25);
            lblLname.TabIndex = 2;
            lblLname.Text = "Last Name:";
            lblLname.Click += lblLname_Click;
            // 
            // lblBday
            // 
            lblBday.AutoSize = true;
            lblBday.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBday.Location = new Point(38, 290);
            lblBday.Name = "lblBday";
            lblBday.Size = new Size(93, 25);
            lblBday.TabIndex = 3;
            lblBday.Text = "Birthdate:";
            // 
            // cbReset
            // 
            cbReset.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbReset.Location = new Point(38, 339);
            cbReset.Name = "cbReset";
            cbReset.Size = new Size(150, 25);
            cbReset.TabIndex = 4;
            cbReset.Text = "Reset Password?";
            cbReset.UseVisualStyleBackColor = true;
            cbReset.CheckedChanged += cbReset_CheckedChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(226, 232, 240);
            btnSave.Location = new Point(38, 516);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 32);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Location = new Point(157, 516);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(84, 32);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // txtUname
            // 
            txtUname.BorderStyle = BorderStyle.FixedSingle;
            txtUname.Location = new Point(157, 104);
            txtUname.Name = "txtUname";
            txtUname.Size = new Size(287, 23);
            txtUname.TabIndex = 7;
            // 
            // txtLname
            // 
            txtLname.BorderStyle = BorderStyle.FixedSingle;
            txtLname.Location = new Point(157, 243);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(287, 23);
            txtLname.TabIndex = 8;
            txtLname.TextChanged += txtLname_TextChanged;
            // 
            // txtFname
            // 
            txtFname.BorderStyle = BorderStyle.FixedSingle;
            txtFname.Location = new Point(157, 194);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(287, 23);
            txtFname.TabIndex = 9;
            txtFname.TextChanged += txtFname_TextChanged;
            // 
            // dtpBday
            // 
            dtpBday.Location = new Point(157, 292);
            dtpBday.Name = "dtpBday";
            dtpBday.Size = new Size(287, 23);
            dtpBday.TabIndex = 10;
            dtpBday.ValueChanged += dtpBday_ValueChanged;
            // 
            // lbllHeader
            // 
            lbllHeader.AutoSize = true;
            lbllHeader.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbllHeader.Location = new Point(38, 34);
            lbllHeader.Name = "lbllHeader";
            lbllHeader.Size = new Size(160, 32);
            lbllHeader.TabIndex = 12;
            lbllHeader.Text = "Edit Account";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(38, 145);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(57, 25);
            lblRole.TabIndex = 13;
            lblRole.Text = "Role: ";
            lblRole.Click += lblRole_Click;
            // 
            // cbRole
            // 
            cbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRole.FormattingEnabled = true;
            cbRole.Items.AddRange(new object[] { "Staff", "Admin" });
            cbRole.Location = new Point(157, 145);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(287, 23);
            cbRole.TabIndex = 14;
            // 
            // EditAccountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(535, 619);
            Controls.Add(cbRole);
            Controls.Add(lblRole);
            Controls.Add(lbllHeader);
            Controls.Add(dtpBday);
            Controls.Add(txtFname);
            Controls.Add(txtLname);
            Controls.Add(txtUname);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cbReset);
            Controls.Add(lblBday);
            Controls.Add(lblLname);
            Controls.Add(lblFname);
            Controls.Add(lblUname);
            Name = "EditAccountForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUname;
        private Label lblFname;
        private Label lblLname;
        private Label lblBday;
        private CheckBox cbReset;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtUname;
        private TextBox txtLname;
        private TextBox txtFname;
        private DateTimePicker dtpBday;
        private Label lbllHeader;
        private Label lblRole;
        private ComboBox cbRole;
    }
}