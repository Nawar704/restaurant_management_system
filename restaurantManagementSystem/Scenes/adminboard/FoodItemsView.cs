using System.Drawing;
using System.Windows.Forms;

namespace restaurantManagementSystem.Scenes.Views
{
    public class FoodItemsView : UserControl
    {
        public FoodItemsView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            var lbl = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Text = "Food Items",
                Location = new Point(20, 20)
            };
            BackColor = Color.White;
            Controls.Add(lbl);
            Dock = DockStyle.Fill;
        }
    }
}
