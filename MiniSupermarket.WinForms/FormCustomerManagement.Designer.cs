namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            dgvCustomers = new DataGridView();
            txtId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtMembershipRank = new TextBox();
            txtKeyword = new TextBox();
            numRewardPoints = new NumericUpDown();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            lblKeyword = new Label();
            lblId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblMembershipRank = new Label();
            lblRewardPoints = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRewardPoints).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomers
            // 
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(25, 280);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.RowTemplate.Height = 29;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(1070, 390);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            // 
            // txtId
            // 
            txtId.Location = new Point(150, 78);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(300, 31);
            txtId.TabIndex = 1;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(650, 78);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(420, 31);
            txtCustomerName.TabIndex = 2;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(150, 123);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(300, 31);
            txtPhoneNumber.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(650, 123);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(420, 31);
            txtAddress.TabIndex = 4;
            // 
            // txtMembershipRank
            // 
            txtMembershipRank.Location = new Point(150, 168);
            txtMembershipRank.Name = "txtMembershipRank";
            txtMembershipRank.Size = new Size(300, 31);
            txtMembershipRank.TabIndex = 5;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(150, 25);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(400, 31);
            txtKeyword.TabIndex = 0;
            // 
            // numRewardPoints
            // 
            numRewardPoints.Location = new Point(650, 168);
            numRewardPoints.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numRewardPoints.Name = "numRewardPoints";
            numRewardPoints.Size = new Size(200, 31);
            numRewardPoints.TabIndex = 6;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(680, 22);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 36);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(150, 220);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 36);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(265, 220);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 36);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(380, 220);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(565, 22);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 36);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(25, 28);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(71, 25);
            lblKeyword.TabIndex = 13;
            lblKeyword.Text = "Từ khóa";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 81);
            lblId.Name = "lblId";
            lblId.Size = new Size(30, 25);
            lblId.TabIndex = 14;
            lblId.Text = "ID";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(500, 81);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(130, 25);
            lblCustomerName.TabIndex = 15;
            lblCustomerName.Text = "Tên khách hàng";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(25, 126);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(111, 25);
            lblPhoneNumber.TabIndex = 16;
            lblPhoneNumber.Text = "Số điện thoại";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(500, 126);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 25);
            lblAddress.TabIndex = 17;
            lblAddress.Text = "Địa chỉ";
            // 
            // lblMembershipRank
            // 
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(25, 171);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(114, 25);
            lblMembershipRank.TabIndex = 18;
            lblMembershipRank.Text = "Hạng thành viên";
            // 
            // lblRewardPoints
            // 
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(500, 171);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(119, 25);
            lblRewardPoints.TabIndex = 19;
            lblRewardPoints.Text = "Điểm thưởng";
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 700);
            Controls.Add(lblRewardPoints);
            Controls.Add(lblMembershipRank);
            Controls.Add(lblAddress);
            Controls.Add(lblPhoneNumber);
            Controls.Add(lblCustomerName);
            Controls.Add(lblId);
            Controls.Add(lblKeyword);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(numRewardPoints);
            Controls.Add(txtKeyword);
            Controls.Add(txtMembershipRank);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(txtId);
            Controls.Add(dgvCustomers);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRewardPoints).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtMembershipRank;
        private TextBox txtKeyword;
        private NumericUpDown numRewardPoints;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblKeyword;
        private Label lblId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblMembershipRank;
        private Label lblRewardPoints;
    }
}