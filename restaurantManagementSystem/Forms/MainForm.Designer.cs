using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace restaurantManagementSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel scneContainer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            scneContainer = new Panel();
            SuspendLayout();
            // 
            // scneContainer
            // 
            scneContainer.BackColor = Color.Beige;
            scneContainer.Dock = DockStyle.Fill;
            scneContainer.Location = new Point(0, 0);
            scneContainer.Name = "scneContainer";
            scneContainer.Size = new Size(1361, 643);
            scneContainer.TabIndex = 0;
            scneContainer.Paint += scneContainer_Paint;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1361, 643);
            Controls.Add(scneContainer);
            Name = "MainForm";
            Text = "Restaurant Management System";
            Load += MainForm_Load;
            ResumeLayout(false);
        }
        #endregion
    }
}
