using System.Drawing;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes
{
    partial class AdminDashboardScene
    {
        private Label lblWelcome;
        private Label lblSubtitle;

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            lblSubtitle = new Label();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcome.Location = new Point(30, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(248, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, Admin 👋";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 12F);
            lblSubtitle.Location = new Point(30, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(201, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Admin Dashboard (Stage 2)";
            // 
            // AdminDashboardScene
            // 
            BackColor = Color.WhiteSmoke;
            Controls.Add(lblWelcome);
            Controls.Add(lblSubtitle);
            Name = "AdminDashboardScene";
            Size = new Size(1502, 616);
            Load += AdminDashboardScene_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
