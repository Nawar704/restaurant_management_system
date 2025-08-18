using restaurantManagementSystem.Models;
using restaurantManagementSystem.Services;
using System;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes
{
    public partial class LoginScene : UserControl
    {
        public LoginScene()
        {
            InitializeComponent();
        }

        public LoginScene(IAuthService authService) : this()
        {
            AuthService = authService;
        }

        public IAuthService? AuthService { get; set; }

        public event EventHandler<SystemUser>? LoginSucceeded;

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;

            var username = txtUsername.Text?.Trim() ?? string.Empty;
            var password = txtPassword.Text ?? string.Empty;

            if (AuthService is null)
            {
                lblError.Text = "Authentication service is not configured.";
                lblError.Visible = true;
                return;
            }

            var result = await AuthService.ValidateAsync(username, password);
            if (!result.Success || result.User == null)
            {
                lblError.Text = result.ErrorMessage ?? "Invalid credentials.";
                lblError.Visible = true;
                return;
            }

            LoginSucceeded?.Invoke(this, result.User);
        }

        private void LoginScene_Load(object? sender, EventArgs e)
        {
          
        }
    }
}
