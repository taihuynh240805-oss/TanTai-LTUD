#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            pnlFilterBar = new Panel();
            btnCancelOrder = new Button();
            btnTop5Sp = new Button();
            btnCashierSp = new Button();
            btnSampleDate = new Button();
            btnRunReport = new Button();
            dtpReportDate = new DateTimePicker();
            lblPickDate = new Label();
            pnlKpiRow = new Panel();
            cardBestSeller = new Panel();
            lblBestSeller = new Label();
            lblBestTitle = new Label();
            cardRevenue = new Panel();
            lblTotalRevenue = new Label();
            lblRevenueTitle = new Label();
            cardOrders = new Panel();
            lblTotalOrders = new Label();
            lblOrdersTitle = new Label();
            pnlOrdersList = new Panel();
            dgvOrders = new DataGridView();
            lblGridHeader = new Label();
            pnlFilterBar.SuspendLayout();
            pnlKpiRow.SuspendLayout();
            cardBestSeller.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardOrders.SuspendLayout();
            pnlOrdersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.BackColor = Color.White;
            pnlFilterBar.Controls.Add(btnCancelOrder);
            pnlFilterBar.Controls.Add(btnTop5Sp);
            pnlFilterBar.Controls.Add(btnCashierSp);
            pnlFilterBar.Controls.Add(btnSampleDate);
            pnlFilterBar.Controls.Add(btnRunReport);
            pnlFilterBar.Controls.Add(dtpReportDate);
            pnlFilterBar.Controls.Add(lblPickDate);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(14, 14);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1012, 62);
            pnlFilterBar.TabIndex = 0;
            // 
            // lblPickDate
            // 
            lblPickDate.AutoSize = true;
            lblPickDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPickDate.Location = new Point(12, 21);
            lblPickDate.Name = "lblPickDate";
            lblPickDate.Size = new Size(76, 17);
            lblPickDate.TabIndex = 0;
            lblPickDate.Text = "Chọn ngày:";
            // 
            // dtpReportDate
            // 
            dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Font = new Font("Segoe UI", 10F);
            dtpReportDate.Format = DateTimePickerFormat.Custom;
            dtpReportDate.Location = new Point(94, 17);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(118, 25);
            dtpReportDate.TabIndex = 1;
            // 
            // btnRunReport
            // 
            btnRunReport.BackColor = Color.FromArgb(25, 118, 210);
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(220, 14);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(118, 34);
            btnRunReport.TabIndex = 2;
            btnRunReport.Text = "📊 Xem ngày";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;
            // 
            // btnSampleDate
            // 
            btnSampleDate.BackColor = Color.FromArgb(69, 90, 100);
            btnSampleDate.FlatAppearance.BorderSize = 0;
            btnSampleDate.FlatStyle = FlatStyle.Flat;
            btnSampleDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSampleDate.ForeColor = Color.White;
            btnSampleDate.Location = new Point(344, 14);
            btnSampleDate.Name = "btnSampleDate";
            btnSampleDate.Size = new Size(132, 34);
            btnSampleDate.TabIndex = 3;
            btnSampleDate.Text = "Mẫu 01/10/2026";
            btnSampleDate.UseVisualStyleBackColor = false;
            btnSampleDate.Click += btnSampleDate_Click;
            // 
            // btnCashierSp
            // 
            btnCashierSp.BackColor = Color.FromArgb(0, 121, 107);
            btnCashierSp.FlatAppearance.BorderSize = 0;
            btnCashierSp.FlatStyle = FlatStyle.Flat;
            btnCashierSp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCashierSp.ForeColor = Color.White;
            btnCashierSp.Location = new Point(482, 14);
            btnCashierSp.Name = "btnCashierSp";
            btnCashierSp.Size = new Size(184, 34);
            btnCashierSp.TabIndex = 4;
            btnCashierSp.Text = "👤 Doanh thu Thu ngân (SP)";
            btnCashierSp.UseVisualStyleBackColor = false;
            btnCashierSp.Click += btnCashierSp_Click;
            // 
            // btnTop5Sp
            // 
            btnTop5Sp.BackColor = Color.FromArgb(124, 58, 237);
            btnTop5Sp.FlatAppearance.BorderSize = 0;
            btnTop5Sp.FlatStyle = FlatStyle.Flat;
            btnTop5Sp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTop5Sp.ForeColor = Color.White;
            btnTop5Sp.Location = new Point(672, 14);
            btnTop5Sp.Name = "btnTop5Sp";
            btnTop5Sp.Size = new Size(160, 34);
            btnTop5Sp.TabIndex = 5;
            btnTop5Sp.Text = "🏆 Top 5 Bán chạy (SP)";
            btnTop5Sp.UseVisualStyleBackColor = false;
            btnTop5Sp.Click += btnTop5Sp_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.BackColor = Color.FromArgb(198, 40, 40);
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(838, 14);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(162, 34);
            btnCancelOrder.TabIndex = 6;
            btnCancelOrder.Text = "↩ Hủy đơn & Hoàn kho";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // pnlKpiRow
            // 
            pnlKpiRow.Controls.Add(cardBestSeller);
            pnlKpiRow.Controls.Add(cardRevenue);
            pnlKpiRow.Controls.Add(cardOrders);
            pnlKpiRow.Dock = DockStyle.Top;
            pnlKpiRow.Location = new Point(14, 76);
            pnlKpiRow.Name = "pnlKpiRow";
            pnlKpiRow.Padding = new Padding(0, 14, 0, 14);
            pnlKpiRow.Size = new Size(1012, 144);
            pnlKpiRow.TabIndex = 1;
            // 
            // cardOrders
            // 
            cardOrders.BackColor = Color.FromArgb(25, 118, 210);
            cardOrders.Controls.Add(lblTotalOrders);
            cardOrders.Controls.Add(lblOrdersTitle);
            cardOrders.Location = new Point(0, 14);
            cardOrders.Name = "cardOrders";
            cardOrders.Padding = new Padding(16);
            cardOrders.Size = new Size(290, 116);
            cardOrders.TabIndex = 0;
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.Dock = DockStyle.Top;
            lblOrdersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrdersTitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblOrdersTitle.Location = new Point(16, 16);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(258, 24);
            lblOrdersTitle.TabIndex = 0;
            lblOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(16, 40);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(258, 60);
            lblTotalOrders.TabIndex = 1;
            lblTotalOrders.Text = "0 đơn";
            lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardRevenue
            // 
            cardRevenue.BackColor = Color.FromArgb(22, 163, 74);
            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Controls.Add(lblRevenueTitle);
            cardRevenue.Location = new Point(308, 14);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Padding = new Padding(16);
            cardRevenue.Size = new Size(320, 116);
            cardRevenue.TabIndex = 1;
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.Dock = DockStyle.Top;
            lblRevenueTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRevenueTitle.ForeColor = Color.FromArgb(220, 252, 231);
            lblRevenueTitle.Location = new Point(16, 16);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(288, 24);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "TỔNG DOANH THU";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(16, 40);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(288, 60);
            lblTotalRevenue.TabIndex = 1;
            lblTotalRevenue.Text = "0 đ";
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardBestSeller
            // 
            cardBestSeller.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardBestSeller.BackColor = Color.FromArgb(124, 58, 237);
            cardBestSeller.Controls.Add(lblBestSeller);
            cardBestSeller.Controls.Add(lblBestTitle);
            cardBestSeller.Location = new Point(646, 14);
            cardBestSeller.Name = "cardBestSeller";
            cardBestSeller.Padding = new Padding(16);
            cardBestSeller.Size = new Size(366, 116);
            cardBestSeller.TabIndex = 2;
            // 
            // lblBestTitle
            // 
            lblBestTitle.Dock = DockStyle.Top;
            lblBestTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBestTitle.ForeColor = Color.FromArgb(237, 233, 254);
            lblBestTitle.Location = new Point(16, 16);
            lblBestTitle.Name = "lblBestTitle";
            lblBestTitle.Size = new Size(334, 24);
            lblBestTitle.TabIndex = 0;
            lblBestTitle.Text = "ĐIỂM NHẤN HIỆU SUẤT / BÁN CHẠY";
            // 
            // lblBestSeller
            // 
            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(16, 40);
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Size = new Size(334, 60);
            lblBestSeller.TabIndex = 1;
            lblBestSeller.Text = "Chưa có phát sinh";
            lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlOrdersList
            // 
            pnlOrdersList.BackColor = Color.White;
            pnlOrdersList.Controls.Add(dgvOrders);
            pnlOrdersList.Controls.Add(lblGridHeader);
            pnlOrdersList.Dock = DockStyle.Fill;
            pnlOrdersList.Location = new Point(14, 220);
            pnlOrdersList.Name = "pnlOrdersList";
            pnlOrdersList.Padding = new Padding(14);
            pnlOrdersList.Size = new Size(1012, 426);
            pnlOrdersList.TabIndex = 2;
            // 
            // lblGridHeader
            // 
            lblGridHeader.Dock = DockStyle.Top;
            lblGridHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGridHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblGridHeader.Location = new Point(14, 14);
            lblGridHeader.Name = "lblGridHeader";
            lblGridHeader.Size = new Size(984, 30);
            lblGridHeader.TabIndex = 0;
            lblGridHeader.Text = "DANH SÁCH HÓA ĐƠN PHÁT SINH TRONG NGÀY";
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.ColumnHeadersHeight = 36;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(14, 44);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.RowTemplate.Height = 30;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(984, 368);
            dgvOrders.TabIndex = 1;
            // 
            // FormQuickReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 660);
            Controls.Add(pnlOrdersList);
            Controls.Add(pnlKpiRow);
            Controls.Add(pnlFilterBar);
            Name = "FormQuickReport";
            Padding = new Padding(14);
            Text = "Báo cáo Doanh thu & Stored Procedure - Bách hóa Mini Hồng Phát";
            Load += FormQuickReport_Load;
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            pnlKpiRow.ResumeLayout(false);
            cardBestSeller.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            pnlOrdersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilterBar;
        private Label lblPickDate;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;
        private Button btnSampleDate;
        private Button btnCashierSp;
        private Button btnTop5Sp;
        private Button btnCancelOrder;
        private Panel pnlKpiRow;
        private Panel cardOrders;
        private Label lblOrdersTitle;
        private Label lblTotalOrders;
        private Panel cardRevenue;
        private Label lblRevenueTitle;
        private Label lblTotalRevenue;
        private Panel cardBestSeller;
        private Label lblBestTitle;
        private Label lblBestSeller;
        private Panel pnlOrdersList;
        private Label lblGridHeader;
        private DataGridView dgvOrders;
    }
}
