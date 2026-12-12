#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormMain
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
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblSessionInfo = new Label();
            btnOpenCategory = new Button();
            btnOpenCustomer = new Button();
            grpRoleTest = new GroupBox();
            btnTestStaffPos = new Button();
            btnTestAdminDashboard = new Button();
            btnLogout = new Button();
            pnlHeader.SuspendLayout();
            grpRoleTest.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(640, 92);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 14, 0, 0);
            lblTitle.Size = new Size(640, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÁCH HÓA MINI HỒNG PHÁT";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new Point(0, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(640, 42);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Quản lý Kho & Thanh toán Điện tử | SV: Huỳnh Tấn Tài (2124110167 - CCQ2411E)";
            lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblSessionInfo
            // 
            lblSessionInfo.BackColor = Color.FromArgb(224, 242, 254);
            lblSessionInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSessionInfo.ForeColor = Color.FromArgb(3, 105, 161);
            lblSessionInfo.Location = new Point(50, 108);
            lblSessionInfo.Name = "lblSessionInfo";
            lblSessionInfo.Size = new Size(540, 36);
            lblSessionInfo.TabIndex = 1;
            lblSessionInfo.Text = "Tài khoản: ... | Vai trò hiện tại: ...";
            lblSessionInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOpenCategory
            // 
            btnOpenCategory.BackColor = Color.FromArgb(25, 118, 210);
            btnOpenCategory.FlatStyle = FlatStyle.Flat;
            btnOpenCategory.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOpenCategory.ForeColor = Color.White;
            btnOpenCategory.Location = new Point(50, 160);
            btnOpenCategory.Name = "btnOpenCategory";
            btnOpenCategory.Size = new Size(540, 56);
            btnOpenCategory.TabIndex = 2;
            btnOpenCategory.Text = "1. Quản lý Danh mục Kho hàng (Categories - SQL Server)";
            btnOpenCategory.UseVisualStyleBackColor = false;
            btnOpenCategory.Click += btnOpenCategory_Click;
            // 
            // btnOpenCustomer
            // 
            btnOpenCustomer.BackColor = Color.FromArgb(0, 121, 107);
            btnOpenCustomer.FlatStyle = FlatStyle.Flat;
            btnOpenCustomer.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOpenCustomer.ForeColor = Color.White;
            btnOpenCustomer.Location = new Point(50, 228);
            btnOpenCustomer.Name = "btnOpenCustomer";
            btnOpenCustomer.Size = new Size(540, 56);
            btnOpenCustomer.TabIndex = 3;
            btnOpenCustomer.Text = "2. Quản lý Khách hàng thành viên (Customers - SQL Server)";
            btnOpenCustomer.UseVisualStyleBackColor = false;
            btnOpenCustomer.Click += btnOpenCustomer_Click;
            // 
            // grpRoleTest
            // 
            grpRoleTest.Controls.Add(btnTestStaffPos);
            grpRoleTest.Controls.Add(btnTestAdminDashboard);
            grpRoleTest.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            grpRoleTest.ForeColor = Color.FromArgb(51, 65, 85);
            grpRoleTest.Location = new Point(50, 298);
            grpRoleTest.Name = "grpRoleTest";
            grpRoleTest.Size = new Size(540, 74);
            grpRoleTest.TabIndex = 4;
            grpRoleTest.TabStop = false;
            grpRoleTest.Text = "Kiểm chứng nhanh API Phân quyền (Admin vs Cashier)";
            // 
            // btnTestStaffPos
            // 
            btnTestStaffPos.BackColor = Color.FromArgb(69, 90, 100);
            btnTestStaffPos.FlatStyle = FlatStyle.Flat;
            btnTestStaffPos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestStaffPos.ForeColor = Color.White;
            btnTestStaffPos.Location = new Point(16, 26);
            btnTestStaffPos.Name = "btnTestStaffPos";
            btnTestStaffPos.Size = new Size(246, 34);
            btnTestStaffPos.TabIndex = 0;
            btnTestStaffPos.Text = "Màn hình POS (/staff-pos)";
            btnTestStaffPos.UseVisualStyleBackColor = false;
            btnTestStaffPos.Click += btnTestStaffPos_Click;
            // 
            // btnTestAdminDashboard
            // 
            btnTestAdminDashboard.BackColor = Color.FromArgb(123, 31, 162);
            btnTestAdminDashboard.FlatStyle = FlatStyle.Flat;
            btnTestAdminDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestAdminDashboard.ForeColor = Color.White;
            btnTestAdminDashboard.Location = new Point(278, 26);
            btnTestAdminDashboard.Name = "btnTestAdminDashboard";
            btnTestAdminDashboard.Size = new Size(246, 34);
            btnTestAdminDashboard.TabIndex = 1;
            btnTestAdminDashboard.Text = "Trang Quản trị (/admin-dashboard)";
            btnTestAdminDashboard.UseVisualStyleBackColor = false;
            btnTestAdminDashboard.Click += btnTestAdminDashboard_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(198, 40, 40);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(420, 386);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(170, 36);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Đăng xuất / Đổi TK";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(640, 438);
            Controls.Add(btnLogout);
            Controls.Add(grpRoleTest);
            Controls.Add(btnOpenCustomer);
            Controls.Add(btnOpenCategory);
            Controls.Add(lblSessionInfo);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bách hóa Mini Hồng Phát - Bảng điều khiển chính";
            Load += FormMain_Load;
            pnlHeader.ResumeLayout(false);
            grpRoleTest.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSessionInfo;
        private Button btnOpenCategory;
        private Button btnOpenCustomer;
        private GroupBox grpRoleTest;
        private Button btnTestStaffPos;
        private Button btnTestAdminDashboard;
        private Button btnLogout;
    }
}
