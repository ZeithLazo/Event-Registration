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
            cbRole = new ComboBox();
            txtUname = new TextBox();
            dgvAccount = new DataGridView();
            txtFname = new TextBox();
            txtLname = new TextBox();
            dtpBday = new DateTimePicker();
            lblUsername = new Label();
            lblRole = new Label();
            lblFname = new Label();
            lblLname = new Label();
            lblBday = new Label();
            btnCreate = new Button();
            btnEdit = new Button();
            colUname = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colFname = new DataGridViewTextBoxColumn();
            colLname = new DataGridViewTextBoxColumn();
            colBday = new DataGridViewTextBoxColumn();
            btnDelete = new Button();
            pnlUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccount).BeginInit();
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
            // cbRole
            // 
            cbRole.FormattingEnabled = true;
            cbRole.Location = new Point(111, 111);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(229, 23);
            cbRole.TabIndex = 1;
            // 
            // txtUname
            // 
            txtUname.Location = new Point(155, 44);
            txtUname.Name = "txtUname";
            txtUname.Size = new Size(185, 23);
            txtUname.TabIndex = 0;
            // 
            // dgvAccount
            // 
            dgvAccount.AllowUserToAddRows = false;
            dgvAccount.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccount.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccount.Columns.AddRange(new DataGridViewColumn[] { colUname, colRole, colFname, colLname, colBday });
            dgvAccount.Location = new Point(41, 256);
            dgvAccount.Name = "dgvAccount";
            dgvAccount.ReadOnly = true;
            dgvAccount.Size = new Size(1216, 375);
            dgvAccount.TabIndex = 1;
            // 
            // txtFname
            // 
            txtFname.Location = new Point(485, 46);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(187, 23);
            txtFname.TabIndex = 2;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(485, 111);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(187, 23);
            txtLname.TabIndex = 3;
            // 
            // dtpBday
            // 
            dtpBday.Location = new Point(809, 48);
            dtpBday.Name = "dtpBday";
            dtpBday.Size = new Size(200, 23);
            dtpBday.TabIndex = 4;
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
            // btnCreate
            // 
            btnCreate.Location = new Point(48, 170);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(82, 30);
            btnCreate.TabIndex = 10;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(41, 640);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(82, 30);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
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
            // btnDelete
            // 
            btnDelete.Location = new Point(155, 640);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 30);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // AccountForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1304, 682);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(dgvAccount);
            Controls.Add(pnlUp);
            Name = "AccountForm";
            Text = "Accounts";
            pnlUp.ResumeLayout(false);
            pnlUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUp;
        private DataGridView dgvAccount;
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