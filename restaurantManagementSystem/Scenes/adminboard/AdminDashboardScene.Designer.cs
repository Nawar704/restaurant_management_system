

namespace restaurantManagementSystem.Scenes
{
    partial class AdminDashboardScene
    {
        private Panel panelSidebar;
        private Button btnToggle;
        private Button btnFoodItems;
        private Button btnActiveOrders;
        private Button btnCompletedOrders;

        private Panel panelMain;
        private Panel headerPanel;
        private Label lblUser;
        private Panel contentPanel;

        private ToolTip toolTip1;
        private System.ComponentModel.IContainer components;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip1 = new ToolTip(components);

            panelSidebar = new Panel();
            btnCompletedOrders = new Button();
            btnActiveOrders = new Button();
            btnFoodItems = new Button();
            btnToggle = new Button();

            panelMain = new Panel();
            contentPanel = new Panel();
            headerPanel = new Panel();
            lblUser = new Label();

            SuspendLayout();

            // panelSidebar
            panelSidebar.BackColor = Color.WhiteSmoke;
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Width = 220;

            // btnToggle (hamburger)
            btnToggle.Dock = DockStyle.Top;
            btnToggle.Height = 44;
            btnToggle.Text = "≡";
            btnToggle.TextAlign = ContentAlignment.MiddleCenter;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnToggle.BackColor = Color.WhiteSmoke;
            btnToggle.Click += btnToggle_Click;

            // btnFoodItems
            btnFoodItems.Dock = DockStyle.Top;
            btnFoodItems.Height = 44;
            btnFoodItems.Text = "  Food Items";
            btnFoodItems.TextAlign = ContentAlignment.MiddleLeft;
            btnFoodItems.FlatStyle = FlatStyle.Flat;
            btnFoodItems.FlatAppearance.BorderSize = 0;
            btnFoodItems.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnFoodItems.BackColor = Color.WhiteSmoke;
            btnFoodItems.Click += btnFoodItems_Click;

            // btnActiveOrders
            btnActiveOrders.Dock = DockStyle.Top;
            btnActiveOrders.Height = 44;
            btnActiveOrders.Text = "  Active Orders";
            btnActiveOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnActiveOrders.FlatStyle = FlatStyle.Flat;
            btnActiveOrders.FlatAppearance.BorderSize = 0;
            btnActiveOrders.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnActiveOrders.BackColor = Color.WhiteSmoke;
            btnActiveOrders.Click += btnActiveOrders_Click;

            // btnCompletedOrders
            btnCompletedOrders.Dock = DockStyle.Top;
            btnCompletedOrders.Height = 44;
            btnCompletedOrders.Text = "  Completed Orders";
            btnCompletedOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnCompletedOrders.FlatStyle = FlatStyle.Flat;
            btnCompletedOrders.FlatAppearance.BorderSize = 0;
            btnCompletedOrders.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnCompletedOrders.BackColor = Color.WhiteSmoke;
            btnCompletedOrders.Click += btnCompletedOrders_Click;

            // add buttons to sidebar (top -> bottom order)
            panelSidebar.Controls.Add(btnCompletedOrders);
            panelSidebar.Controls.Add(btnActiveOrders);
            panelSidebar.Controls.Add(btnFoodItems);
            panelSidebar.Controls.Add(btnToggle);

            // panelMain
            panelMain.Dock = DockStyle.Fill;
            panelMain.BackColor = Color.White;

            // headerPanel
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.BackColor = Color.White;

            // lblUser (top-right)
            lblUser.AutoSize = true;
            lblUser.Name = "lblUser";
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUser.Text = "Signed in: Admin";
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // Place it near the right edge; it will stay aligned via Anchor
            lblUser.Location = new Point(1502 - 220 - 160, 16); // initial guess; designer can reposition
            headerPanel.Controls.Add(lblUser);

            // contentPanel
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.White;

            // add header + content to main
            panelMain.Controls.Add(contentPanel);
            panelMain.Controls.Add(headerPanel);

            // AdminDashboardScene root
            BackColor = Color.WhiteSmoke;
            Controls.Add(panelMain);
            Controls.Add(panelSidebar);
            Name = "AdminDashboardScene";
            Size = new Size(1502, 616);
            Load += AdminDashboardScene_Load;

            ResumeLayout(false);
        }
    }
}
