namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            pnlCard = new Panel();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();

            pnlCard.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(24, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(392, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 56);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(392, 22);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Siêu thị Mini - Xác thực JWT";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblUser);
            pnlCard.Controls.Add(txtUser);
            pnlCard.Controls.Add(lblPass);
            pnlCard.Controls.Add(txtPass);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Location = new Point(32, 92);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(376, 196);
            pnlCard.TabIndex = 2;

            // lblUser
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(51, 65, 85);
            lblUser.Location = new Point(24, 20);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(120, 22);
            lblUser.TabIndex = 0;
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(24, 44);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(326, 27);
            txtUser.TabIndex = 1;

            // lblPass
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(51, 65, 85);
            lblPass.Location = new Point(24, 82);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(120, 22);
            lblPass.TabIndex = 2;
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(24, 106);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(326, 27);
            txtPass.TabIndex = 3;
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(24, 146);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(326, 36);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(440, 320);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Mini Supermarket";

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlCard = null!;
        private Label lblUser = null!;
        private TextBox txtUser = null!;
        private Label lblPass = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;
    }
}
