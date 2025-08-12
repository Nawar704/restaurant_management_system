using Microsoft.VisualBasic.ApplicationServices;
using restaurantManagementSystem.Models;
using restaurantManagementSystem.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes
{
    public class LoginScene : BaseScene
    {
        private readonly IAuthService _authService;

        private Label lblTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;

        public event EventHandler<SystemUser>? LoginSucceeded;

        public LoginScene(IAuthService authService)
        {
            _authService = authService;
            BuildUi();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.Beige;

            lblTitle = new Label
            {
                Text = "Admin Login",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(40, 30)
            };

            txtUsername = new TextBox
            {
                PlaceholderText = "Username",
                Location = new Point(40, 100),
                Width = 280
            };

            txtPassword = new TextBox
            {
                PlaceholderText = "Password",
                UseSystemPasswordChar = true,
                Location = new Point(40, 140),
                Width = 280
            };

            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(40, 190),
                Width = 280,
                Height = 40
            };
            btnLogin.Click += OnLoginClicked;

            lblError = new Label
            {
                ForeColor = Color.Maroon,
                AutoSize = true,
                Location = new Point(40, 240),
                Visible = false
            };

            Controls.Add(lblTitle);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblError);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // LoginScene
            // 
            Name = "LoginScene";
            Load += LoginScene_Load;
            ResumeLayout(false);

        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            lblError.Visible = false;

            var username = txtUsername.Text?.Trim() ?? "";
            var password = txtPassword.Text ?? "";

            var result = await _authService.ValidateAsync(username, password);
            if (!result.Success || result.User == null)
            {
                lblError.Text = result.ErrorMessage ?? "Invalid credentials.";
                lblError.Visible = true;
                return;
            }

            // Raise event to MainForm so it can route to next scene
            LoginSucceeded?.Invoke(this, result.User);
        }

        private void LoginScene_Load(object sender, EventArgs e)
        {

        }
    }
}
