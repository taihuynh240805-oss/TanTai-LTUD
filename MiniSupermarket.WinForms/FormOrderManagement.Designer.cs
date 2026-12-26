#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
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
            btnReload = new Button();
            btnSearch = new Button();
            dtpToDate = new DateTimePicker();
            lblToDate = new Label();
            dtpFromDate = new DateTimePicker();
            chkDateFilter = new CheckBox();
            txtKeyword = new TextBox();
            lblKeyword = new Label();
            pnlOrdersMaster = new Panel();
            dgvOrders = new DataGridView();
            pnlMasterHeader = new Panel();
            lblSummaryStats = new Label();
            lblMasterTitle = new Label();
            pnlOrderDetails = new Panel();
            dgvOrderDetails = new DataGridView();
            lblSelectedOrderInfo = new Label();
            pnlFilterBar.SuspendLayout();
            pnlOrdersMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            pnlMasterHeader.SuspendLayout();
            pnlOrderDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.BackColor = Color.White;
            pnlFilterBar.Controls.Add(btnCancelOrder);
            pnlFilterBar.Controls.Add(btnReload);
            pnlFilterBar.Controls.Add(btnSearch);
            pnlFilterBar.Controls.Add(dtpToDate);
            pnlFilterBar.Controls.Add(lblToDate);
            pnlFilterBar.Controls.Add(dtpFromDate);
            pnlFilterBar.Controls.Add(chkDateFilter);
            pnlFilterBar.Controls.Add(txtKeyword);
            pnlFilterBar.Controls.Add(lblKeyword);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(14, 14);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1012, 62);
            pnlFilterBar.TabIndex = 0;
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKeyword.Location = new Point(12, 21);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(62, 17);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Từ khóa:";
            // 
            // txtKeyword
            // 
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Location = new Point(78, 18);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Mã HĐ, tên KH, SĐT, thu ngân...";
            txtKeyword.Size = new Size(220, 24);
            txtKeyword.TabIndex = 1;
            txtKeyword.KeyDown += txtKeyword_KeyDown;
            // 
            // chkDateFilter
            // 
            chkDateFilter.AutoSize = true;
            chkDateFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkDateFilter.Location = new Point(310, 20);
            chkDateFilter.Name = "chkDateFilter";
            chkDateFilter.Size = new Size(76, 19);
            chkDateFilter.TabIndex = 2;
            chkDateFilter.Text = "Từ ngày:";
            chkDateFilter.UseVisualStyleBackColor = true;
            chkDateFilter.CheckedChanged += chkDateFilter_CheckedChanged;
            // 
            // dtpFromDate
            // 
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpFromDate.Enabled = false;
            dtpFromDate.Font = new Font("Segoe UI", 9.5F);
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.Location = new Point(390, 18);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(102, 24);
            dtpFromDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblToDate.Location = new Point(497, 21);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(32, 15);
            lblToDate.TabIndex = 4;
            lblToDate.Text = "đến:";
            // 
            // dtpToDate
            // 
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.Enabled = false;
            dtpToDate.Font = new Font("Segoe UI", 9.5F);
            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.Location = new Point(532, 18);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(102, 24);
            dtpToDate.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(25, 118, 210);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(644, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 34);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "🔍 Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReload
            // 
            btnReload.BackColor = Color.FromArgb(55, 71, 79);
            btnReload.Cursor = Cursors.Hand;
            btnReload.FlatAppearance.BorderSize = 0;
            btnReload.FlatStyle = FlatStyle.Flat;
            btnReload.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReload.ForeColor = Color.White;
            btnReload.Location = new Point(746, 14);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(88, 34);
            btnReload.TabIndex = 7;
            btnReload.Text = "Tải tất cả";
            btnReload.UseVisualStyleBackColor = false;
            btnReload.Click += btnReload_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.BackColor = Color.FromArgb(198, 40, 40);
            btnCancelOrder.Cursor = Cursors.Hand;
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(840, 14);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(162, 34);
            btnCancelOrder.TabIndex = 8;
            btnCancelOrder.Text = "↩ Hủy HĐ & Hoàn kho";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // pnlOrdersMaster
            // 
            pnlOrdersMaster.BackColor = Color.White;
            pnlOrdersMaster.Controls.Add(dgvOrders);
            pnlOrdersMaster.Controls.Add(pnlMasterHeader);
            pnlOrdersMaster.Dock = DockStyle.Top;
            pnlOrdersMaster.Location = new Point(14, 76);
            pnlOrdersMaster.Name = "pnlOrdersMaster";
            pnlOrdersMaster.Padding = new Padding(12, 10, 12, 10);
            pnlOrdersMaster.Size = new Size(1012, 320);
            pnlOrdersMaster.TabIndex = 1;
            // 
            // pnlMasterHeader
            // 
            pnlMasterHeader.Controls.Add(lblSummaryStats);
            pnlMasterHeader.Controls.Add(lblMasterTitle);
            pnlMasterHeader.Dock = DockStyle.Top;
            pnlMasterHeader.Location = new Point(12, 10);
            pnlMasterHeader.Name = "pnlMasterHeader";
            pnlMasterHeader.Size = new Size(988, 28);
            pnlMasterHeader.TabIndex = 0;
            // 
            // lblMasterTitle
            // 
            lblMasterTitle.AutoSize = true;
            lblMasterTitle.Dock = DockStyle.Left;
            lblMasterTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMasterTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblMasterTitle.Location = new Point(0, 0);
            lblMasterTitle.Name = "lblMasterTitle";
            lblMasterTitle.Size = new Size(390, 19);
            lblMasterTitle.TabIndex = 0;
            lblMasterTitle.Text = "DANH SÁCH HÓA ĐƠN BÁN LẺ (Chọn 1 dòng để xem chi tiết mặt hàng)";
            // 
            // lblSummaryStats
            // 
            lblSummaryStats.AutoSize = true;
            lblSummaryStats.Dock = DockStyle.Right;
            lblSummaryStats.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSummaryStats.ForeColor = Color.FromArgb(22, 163, 74);
            lblSummaryStats.Location = new Point(760, 0);
            lblSummaryStats.Name = "lblSummaryStats";
            lblSummaryStats.Size = new Size(228, 17);
            lblSummaryStats.TabIndex = 1;
            lblSummaryStats.Text = "Tổng cộng: 0 hóa đơn | Tổng giá trị: 0 đ";
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.FixedSingle;
            dgvOrders.ColumnHeadersHeight = 34;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(12, 38);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.RowTemplate.Height = 28;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(988, 272);
            dgvOrders.TabIndex = 1;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // 
            // pnlOrderDetails
            // 
            pnlOrderDetails.BackColor = Color.White;
            pnlOrderDetails.Controls.Add(dgvOrderDetails);
            pnlOrderDetails.Controls.Add(lblSelectedOrderInfo);
            pnlOrderDetails.Dock = DockStyle.Fill;
            pnlOrderDetails.Location = new Point(14, 396);
            pnlOrderDetails.Name = "pnlOrderDetails";
            pnlOrderDetails.Padding = new Padding(12, 10, 12, 12);
            pnlOrderDetails.Size = new Size(1012, 250);
            pnlOrderDetails.TabIndex = 2;
            // 
            // lblSelectedOrderInfo
            // 
            lblSelectedOrderInfo.BackColor = Color.FromArgb(239, 246, 255);
            lblSelectedOrderInfo.Dock = DockStyle.Top;
            lblSelectedOrderInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSelectedOrderInfo.ForeColor = Color.FromArgb(30, 64, 175);
            lblSelectedOrderInfo.Location = new Point(12, 10);
            lblSelectedOrderInfo.Name = "lblSelectedOrderInfo";
            lblSelectedOrderInfo.Padding = new Padding(8, 0, 8, 0);
            lblSelectedOrderInfo.Size = new Size(988, 32);
            lblSelectedOrderInfo.TabIndex = 0;
            lblSelectedOrderInfo.Text = "CHI TIẾT MẶT HÀNG TRONG HÓA ĐƠN";
            lblSelectedOrderInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.BorderStyle = BorderStyle.FixedSingle;
            dgvOrderDetails.ColumnHeadersHeight = 32;
            dgvOrderDetails.Dock = DockStyle.Fill;
            dgvOrderDetails.Location = new Point(12, 42);
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.RowTemplate.Height = 27;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(988, 196);
            dgvOrderDetails.TabIndex = 1;
            // 
            // FormOrderManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 660);
            Controls.Add(pnlOrderDetails);
            Controls.Add(pnlOrdersMaster);
            Controls.Add(pnlFilterBar);
            Name = "FormOrderManagement";
            Padding = new Padding(14);
            Text = "Quản lý Hóa đơn & Chi tiết Bán lẻ - Bách hóa Mini Hồng Phát";
            Load += FormOrderManagement_Load;
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            pnlOrdersMaster.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            pnlMasterHeader.ResumeLayout(false);
            pnlMasterHeader.PerformLayout();
            pnlOrderDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilterBar;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private CheckBox chkDateFilter;
        private DateTimePicker dtpFromDate;
        private Label lblToDate;
        private DateTimePicker dtpToDate;
        private Button btnSearch;
        private Button btnReload;
        private Button btnCancelOrder;
        private Panel pnlOrdersMaster;
        private Panel pnlMasterHeader;
        private Label lblMasterTitle;
        private Label lblSummaryStats;
        private DataGridView dgvOrders;
        private Panel pnlOrderDetails;
        private Label lblSelectedOrderInfo;
        private DataGridView dgvOrderDetails;
    }
}
