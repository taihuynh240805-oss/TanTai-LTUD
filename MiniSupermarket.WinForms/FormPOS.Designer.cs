#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            pnlRightCheckout = new Panel();
            btnClearCart = new Button();
            btnCheckout = new Button();
            lblChange = new Label();
            lblChangeTitle = new Label();
            txtCashReceived = new TextBox();
            lblCashTitle = new Label();
            cboPaymentMethod = new ComboBox();
            lblPaymentMethod = new Label();
            lblTotalAmount = new Label();
            lblTotalTitle = new Label();
            lblItemCount = new Label();
            lblCustomerName = new Label();
            btnFindCustomer = new Button();
            txtCustomerPhone = new TextBox();
            lblPhoneTitle = new Label();
            lblCheckoutHeader = new Label();
            pnlLeftCart = new Panel();
            dgvCart = new DataGridView();
            pnlBarcodeBar = new Panel();
            lblBarcodeHint = new Label();
            btnAddBarcode = new Button();
            txtBarcode = new TextBox();
            lblBarcode = new Label();
            pnlRightCheckout.SuspendLayout();
            pnlLeftCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlBarcodeBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRightCheckout
            // 
            pnlRightCheckout.BackColor = Color.White;
            pnlRightCheckout.Controls.Add(btnClearCart);
            pnlRightCheckout.Controls.Add(btnCheckout);
            pnlRightCheckout.Controls.Add(lblChange);
            pnlRightCheckout.Controls.Add(lblChangeTitle);
            pnlRightCheckout.Controls.Add(txtCashReceived);
            pnlRightCheckout.Controls.Add(lblCashTitle);
            pnlRightCheckout.Controls.Add(cboPaymentMethod);
            pnlRightCheckout.Controls.Add(lblPaymentMethod);
            pnlRightCheckout.Controls.Add(lblTotalAmount);
            pnlRightCheckout.Controls.Add(lblTotalTitle);
            pnlRightCheckout.Controls.Add(lblItemCount);
            pnlRightCheckout.Controls.Add(lblCustomerName);
            pnlRightCheckout.Controls.Add(btnFindCustomer);
            pnlRightCheckout.Controls.Add(txtCustomerPhone);
            pnlRightCheckout.Controls.Add(lblPhoneTitle);
            pnlRightCheckout.Controls.Add(lblCheckoutHeader);
            pnlRightCheckout.Dock = DockStyle.Right;
            pnlRightCheckout.Location = new Point(680, 14);
            pnlRightCheckout.Name = "pnlRightCheckout";
            pnlRightCheckout.Padding = new Padding(18);
            pnlRightCheckout.Size = new Size(346, 632);
            pnlRightCheckout.TabIndex = 1;
            // 
            // lblCheckoutHeader
            // 
            lblCheckoutHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCheckoutHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblCheckoutHeader.Location = new Point(18, 16);
            lblCheckoutHeader.Name = "lblCheckoutHeader";
            lblCheckoutHeader.Size = new Size(310, 28);
            lblCheckoutHeader.TabIndex = 0;
            lblCheckoutHeader.Text = "THÔNG TIN THANH TOÁN POS";
            // 
            // lblPhoneTitle
            // 
            lblPhoneTitle.AutoSize = true;
            lblPhoneTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhoneTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhoneTitle.Location = new Point(18, 56);
            lblPhoneTitle.Name = "lblPhoneTitle";
            lblPhoneTitle.Size = new Size(192, 17);
            lblPhoneTitle.TabIndex = 1;
            lblPhoneTitle.Text = "SĐT Khách hàng thành viên:";
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(18, 80);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "VD: 0901122334...";
            txtCustomerPhone.Size = new Size(216, 26);
            txtCustomerPhone.TabIndex = 2;
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            // 
            // btnFindCustomer
            // 
            btnFindCustomer.BackColor = Color.FromArgb(41, 100, 180);
            btnFindCustomer.FlatAppearance.BorderSize = 0;
            btnFindCustomer.FlatStyle = FlatStyle.Flat;
            btnFindCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFindCustomer.ForeColor = Color.White;
            btnFindCustomer.Location = new Point(242, 79);
            btnFindCustomer.Name = "btnFindCustomer";
            btnFindCustomer.Size = new Size(86, 28);
            btnFindCustomer.TabIndex = 3;
            btnFindCustomer.Text = "Tra cứu";
            btnFindCustomer.UseVisualStyleBackColor = false;
            btnFindCustomer.Click += btnFindCustomer_Click;
            // 
            // lblCustomerName
            // 
            lblCustomerName.BackColor = Color.FromArgb(241, 245, 249);
            lblCustomerName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomerName.Location = new Point(18, 114);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Padding = new Padding(8, 0, 8, 0);
            lblCustomerName.Size = new Size(310, 34);
            lblCustomerName.TabIndex = 4;
            lblCustomerName.Text = "Khách vãng lai (Không tích điểm)";
            lblCustomerName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblItemCount
            // 
            lblItemCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblItemCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblItemCount.Location = new Point(18, 164);
            lblItemCount.Name = "lblItemCount";
            lblItemCount.Size = new Size(310, 22);
            lblItemCount.TabIndex = 5;
            lblItemCount.Text = "Tổng số món: 0 sản phẩm";
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblTotalTitle.Location = new Point(18, 194);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(165, 19);
            lblTotalTitle.TabIndex = 6;
            lblTotalTitle.Text = "TỔNG TIỀN CẦN THU:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.BackColor = Color.FromArgb(254, 242, 242);
            lblTotalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(198, 40, 40);
            lblTotalAmount.Location = new Point(18, 218);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Padding = new Padding(0, 0, 12, 0);
            lblTotalAmount.Size = new Size(310, 56);
            lblTotalAmount.TabIndex = 7;
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentMethod.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentMethod.Location = new Point(18, 290);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(158, 17);
            lblPaymentMethod.TabIndex = 8;
            lblPaymentMethod.Text = "Phương thức thanh toán:";
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Font = new Font("Segoe UI", 10F);
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt tại quầy", "QR Điện tử / Chuyển khoản", "Ví MoMo / VNPay" });
            cboPaymentMethod.Location = new Point(18, 314);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(310, 25);
            cboPaymentMethod.TabIndex = 9;
            // 
            // lblCashTitle
            // 
            lblCashTitle.AutoSize = true;
            lblCashTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCashTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblCashTitle.Location = new Point(18, 354);
            lblCashTitle.Name = "lblCashTitle";
            lblCashTitle.Size = new Size(118, 17);
            lblCashTitle.TabIndex = 10;
            lblCashTitle.Text = "Tiền khách đưa:";
            // 
            // txtCashReceived
            // 
            txtCashReceived.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtCashReceived.Location = new Point(18, 378);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            txtCashReceived.Size = new Size(310, 29);
            txtCashReceived.TabIndex = 11;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            // 
            // lblChangeTitle
            // 
            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChangeTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblChangeTitle.Location = new Point(18, 420);
            lblChangeTitle.Name = "lblChangeTitle";
            lblChangeTitle.Size = new Size(134, 17);
            lblChangeTitle.TabIndex = 12;
            lblChangeTitle.Text = "Tiền thừa trả khách:";
            // 
            // lblChange
            // 
            lblChange.BackColor = Color.FromArgb(240, 253, 244);
            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(21, 128, 61);
            lblChange.Location = new Point(18, 444);
            lblChange.Name = "lblChange";
            lblChange.Padding = new Padding(0, 0, 12, 0);
            lblChange.Size = new Size(310, 42);
            lblChange.TabIndex = 13;
            lblChange.Text = "0 đ";
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCheckout
            // 
            btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(18, 514);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(310, 52);
            btnCheckout.TabIndex = 14;
            btnCheckout.Text = "✓  THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnClearCart
            // 
            btnClearCart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnClearCart.BackColor = Color.FromArgb(198, 40, 40);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(18, 576);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(310, 38);
            btnClearCart.TabIndex = 15;
            btnClearCart.Text = "✕  HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // pnlLeftCart
            // 
            pnlLeftCart.Controls.Add(dgvCart);
            pnlLeftCart.Controls.Add(pnlBarcodeBar);
            pnlLeftCart.Dock = DockStyle.Fill;
            pnlLeftCart.Location = new Point(14, 14);
            pnlLeftCart.Name = "pnlLeftCart";
            pnlLeftCart.Padding = new Padding(0, 0, 14, 0);
            pnlLeftCart.Size = new Size(666, 632);
            pnlLeftCart.TabIndex = 0;
            // 
            // pnlBarcodeBar
            // 
            pnlBarcodeBar.BackColor = Color.White;
            pnlBarcodeBar.Controls.Add(lblBarcodeHint);
            pnlBarcodeBar.Controls.Add(btnAddBarcode);
            pnlBarcodeBar.Controls.Add(txtBarcode);
            pnlBarcodeBar.Controls.Add(lblBarcode);
            pnlBarcodeBar.Dock = DockStyle.Top;
            pnlBarcodeBar.Location = new Point(0, 0);
            pnlBarcodeBar.Name = "pnlBarcodeBar";
            pnlBarcodeBar.Size = new Size(652, 88);
            pnlBarcodeBar.TabIndex = 0;
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.ForeColor = Color.FromArgb(24, 30, 48);
            lblBarcode.Location = new Point(16, 18);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(165, 19);
            lblBarcode.TabIndex = 0;
            lblBarcode.Text = "Quét mã vạch (Barcode):";
            // 
            // txtBarcode
            // 
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.Font = new Font("Segoe UI", 11.5F);
            txtBarcode.Location = new Point(190, 14);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "Nhập mã vạch rồi nhấn Enter (VD: 893456789001)...";
            txtBarcode.Size = new Size(330, 28);
            txtBarcode.TabIndex = 1;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            // 
            // btnAddBarcode
            // 
            btnAddBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddBarcode.BackColor = Color.FromArgb(25, 118, 210);
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.Location = new Point(528, 13);
            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Size = new Size(108, 30);
            btnAddBarcode.TabIndex = 2;
            btnAddBarcode.Text = "+ Thêm món";
            btnAddBarcode.UseVisualStyleBackColor = false;
            btnAddBarcode.Click += btnAddBarcode_Click;
            // 
            // lblBarcodeHint
            // 
            lblBarcodeHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
            lblBarcodeHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblBarcodeHint.Location = new Point(16, 54);
            lblBarcodeHint.Name = "lblBarcodeHint";
            lblBarcodeHint.Size = new Size(620, 22);
            lblBarcodeHint.TabIndex = 3;
            lblBarcodeHint.Text = "Mã vạch mẫu trong kho Hồng Phát: 893456789001 (Snack), 893456789005 (Coca), 893456789009 (Sữa Vinamilk)";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(0, 88);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(652, 544);
            dgvCart.TabIndex = 1;
            // 
            // FormPOS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 660);
            Controls.Add(pnlLeftCart);
            Controls.Add(pnlRightCheckout);
            Name = "FormPOS";
            Padding = new Padding(14);
            Text = "Quầy Bán Hàng & Thanh Toán Điện Tử POS - Bách hóa Mini Hồng Phát";
            KeyDown += FormPOS_KeyDown;
            Load += (s, e) => { if (cboPaymentMethod.Items.Count > 0) cboPaymentMethod.SelectedIndex = 0; };
            pnlRightCheckout.ResumeLayout(false);
            pnlRightCheckout.PerformLayout();
            pnlLeftCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlBarcodeBar.ResumeLayout(false);
            pnlBarcodeBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRightCheckout;
        private Label lblCheckoutHeader;
        private Label lblPhoneTitle;
        private TextBox txtCustomerPhone;
        private Button btnFindCustomer;
        private Label lblCustomerName;
        private Label lblItemCount;
        private Label lblTotalTitle;
        private Label lblTotalAmount;
        private Label lblPaymentMethod;
        private ComboBox cboPaymentMethod;
        private Label lblCashTitle;
        private TextBox txtCashReceived;
        private Label lblChangeTitle;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;
        private Panel pnlLeftCart;
        private Panel pnlBarcodeBar;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Button btnAddBarcode;
        private Label lblBarcodeHint;
        private DataGridView dgvCart;
    }
}
