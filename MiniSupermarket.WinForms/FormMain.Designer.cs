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
            btnOpenCategory = new Button();
            btnOpenCustomer = new Button();
            lblApiStatus = new Label();
            btnCheckApi = new Button();
            pnlHeader.SuspendLayout();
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
            pnlHeader.Size = new Size(640, 96);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 16, 0, 0);
            lblTitle.Size = new Size(640, 52);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new Point(0, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(640, 44);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Thực hành Buổi 1: ASP.NET Core Web API & WinForms Client (.NET 8.0)";
            lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnOpenCategory
            // 
            btnOpenCategory.BackColor = Color.FromArgb(25, 118, 210);
            btnOpenCategory.FlatStyle = FlatStyle.Flat;
            btnOpenCategory.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnOpenCategory.ForeColor = Color.White;
            btnOpenCategory.Location = new Point(60, 130);
            btnOpenCategory.Name = "btnOpenCategory";
            btnOpenCategory.Size = new Size(520, 64);
            btnOpenCategory.TabIndex = 1;
            btnOpenCategory.Text = "1. Phân hệ Quản lý Nhóm hàng (Categories)";
            btnOpenCategory.UseVisualStyleBackColor = false;
            btnOpenCategory.Click += btnOpenCategory_Click;
            // 
            // btnOpenCustomer
            // 
            btnOpenCustomer.BackColor = Color.FromArgb(0, 121, 107);
            btnOpenCustomer.FlatStyle = FlatStyle.Flat;
            btnOpenCustomer.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnOpenCustomer.ForeColor = Color.White;
            btnOpenCustomer.Location = new Point(60, 212);
            btnOpenCustomer.Name = "btnOpenCustomer";
            btnOpenCustomer.Size = new Size(520, 64);
            btnOpenCustomer.TabIndex = 2;
            btnOpenCustomer.Text = "2. Phân hệ Quản lý Khách hàng thân thiết (Customers)";
            btnOpenCustomer.UseVisualStyleBackColor = false;
            btnOpenCustomer.Click += btnOpenCustomer_Click;
            // 
            // lblApiStatus
            // 
            lblApiStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblApiStatus.Location = new Point(60, 304);
            lblApiStatus.Name = "lblApiStatus";
            lblApiStatus.Size = new Size(390, 40);
            lblApiStatus.TabIndex = 3;
            lblApiStatus.Text = "Trạng thái Backend API: Đang kiểm tra...";
            lblApiStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCheckApi
            // 
            btnCheckApi.BackColor = Color.FromArgb(71, 85, 105);
            btnCheckApi.FlatStyle = FlatStyle.Flat;
            btnCheckApi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheckApi.ForeColor = Color.White;
            btnCheckApi.Location = new Point(456, 308);
            btnCheckApi.Name = "btnCheckApi";
            btnCheckApi.Size = new Size(124, 32);
            btnCheckApi.TabIndex = 4;
            btnCheckApi.Text = "Kiểm tra lại API";
            btnCheckApi.UseVisualStyleBackColor = false;
            btnCheckApi.Click += btnCheckApi_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(640, 370);
            Controls.Add(btnCheckApi);
            Controls.Add(lblApiStatus);
            Controls.Add(btnOpenCustomer);
            Controls.Add(btnOpenCategory);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniSupermarket - Bảng điều khiển chính";
            Load += FormMain_Load;
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnOpenCategory;
        private Button btnOpenCustomer;
        private Label lblApiStatus;
        private Button btnCheckApi;
    }
}
