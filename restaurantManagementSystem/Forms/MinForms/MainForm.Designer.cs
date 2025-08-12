namespace restaurantManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            scneContainer = new Panel();
            loginButton = new Button();
            scneContainer.SuspendLayout();
            SuspendLayout();
            // 
            // scneContainer
            // 
            scneContainer.BackColor = Color.Beige;
            scneContainer.Controls.Add(loginButton);
            scneContainer.Dock = DockStyle.Fill;
            scneContainer.Location = new Point(0, 0);
            scneContainer.Name = "scneContainer";
            scneContainer.Size = new Size(1361, 643);
            scneContainer.TabIndex = 0;
            scneContainer.Paint += panel1_Paint;
            // 
            // button1
            // 
            loginButton.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginButton.Location = new Point(481, 491);
            loginButton.Name = "button1";
            loginButton.Size = new Size(423, 61);
            loginButton.TabIndex = 0;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += button1_Click;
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
            scneContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel scneContainer;
        private Button loginButton;
    }
}
