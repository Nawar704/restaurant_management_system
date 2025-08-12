using Microsoft.VisualBasic.ApplicationServices;
using restaurantManagementSystem.Models;
using restaurantManagementSystem.Scenes;
using restaurantManagementSystem.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace restaurantManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly IAuthService _authService;

        public MainForm()
        {
            InitializeComponent();
            _authService = new AuthService(); // could be injected later
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowLogin();
        }

        private void ShowLogin()
        {
            var login = new LoginScene(_authService);
            login.LoginSucceeded += OnLoginSucceeded;
            ShowScene(login);
        }

        private void OnLoginSucceeded(object? sender, SystemUser user)
        {
            var admin = new AdminDashboardScene(user);
            ShowScene(admin);
        }

        /// <summary>Replaces current scene inside scneContainer safely.</summary>
        private void ShowScene(UserControl scene)
        {
            // Dispose old controls to avoid memory leaks
            foreach (Control c in scneContainer.Controls.Cast<Control>().ToArray())
            {
                c.Dispose();
            }
            scneContainer.Controls.Clear();

            scene.Dock = DockStyle.Fill;
            scneContainer.Controls.Add(scene);
        }

        private void scneContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
