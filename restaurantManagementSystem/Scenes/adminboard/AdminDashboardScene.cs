using restaurantManagementSystem.Models;
using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;

namespace restaurantManagementSystem.Scenes
{
    public partial class AdminDashboardScene : UserControl
    {
        private SystemUser? _currentUser;

        // Lazy instances of views so the designer is happy and we keep runtime perf decent.
        private UserControl? _foodItemsView;
        private UserControl? _activeOrdersView;
        private UserControl? _completedOrdersView;

        private bool _isSidebarCollapsed = false;
        private const int SidebarExpandedWidth = 220;
        private const int SidebarCollapsedWidth = 60;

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
            // Designer-safe: don’t assume runtime-only dependencies.
            UpdateWelcome();

            // Default selection on load:
            ShowFoodItems();
        }

        private void UpdateWelcome()
        {
            var name = _currentUser?.DisplayName ?? "Admin";
            lblUser.Text = $"Signed in: {name}";
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            _isSidebarCollapsed = !_isSidebarCollapsed;

            panelSidebar.Width = _isSidebarCollapsed ? SidebarCollapsedWidth : SidebarExpandedWidth;

            // Toggle button text on collapse/expand (keep symbols minimal for designer stability)
            btnFoodItems.Text = _isSidebarCollapsed ? "" : "  Food Items";
            btnActiveOrders.Text = _isSidebarCollapsed ? "" : "  Active Orders";
            btnCompletedOrders.Text = _isSidebarCollapsed ? "" : "  Completed Orders";

            // Optional: show tooltips while collapsed
            toolTip1.SetToolTip(btnFoodItems, "Food Items");
            toolTip1.SetToolTip(btnActiveOrders, "Active Orders");
            toolTip1.SetToolTip(btnCompletedOrders, "Completed Orders");
        }

        private void btnFoodItems_Click(object sender, EventArgs e) => ShowFoodItems();
        private void btnActiveOrders_Click(object sender, EventArgs e) => ShowActiveOrders();
        private void btnCompletedOrders_Click(object sender, EventArgs e) => ShowCompletedOrders();

        private void ShowFoodItems()
        {
            _foodItemsView ??= new Views.FoodItemsView { Dock = DockStyle.Fill };
            ShowView(_foodItemsView);
            HighlightSelected(btnFoodItems);
        }

        private void ShowActiveOrders()
        {
            _activeOrdersView ??= new Views.ActiveOrdersView { Dock = DockStyle.Fill };
            ShowView(_activeOrdersView);
            HighlightSelected(btnActiveOrders);
        }

        private void ShowCompletedOrders()
        {
            _completedOrdersView ??= new Views.CompletedOrdersView { Dock = DockStyle.Fill };
            ShowView(_completedOrdersView);
            HighlightSelected(btnCompletedOrders);
        }

        private void ShowView(UserControl view)
        {
            contentPanel.SuspendLayout();
            try
            {
                contentPanel.Controls.Clear();
                contentPanel.Controls.Add(view);
            }
            finally
            {
                contentPanel.ResumeLayout();
            }
        }

        private void HighlightSelected(Button selected)
        {
            // Simple visual cue. Keep designer-safe (no runtime-only resources).
            foreach (Control c in panelSidebar.Controls)
            {
                if (c is Button b && b != btnToggle)
                {
                    b.BackColor = (b == selected) ? System.Drawing.Color.Gainsboro : System.Drawing.Color.WhiteSmoke;
                }
            }
        }
    }
}
