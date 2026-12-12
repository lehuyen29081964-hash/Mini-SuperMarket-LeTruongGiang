namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnLogin = null!;
    private Label lblUser = null!;
    private Label lblPass = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        txtUser = new TextBox();
        txtPass = new TextBox();
        btnLogin = new Button();
        lblUser = new Label();
        lblPass = new Label();
        SuspendLayout();
        // 
        // txtUser
        // 
        txtUser.Location = new Point(155, 40);
        txtUser.Name = "txtUser";
        txtUser.Size = new Size(220, 27);
        txtUser.TabIndex = 0;
        // 
        // txtPass
        // 
        txtPass.Location = new Point(155, 88);
        txtPass.Name = "txtPass";
        txtPass.Size = new Size(220, 27);
        txtPass.TabIndex = 1;
        txtPass.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(155, 137);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(110, 35);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Location = new Point(35, 43);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(101, 20);
        lblUser.TabIndex = 3;
        lblUser.Text = "Tên đăng nhập";
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Location = new Point(35, 91);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(70, 20);
        lblPass.TabIndex = 4;
        lblPass.Text = "Mật khẩu";
        // 
        // FormLogin
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 210);
        Controls.Add(lblPass);
        Controls.Add(lblUser);
        Controls.Add(btnLogin);
        Controls.Add(txtPass);
        Controls.Add(txtUser);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - MiniSupermarket";
        ResumeLayout(false);
        PerformLayout();
    }
}
