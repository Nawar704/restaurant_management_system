using restaurantManagementSystem.Models;
using System;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes
{
    public partial class AdminDashboardScene : UserControl
    {
        private SystemUser? _currentUser;

        // Designer-friendly ctor
        public AdminDashboardScene()
        {
            InitializeComponent();
        }

        // Optional runtime convenience ctor
        public AdminDashboardScene(SystemUser currentUser) : this()
        {
            SetUser(currentUser);
        }

        public void SetUser(SystemUser user)
        {
            _currentUser = user;
            UpdateWelcome();
        }

        private void AdminDashboardScene_Load(object? sender, EventArgs e)
        {
            // Keep light for designer safety
            UpdateWelcome();
        }

        private void UpdateWelcome()
        {
            var name = _currentUser?.DisplayName ?? "Admin";
            lblWelcome.Text = $"Welcome, {name} 👋";
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
