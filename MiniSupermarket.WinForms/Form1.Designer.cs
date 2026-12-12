namespace MiniSupermarket.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnCustomers = new Button();
            btnCategories = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(40, 55);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(720, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ MINI SUPERMARKET";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.Location = new Point(40, 120);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(720, 35);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Vui lòng chọn chức năng bạn muốn sử dụng";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCustomers
            // 
            btnCustomers.Anchor = AnchorStyles.Top;
            btnCustomers.BackColor = Color.FromArgb(42, 116, 196);
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            btnCustomers.ForeColor = Color.White;
            btnCustomers.Location = new Point(95, 205);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(285, 125);
            btnCustomers.TabIndex = 2;
            btnCustomers.Text = "Quản lý\r\nKhách hàng";
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnCategories
            // 
            btnCategories.Anchor = AnchorStyles.Top;
            btnCategories.BackColor = Color.FromArgb(39, 151, 112);
            btnCategories.Cursor = Cursors.Hand;
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(420, 205);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(285, 125);
            btnCategories.TabIndex = 3;
            btnCategories.Text = "Quản lý\r\nDanh mục";
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
            // 
            // Form1
            // 
            AcceptButton = btnCustomers;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(800, 450);
            Controls.Add(btnCategories);
            Controls.Add(btnCustomers);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            MinimumSize = new Size(700, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Supermarket - Trang chủ";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnCustomers;
        private Button btnCategories;
    }
}
