using System.Drawing;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes
{
    partial class LoginScene
    {
        private Label lblTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblError = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(40, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(213, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Admin Login";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(40, 100);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(280, 23);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(40, 140);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(280, 23);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(40, 190);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(280, 40);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Maroon;
            lblError.Location = new Point(40, 240);
            lblError.Name = "lblError";
            lblError.Size = new Size(41, 15);
            lblError.TabIndex = 4;
            lblError.Text = "Error...";
            lblError.Visible = false;
            // 
            // LoginScene
            // 
            BackColor = Color.Beige;
            Controls.Add(lblTitle);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblError);
            Name = "LoginScene";
            Size = new Size(1502, 746);
            Load += LoginScene_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
