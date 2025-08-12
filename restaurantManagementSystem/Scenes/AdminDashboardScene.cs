using Microsoft.VisualBasic.ApplicationServices;
using restaurantManagementSystem.Models;
using System.Drawing;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes
{
    public class AdminDashboardScene : BaseScene
    {
        private readonly SystemUser _currentUser;

        public AdminDashboardScene(SystemUser currentUser)
        {
            _currentUser = currentUser;
            BuildUi();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.WhiteSmoke;

            Controls.Add(new Label
            {
                Text = $"Welcome, {_currentUser.DisplayName} 👋",
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 30)
            });

            // Add more admin widgets here (Orders, Tables, Billing, Reports...)
            Controls.Add(new Label
            {
                Text = "Admin Dashboard (Stage 2)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Location = new Point(30, 70)
            });
        }
    }
}
