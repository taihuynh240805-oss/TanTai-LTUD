#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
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
            panelSidebar = new Panel();
            panelSidebarMenu = new Panel();
            btnUserManage = new Button();
            btnReports = new Button();
            btnOrders = new Button();
            btnCustomer = new Button();
            btnProduct = new Button();
            btnCategory = new Button();
            btnPOS = new Button();
            panelUserFooter = new Panel();
            lblFooterUser = new Label();
            btnLogout = new Button();
            panelBrandLogo = new Panel();
            lblBrandSub = new Label();
            lblLogo = new Label();
            panelTopHeader = new Panel();
            lblUserInfo = new Label();
            lblTitle = new Label();
            panelMainContent = new Panel();
            panelSidebar.SuspendLayout();
            panelSidebarMenu.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelBrandLogo.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(panelSidebarMenu);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Controls.Add(panelBrandLogo);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(240, 720);
            panelSidebar.TabIndex = 0;
            // 
            // panelBrandLogo
            // 
            panelBrandLogo.BackColor = Color.FromArgb(18, 23, 38);
            panelBrandLogo.Controls.Add(lblBrandSub);
            panelBrandLogo.Controls.Add(lblLogo);
            panelBrandLogo.Dock = DockStyle.Top;
            panelBrandLogo.Location = new Point(0, 0);
            panelBrandLogo.Name = "panelBrandLogo";
            panelBrandLogo.Padding = new Padding(12, 12, 12, 8);
            panelBrandLogo.Size = new Size(240, 76);
            panelBrandLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(12, 12);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(216, 30);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "🛒 HỒNG PHÁT POS";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBrandSub
            // 
            lblBrandSub.Dock = DockStyle.Fill;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSub.Location = new Point(12, 42);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(216, 26);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Quản lý Kho & Thanh toán Điện tử";
            lblBrandSub.TextAlign = ContentAlignment.TopLeft;
            // 
            // panelSidebarMenu
            // 
            panelSidebarMenu.Controls.Add(btnUserManage);
            panelSidebarMenu.Controls.Add(btnReports);
            panelSidebarMenu.Controls.Add(btnOrders);
            panelSidebarMenu.Controls.Add(btnCustomer);
            panelSidebarMenu.Controls.Add(btnProduct);
            panelSidebarMenu.Controls.Add(btnCategory);
            panelSidebarMenu.Controls.Add(btnPOS);
            panelSidebarMenu.Dock = DockStyle.Fill;
            panelSidebarMenu.Location = new Point(0, 76);
            panelSidebarMenu.Name = "panelSidebarMenu";
            panelSidebarMenu.Padding = new Padding(0, 12, 0, 0);
            panelSidebarMenu.Size = new Size(240, 560);
            panelSidebarMenu.TabIndex = 1;
            // 
            // btnPOS
            // 
            btnPOS.BackColor = Color.FromArgb(24, 30, 48);
            btnPOS.Cursor = Cursors.Hand;
            btnPOS.Dock = DockStyle.Top;
            btnPOS.FlatAppearance.BorderSize = 0;
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnPOS.ForeColor = Color.White;
            btnPOS.Location = new Point(0, 12);
            btnPOS.Name = "btnPOS";
            btnPOS.Padding = new Padding(16, 0, 0, 0);
            btnPOS.Size = new Size(240, 48);
            btnPOS.TabIndex = 0;
            btnPOS.Text = "🛒  Bán hàng (POS)";
            btnPOS.TextAlign = ContentAlignment.MiddleLeft;
            btnPOS.UseVisualStyleBackColor = false;
            btnPOS.Click += btnPOS_Click;
            // 
            // btnCategory
            // 
            btnCategory.BackColor = Color.FromArgb(24, 30, 48);
            btnCategory.Cursor = Cursors.Hand;
            btnCategory.Dock = DockStyle.Top;
            btnCategory.FlatAppearance.BorderSize = 0;
            btnCategory.FlatStyle = FlatStyle.Flat;
            btnCategory.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnCategory.ForeColor = Color.White;
            btnCategory.Location = new Point(0, 60);
            btnCategory.Name = "btnCategory";
            btnCategory.Padding = new Padding(16, 0, 0, 0);
            btnCategory.Size = new Size(240, 48);
            btnCategory.TabIndex = 1;
            btnCategory.Text = "📁  Quản lý Danh mục";
            btnCategory.TextAlign = ContentAlignment.MiddleLeft;
            btnCategory.UseVisualStyleBackColor = false;
            btnCategory.Click += btnCategory_Click;
            // 
            // btnProduct
            // 
            btnProduct.BackColor = Color.FromArgb(24, 30, 48);
            btnProduct.Cursor = Cursors.Hand;
            btnProduct.Dock = DockStyle.Top;
            btnProduct.FlatAppearance.BorderSize = 0;
            btnProduct.FlatStyle = FlatStyle.Flat;
            btnProduct.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnProduct.ForeColor = Color.White;
            btnProduct.Location = new Point(0, 108);
            btnProduct.Name = "btnProduct";
            btnProduct.Padding = new Padding(16, 0, 0, 0);
            btnProduct.Size = new Size(240, 48);
            btnProduct.TabIndex = 2;
            btnProduct.Text = "📦  Quản lý Sản phẩm";
            btnProduct.TextAlign = ContentAlignment.MiddleLeft;
            btnProduct.UseVisualStyleBackColor = false;
            btnProduct.Click += btnProduct_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = Color.FromArgb(24, 30, 48);
            btnCustomer.Cursor = Cursors.Hand;
            btnCustomer.Dock = DockStyle.Top;
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnCustomer.ForeColor = Color.White;
            btnCustomer.Location = new Point(0, 156);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Padding = new Padding(16, 0, 0, 0);
            btnCustomer.Size = new Size(240, 48);
            btnCustomer.TabIndex = 3;
            btnCustomer.Text = "👥  Quản lý Khách hàng";
            btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(24, 30, 48);
            btnOrders.Cursor = Cursors.Hand;
            btnOrders.Dock = DockStyle.Top;
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(0, 204);
            btnOrders.Name = "btnOrders";
            btnOrders.Padding = new Padding(16, 0, 0, 0);
            btnOrders.Size = new Size(240, 48);
            btnOrders.TabIndex = 4;
            btnOrders.Text = "🧾  Quản lý Hóa đơn";
            btnOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(24, 30, 48);
            btnReports.Cursor = Cursors.Hand;
            btnReports.Dock = DockStyle.Top;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(0, 252);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(16, 0, 0, 0);
            btnReports.Size = new Size(240, 48);
            btnReports.TabIndex = 5;
            btnReports.Text = "📊  Báo cáo Doanh thu";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnUserManage
            // 
            btnUserManage.BackColor = Color.FromArgb(24, 30, 48);
            btnUserManage.Cursor = Cursors.Hand;
            btnUserManage.Dock = DockStyle.Top;
            btnUserManage.FlatAppearance.BorderSize = 0;
            btnUserManage.FlatStyle = FlatStyle.Flat;
            btnUserManage.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            btnUserManage.ForeColor = Color.White;
            btnUserManage.Location = new Point(0, 300);
            btnUserManage.Name = "btnUserManage";
            btnUserManage.Padding = new Padding(16, 0, 0, 0);
            btnUserManage.Size = new Size(240, 48);
            btnUserManage.TabIndex = 6;
            btnUserManage.Text = "🛡  Quản trị Tài khoản";
            btnUserManage.TextAlign = ContentAlignment.MiddleLeft;
            btnUserManage.UseVisualStyleBackColor = false;
            btnUserManage.Click += btnUserManage_Click;
            // 
            // panelUserFooter
            // 
            panelUserFooter.BackColor = Color.FromArgb(18, 23, 38);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Controls.Add(lblFooterUser);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Location = new Point(0, 636);
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 6, 12, 10);
            panelUserFooter.Size = new Size(240, 84);
            panelUserFooter.TabIndex = 2;
            // 
            // lblFooterUser
            // 
            lblFooterUser.Dock = DockStyle.Top;
            lblFooterUser.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            lblFooterUser.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooterUser.Location = new Point(12, 6);
            lblFooterUser.Name = "lblFooterUser";
            lblFooterUser.Size = new Size(216, 24);
            lblFooterUser.TabIndex = 0;
            lblFooterUser.Text = "admin01 • Admin";
            lblFooterUser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(198, 40, 40);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 34);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(216, 40);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "🚪  Đăng xuất phiên";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelTopHeader
            // 
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Location = new Point(240, 0);
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Padding = new Padding(20, 0, 20, 0);
            panelTopHeader.Size = new Size(1040, 60);
            panelTopHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(20, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 16, 0, 0);
            lblTitle.Size = new Size(277, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.FromArgb(41, 100, 180);
            lblUserInfo.Location = new Point(822, 0);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 20, 0, 0);
            lblUserInfo.Size = new Size(198, 39);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Nhân viên: ... | Vai trò: [...]";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelMainContent
            // 
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(240, 60);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Size = new Size(1040, 660);
            panelMainContent.TabIndex = 2;
            // 
            // FormMainShell
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1280, 720);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(1120, 660);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giải pháp Quản lý Kho & Thanh toán Điện tử - Bách hóa Mini Hồng Phát (SV: Huỳnh Tấn Tài - 2124110167)";
            Load += FormMainShell_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebarMenu.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelBrandLogo.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Panel panelBrandLogo;
        private Label lblLogo;
        private Label lblBrandSub;
        private Panel panelSidebarMenu;
        private Button btnPOS;
        private Button btnCategory;
        private Button btnProduct;
        private Button btnCustomer;
        private Button btnOrders;
        private Button btnReports;
        private Button btnUserManage;
        private Panel panelUserFooter;
        private Label lblFooterUser;
        private Button btnLogout;
        private Panel panelTopHeader;
        private Label lblTitle;
        private Label lblUserInfo;
        private Panel panelMainContent;
    }
}
