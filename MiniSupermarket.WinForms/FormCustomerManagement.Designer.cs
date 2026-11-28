namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            lblKeyword = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // Labels
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(24, 25);
            lblCustomerId.Text = "Mã khách hàng";
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(370, 25);
            lblCustomerName.Text = "Họ tên";
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(24, 75);
            lblPhoneNumber.Text = "Số điện thoại";
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(370, 75);
            lblAddress.Text = "Địa chỉ";
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(24, 125);
            lblRewardPoints.Text = "Điểm tích lũy";
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(370, 125);
            lblMembershipRank.Text = "Hạng thành viên";
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(24, 185);
            lblKeyword.Text = "Tìm tên hoặc SĐT";
            // 
            // Input controls
            // 
            txtCustomerId.Location = new Point(145, 20);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(200, 27);
            txtCustomerId.TabIndex = 0;
            txtCustomerName.Location = new Point(490, 20);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(300, 27);
            txtCustomerName.TabIndex = 1;
            txtPhoneNumber.Location = new Point(145, 70);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(200, 27);
            txtPhoneNumber.TabIndex = 2;
            txtAddress.Location = new Point(490, 70);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(420, 27);
            txtAddress.TabIndex = 3;
            txtRewardPoints.Location = new Point(145, 120);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(200, 27);
            txtRewardPoints.TabIndex = 4;
            txtRewardPoints.Text = "0";
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(490, 120);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(200, 28);
            cboMembershipRank.TabIndex = 5;
            cboMembershipRank.SelectedIndex = 0;
            txtKeyword.Location = new Point(145, 180);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(300, 27);
            txtKeyword.TabIndex = 6;
            // 
            // Action buttons
            // 
            btnSearch.Location = new Point(465, 178);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 32);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            btnLoad.Location = new Point(24, 230);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 34);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            btnAdd.Location = new Point(150, 230);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(276, 230);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 34);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(402, 230);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 34);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(24, 285);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(1030, 360);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 680);
            Controls.Add(dgvCustomers);
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(txtCustomerId);
            Controls.Add(txtCustomerName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtAddress);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtKeyword);
            Controls.Add(cboMembershipRank);
            Controls.Add(lblCustomerId);
            Controls.Add(lblCustomerName);
            Controls.Add(lblPhoneNumber);
            Controls.Add(lblAddress);
            Controls.Add(lblRewardPoints);
            Controls.Add(lblMembershipRank);
            Controls.Add(lblKeyword);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblCustomerId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
        private Label lblKeyword;
    }
}
