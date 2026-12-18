namespace EventRegistrationForm
{
    partial class AccountForm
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
            pnlUp = new Panel();
            btnCreate = new Button();
            lblBday = new Label();
            lblLname = new Label();
            lblFname = new Label();
            lblRole = new Label();
            lblUsername = new Label();
            dtpBday = new DateTimePicker();
            txtLname = new TextBox();
            txtFname = new TextBox();
            cbRole = new ComboBox();
            txtUname = new TextBox();
            dgvAccounts = new DataGridView();
            colUname = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colFname = new DataGridViewTextBoxColumn();
            colLname = new DataGridViewTextBoxColumn();
            colBday = new DataGridViewTextBoxColumn();
            btnEdit = new Button();
            btnDelete = new Button();
            pnlUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
            SuspendLayout();
            // 
            // pnlUp
            // 
            pnlUp.Controls.Add(btnCreate);
            pnlUp.Controls.Add(lblBday);
            pnlUp.Controls.Add(lblLname);
            pnlUp.Controls.Add(lblFname);
            pnlUp.Controls.Add(lblRole);
            pnlUp.Controls.Add(lblUsername);
            pnlUp.Controls.Add(dtpBday);
            pnlUp.Controls.Add(txtLname);
            pnlUp.Controls.Add(txtFname);
            pnlUp.Controls.Add(cbRole);
            pnlUp.Controls.Add(txtUname);
            pnlUp.Dock = DockStyle.Top;
            pnlUp.Location = new Point(0, 0);
            pnlUp.Name = "pnlUp";
            pnlUp.Size = new Size(1304, 203);
            pnlUp.TabIndex = 0;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(226, 232, 240);
            btnCreate.Location = new Point(48, 170);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(82, 30);
            btnCreate.TabIndex = 10;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // lblBday
            // 
            lblBday.AutoSize = true;
            lblBday.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBday.Location = new Point(717, 48);
            lblBday.Name = "lblBday";
            lblBday.Size = new Size(86, 25);
            lblBday.TabIndex = 9;
            lblBday.Text = "Birthday:";
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLname.Location = new Point(380, 111);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(104, 25);
            lblLname.TabIndex = 8;
            lblLname.Text = "Last Name:";
            // 
            // lblFname
            // 
            lblFname.AutoSize = true;
            lblFname.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFname.Location = new Point(378, 46);
            lblFname.Name = "lblFname";
            lblFname.Size = new Size(106, 25);
            lblFname.TabIndex = 7;
            lblFname.Text = "First Name:";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(48, 111);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(57, 25);
            lblRole.TabIndex = 6;
            lblRole.Text = "Role: ";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(48, 44);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(101, 25);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Username:";
            // 
            // dtpBday
            // 
            dtpBday.Location = new Point(809, 48);
            dtpBday.Name = "dtpBday";
            dtpBday.Size = new Size(200, 23);
            dtpBday.TabIndex = 4;
            // 
            // txtLname
            // 
            txtLname.BorderStyle = BorderStyle.FixedSingle;
            txtLname.Location = new Point(485, 111);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(187, 23);
            txtLname.TabIndex = 3;
            // 
            // txtFname
            // 
            txtFname.BorderStyle = BorderStyle.FixedSingle;
            txtFname.Location = new Point(485, 46);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(187, 23);
            txtFname.TabIndex = 2;
            // 
            // cbRole
            // 
            cbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRole.FormattingEnabled = true;
            cbRole.Items.AddRange(new object[] { "Staff", "Admin" });
            cbRole.Location = new Point(111, 111);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(229, 23);
            cbRole.TabIndex = 0;
            // 
            // txtUname
            // 
            txtUname.BorderStyle = BorderStyle.FixedSingle;
            txtUname.Location = new Point(155, 44);
            txtUname.Name = "txtUname";
            txtUname.Size = new Size(185, 23);
            txtUname.TabIndex = 0;
            // 
            // dgvAccounts
            // 
            dgvAccounts.AllowUserToAddRows = false;
            dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccounts.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccounts.Columns.AddRange(new DataGridViewColumn[] { colUname, colRole, colFname, colLname, colBday });
            dgvAccounts.Location = new Point(41, 256);
            dgvAccounts.Name = "dgvAccounts";
            dgvAccounts.ReadOnly = true;
            dgvAccounts.Size = new Size(1216, 375);
            dgvAccounts.TabIndex = 1;
            // 
            // colUname
            // 
            colUname.HeaderText = "Username";
            colUname.Name = "colUname";
            colUname.ReadOnly = true;
            // 
            // colRole
            // 
            colRole.HeaderText = "Role";
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            // 
            // colFname
            // 
            colFname.HeaderText = "First Name";
            colFname.Name = "colFname";
            colFname.ReadOnly = true;
            // 
            // colLname
            // 
            colLname.HeaderText = "Last Name";
            colLname.Name = "colLname";
            colLname.ReadOnly = true;
            // 
            // colBday
            // 
            colBday.HeaderText = "Birthdate";
            colBday.Name = "colBday";
            colBday.ReadOnly = true;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(226, 232, 240);
            btnEdit.Location = new Point(41, 640);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(82, 30);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(226, 232, 240);
            btnDelete.Location = new Point(155, 640);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 30);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // AccountForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1304, 682);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(dgvAccounts);
            Controls.Add(pnlUp);
            Name = "AccountForm";
            Text = "Accounts";
            pnlUp.ResumeLayout(false);
            pnlUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUp;
        private DataGridView dgvAccounts;
        private ComboBox cbRole;
        private TextBox txtUname;
        private TextBox txtLname;
        private TextBox txtFname;
        private Label lblUsername;
        private DateTimePicker dtpBday;
        private Label lblRole;
        private Label lblFname;
        private Label lblLname;
        private Label lblBday;
        private Button btnCreate;
        private Button btnEdit;
        private DataGridViewTextBoxColumn colUname;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colFname;
        private DataGridViewTextBoxColumn colLname;
        private DataGridViewTextBoxColumn colBday;
        private Button btnDelete;
    }
}