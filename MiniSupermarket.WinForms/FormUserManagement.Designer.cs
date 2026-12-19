#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlRightForm = new Panel();
            btnToggleLock = new Button();
            btnResetPassword = new Button();
            btnAddUser = new Button();
            cboRole = new ComboBox();
            lblRole = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblFormHeader = new Label();
            pnlLeftGrid = new Panel();
            dgvUsers = new DataGridView();
            pnlRightForm.SuspendLayout();
            pnlLeftGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // pnlRightForm
            // 
            pnlRightForm.BackColor = Color.White;
            pnlRightForm.Controls.Add(btnToggleLock);
            pnlRightForm.Controls.Add(btnResetPassword);
            pnlRightForm.Controls.Add(btnAddUser);
            pnlRightForm.Controls.Add(cboRole);
            pnlRightForm.Controls.Add(lblRole);
            pnlRightForm.Controls.Add(txtPassword);
            pnlRightForm.Controls.Add(lblPassword);
            pnlRightForm.Controls.Add(txtFullName);
            pnlRightForm.Controls.Add(lblFullName);
            pnlRightForm.Controls.Add(txtUsername);
            pnlRightForm.Controls.Add(lblUsername);
            pnlRightForm.Controls.Add(lblFormHeader);
            pnlRightForm.Dock = DockStyle.Right;
            pnlRightForm.Location = new Point(696, 14);
            pnlRightForm.Name = "pnlRightForm";
            pnlRightForm.Padding = new Padding(18);
            pnlRightForm.Size = new Size(330, 632);
            pnlRightForm.TabIndex = 0;
            // 
            // lblFormHeader
            // 
            lblFormHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblFormHeader.Location = new Point(18, 18);
            lblFormHeader.Name = "lblFormHeader";
            lblFormHeader.Size = new Size(294, 28);
            lblFormHeader.TabIndex = 0;
            lblFormHeader.Text = "THÔNG TIN TÀI KHOẢN & QUYỀN";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.Location = new Point(18, 62);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(122, 17);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Tên đăng nhập (*):";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(18, 86);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "VD: cashier07, ware06...";
            txtUsername.Size = new Size(294, 25);
            txtUsername.TabIndex = 2;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.Location = new Point(18, 126);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(135, 17);
            lblFullName.TabIndex = 3;
            lblFullName.Text = "Họ và tên nhân viên:";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(18, 150);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Nhập họ tên đầy đủ...";
            txtFullName.Size = new Size(294, 25);
            txtFullName.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.Location = new Point(18, 190);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(165, 17);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Mật khẩu (tạo mới / reset):";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(18, 214);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Mặc định reset: 123456";
            txtPassword.Size = new Size(294, 25);
            txtPassword.TabIndex = 6;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRole.Location = new Point(18, 254);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(132, 17);
            lblRole.TabIndex = 7;
            lblRole.Text = "Phân quyền vai trò:";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 10F);
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(18, 278);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(294, 25);
            cboRole.TabIndex = 8;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(46, 125, 50);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(18, 330);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(294, 40);
            btnAddUser.TabIndex = 9;
            btnAddUser.Text = "+ Tạo tài khoản mới";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.FromArgb(25, 118, 210);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(18, 382);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(294, 40);
            btnResetPassword.TabIndex = 10;
            btnResetPassword.Text = "🔑 Đặt lại mật khẩu";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // btnToggleLock
            // 
            btnToggleLock.BackColor = Color.FromArgb(198, 40, 40);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(18, 434);
            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Size = new Size(294, 40);
            btnToggleLock.TabIndex = 11;
            btnToggleLock.Text = "🔒 Khóa / Mở khóa tài khoản";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;
            // 
            // pnlLeftGrid
            // 
            pnlLeftGrid.Controls.Add(dgvUsers);
            pnlLeftGrid.Dock = DockStyle.Fill;
            pnlLeftGrid.Location = new Point(14, 14);
            pnlLeftGrid.Name = "pnlLeftGrid";
            pnlLeftGrid.Padding = new Padding(0, 0, 14, 0);
            pnlLeftGrid.Size = new Size(682, 632);
            pnlLeftGrid.TabIndex = 1;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeight = 36;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(0, 0);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 32;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(668, 632);
            dgvUsers.TabIndex = 0;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // FormUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 660);
            Controls.Add(pnlLeftGrid);
            Controls.Add(pnlRightForm);
            Name = "FormUserManagement";
            Padding = new Padding(14);
            Text = "Quản trị Tài khoản & Phân quyền RBAC - Bách hóa Mini Hồng Phát";
            Load += FormUserManagement_Load;
            pnlRightForm.ResumeLayout(false);
            pnlRightForm.PerformLayout();
            pnlLeftGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRightForm;
        private Label lblFormHeader;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;
        private Panel pnlLeftGrid;
        private DataGridView dgvUsers;
    }
}
