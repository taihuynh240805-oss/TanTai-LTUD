#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            pnlTopFilter = new Panel();
            btnLoad = new Button();
            btnSearch = new Button();
            cboFilterCategory = new ComboBox();
            lblFilterCat = new Label();
            txtSearchBarcode = new TextBox();
            lblSearchCode = new Label();
            pnlRightDetail = new Panel();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            cboCategory = new ComboBox();
            lblCategory = new Label();
            nudStock = new NumericUpDown();
            lblStock = new Label();
            nudPrice = new NumericUpDown();
            lblPrice = new Label();
            txtProductName = new TextBox();
            lblProductName = new Label();
            txtBarcode = new TextBox();
            lblBarcode = new Label();
            txtId = new TextBox();
            lblId = new Label();
            lblDetailHeader = new Label();
            pnlCenterGrid = new Panel();
            dgvProducts = new DataGridView();
            pnlTopFilter.SuspendLayout();
            pnlRightDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            pnlCenterGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // pnlTopFilter
            // 
            pnlTopFilter.BackColor = Color.White;
            pnlTopFilter.Controls.Add(btnLoad);
            pnlTopFilter.Controls.Add(btnSearch);
            pnlTopFilter.Controls.Add(cboFilterCategory);
            pnlTopFilter.Controls.Add(lblFilterCat);
            pnlTopFilter.Controls.Add(txtSearchBarcode);
            pnlTopFilter.Controls.Add(lblSearchCode);
            pnlTopFilter.Dock = DockStyle.Top;
            pnlTopFilter.Location = new Point(14, 14);
            pnlTopFilter.Name = "pnlTopFilter";
            pnlTopFilter.Size = new Size(1012, 62);
            pnlTopFilter.TabIndex = 0;
            // 
            // lblSearchCode
            // 
            lblSearchCode.AutoSize = true;
            lblSearchCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchCode.Location = new Point(16, 21);
            lblSearchCode.Name = "lblSearchCode";
            lblSearchCode.Size = new Size(116, 17);
            lblSearchCode.TabIndex = 0;
            lblSearchCode.Text = "Mã vạch / Tên SP:";
            // 
            // txtSearchBarcode
            // 
            txtSearchBarcode.Font = new Font("Segoe UI", 10F);
            txtSearchBarcode.Location = new Point(138, 17);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.PlaceholderText = "Nhập mã vạch hoặc tên SP...";
            txtSearchBarcode.Size = new Size(240, 25);
            txtSearchBarcode.TabIndex = 1;
            // 
            // lblFilterCat
            // 
            lblFilterCat.AutoSize = true;
            lblFilterCat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFilterCat.Location = new Point(398, 21);
            lblFilterCat.Name = "lblFilterCat";
            lblFilterCat.Size = new Size(81, 17);
            lblFilterCat.TabIndex = 2;
            lblFilterCat.Text = "Nhóm hàng:";
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Font = new Font("Segoe UI", 10F);
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Location = new Point(486, 17);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(240, 25);
            cboFilterCategory.TabIndex = 3;
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(25, 118, 210);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(742, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 32);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(69, 90, 100);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(872, 14);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(124, 32);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Tải lại tất cả";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // pnlRightDetail
            // 
            pnlRightDetail.BackColor = Color.White;
            pnlRightDetail.Controls.Add(btnDelete);
            pnlRightDetail.Controls.Add(btnUpdate);
            pnlRightDetail.Controls.Add(btnAdd);
            pnlRightDetail.Controls.Add(cboCategory);
            pnlRightDetail.Controls.Add(lblCategory);
            pnlRightDetail.Controls.Add(nudStock);
            pnlRightDetail.Controls.Add(lblStock);
            pnlRightDetail.Controls.Add(nudPrice);
            pnlRightDetail.Controls.Add(lblPrice);
            pnlRightDetail.Controls.Add(txtProductName);
            pnlRightDetail.Controls.Add(lblProductName);
            pnlRightDetail.Controls.Add(txtBarcode);
            pnlRightDetail.Controls.Add(lblBarcode);
            pnlRightDetail.Controls.Add(txtId);
            pnlRightDetail.Controls.Add(lblId);
            pnlRightDetail.Controls.Add(lblDetailHeader);
            pnlRightDetail.Dock = DockStyle.Right;
            pnlRightDetail.Location = new Point(706, 76);
            pnlRightDetail.Name = "pnlRightDetail";
            pnlRightDetail.Padding = new Padding(16);
            pnlRightDetail.Size = new Size(320, 570);
            pnlRightDetail.TabIndex = 1;
            // 
            // lblDetailHeader
            // 
            lblDetailHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblDetailHeader.Location = new Point(16, 16);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Size = new Size(288, 26);
            lblDetailHeader.TabIndex = 0;
            lblDetailHeader.Text = "CHI TIẾT SẢN PHẨM & TỒN KHO";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9.5F);
            lblId.Location = new Point(16, 54);
            lblId.Name = "lblId";
            lblId.Size = new Size(92, 17);
            lblId.TabIndex = 1;
            lblId.Text = "Mã sản phẩm:";
            // 
            // txtId
            // 
            txtId.BackColor = Color.FromArgb(241, 245, 249);
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(16, 76);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "Tự động tăng";
            txtId.ReadOnly = true;
            txtId.Size = new Size(288, 25);
            txtId.TabIndex = 2;
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBarcode.Location = new Point(16, 112);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(134, 17);
            lblBarcode.TabIndex = 3;
            lblBarcode.Text = "Mã vạch Barcode (*):";
            // 
            // txtBarcode
            // 
            txtBarcode.Font = new Font("Segoe UI", 10F);
            txtBarcode.Location = new Point(16, 134);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "VD: 893456789021";
            txtBarcode.Size = new Size(288, 25);
            txtBarcode.TabIndex = 4;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblProductName.Location = new Point(16, 170);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(114, 17);
            lblProductName.TabIndex = 5;
            lblProductName.Text = "Tên sản phẩm (*):";
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 10F);
            txtProductName.Location = new Point(16, 192);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "Nhập tên mặt hàng...";
            txtProductName.Size = new Size(288, 25);
            txtProductName.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrice.Location = new Point(16, 228);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(117, 17);
            lblPrice.TabIndex = 7;
            lblPrice.Text = "Giá bán lẻ (VNĐ):";
            // 
            // nudPrice
            // 
            nudPrice.Font = new Font("Segoe UI", 10F);
            nudPrice.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudPrice.Location = new Point(16, 250);
            nudPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(288, 25);
            nudPrice.TabIndex = 8;
            nudPrice.ThousandsSeparator = true;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStock.Location = new Point(16, 286);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(120, 17);
            lblStock.TabIndex = 9;
            lblStock.Text = "Số lượng tồn kho:";
            // 
            // nudStock
            // 
            nudStock.Font = new Font("Segoe UI", 10F);
            nudStock.Location = new Point(16, 308);
            nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(288, 25);
            nudStock.TabIndex = 10;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCategory.Location = new Point(16, 344);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(124, 17);
            lblCategory.TabIndex = 11;
            lblCategory.Text = "Thuộc nhóm hàng:";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 10F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(16, 366);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(288, 25);
            cboCategory.TabIndex = 12;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(46, 125, 50);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(16, 414);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(288, 38);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "+ Thêm mới sản phẩm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(245, 124, 0);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(16, 462);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 38);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(198, 40, 40);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(166, 462);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 38);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Xóa SP";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // pnlCenterGrid
            // 
            pnlCenterGrid.Controls.Add(dgvProducts);
            pnlCenterGrid.Dock = DockStyle.Fill;
            pnlCenterGrid.Location = new Point(14, 76);
            pnlCenterGrid.Name = "pnlCenterGrid";
            pnlCenterGrid.Padding = new Padding(0, 12, 12, 0);
            pnlCenterGrid.Size = new Size(692, 570);
            pnlCenterGrid.TabIndex = 2;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.ColumnHeadersHeight = 36;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(0, 12);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(680, 558);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // FormProductManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 660);
            Controls.Add(pnlCenterGrid);
            Controls.Add(pnlRightDetail);
            Controls.Add(pnlTopFilter);
            Name = "FormProductManagement";
            Padding = new Padding(14);
            Text = "Quản lý Sản phẩm & Kho hàng - Bách hóa Mini Hồng Phát";
            Load += FormProductManagement_Load;
            pnlTopFilter.ResumeLayout(false);
            pnlTopFilter.PerformLayout();
            pnlRightDetail.ResumeLayout(false);
            pnlRightDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            pnlCenterGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopFilter;
        private Label lblSearchCode;
        private TextBox txtSearchBarcode;
        private Label lblFilterCat;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private Button btnLoad;
        private Panel pnlRightDetail;
        private Label lblDetailHeader;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Panel pnlCenterGrid;
        private DataGridView dgvProducts;
    }
}
