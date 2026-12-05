namespace MiniSupermarket.WinForms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlMenu = new Panel();
            btnOpenCategories = new Button();
            btnOpenCustomers = new Button();
            btnUserManagement = new Button();
            btnLogout = new Button();

            pnlMenu.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(24, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(472, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(15, 118, 110);
            lblSubtitle.Location = new Point(24, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(472, 24);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Đang đăng nhập với quyền: -";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // pnlMenu
            pnlMenu.BackColor = Color.White;
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(btnOpenCategories);
            pnlMenu.Controls.Add(btnOpenCustomers);
            pnlMenu.Controls.Add(btnUserManagement);
            pnlMenu.Controls.Add(btnLogout);
            pnlMenu.Location = new Point(36, 98);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(448, 314);
            pnlMenu.TabIndex = 2;

            // btnOpenCategories
            btnOpenCategories.BackColor = Color.FromArgb(37, 99, 235);
            btnOpenCategories.Cursor = Cursors.Hand;
            btnOpenCategories.FlatAppearance.BorderSize = 0;
            btnOpenCategories.FlatStyle = FlatStyle.Flat;
            btnOpenCategories.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOpenCategories.ForeColor = Color.White;
            btnOpenCategories.Location = new Point(34, 24);
            btnOpenCategories.Name = "btnOpenCategories";
            btnOpenCategories.Size = new Size(378, 50);
            btnOpenCategories.TabIndex = 0;
            btnOpenCategories.Text = "Quản lý Nhóm hàng (Categories)";
            btnOpenCategories.UseVisualStyleBackColor = false;
            btnOpenCategories.Click += btnOpenCategories_Click;

            // btnOpenCustomers
            btnOpenCustomers.BackColor = Color.FromArgb(15, 118, 110);
            btnOpenCustomers.Cursor = Cursors.Hand;
            btnOpenCustomers.FlatAppearance.BorderSize = 0;
            btnOpenCustomers.FlatStyle = FlatStyle.Flat;
            btnOpenCustomers.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOpenCustomers.ForeColor = Color.White;
            btnOpenCustomers.Location = new Point(34, 90);
            btnOpenCustomers.Name = "btnOpenCustomers";
            btnOpenCustomers.Size = new Size(378, 50);
            btnOpenCustomers.TabIndex = 1;
            btnOpenCustomers.Text = "Quản lý Khách hàng (Customers)";
            btnOpenCustomers.UseVisualStyleBackColor = false;
            btnOpenCustomers.Click += btnOpenCustomers_Click;

            // btnUserManagement
            btnUserManagement.BackColor = Color.FromArgb(79, 70, 229);
            btnUserManagement.Cursor = Cursors.Hand;
            btnUserManagement.FlatAppearance.BorderSize = 0;
            btnUserManagement.FlatStyle = FlatStyle.Flat;
            btnUserManagement.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUserManagement.ForeColor = Color.White;
            btnUserManagement.Location = new Point(34, 156);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.Size = new Size(378, 50);
            btnUserManagement.TabIndex = 2;
            btnUserManagement.Text = "Quản lý Người dùng";
            btnUserManagement.UseVisualStyleBackColor = false;
            btnUserManagement.Click += btnUserManagement_Click;

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(34, 232);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(378, 44);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(520, 444);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Supermarket - Trang chủ";
            Load += FormMain_Load;

            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlMenu = null!;
        private Button btnOpenCategories = null!;
        private Button btnOpenCustomers = null!;
        private Button btnUserManagement = null!;
        private Button btnLogout = null!;
    }
}
