namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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
            grpInput = new GroupBox();
            lblUserId = new Label();
            txtUserId = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            chkIsActive = new CheckBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            grpSearch = new GroupBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            dgvUsers = new DataGridView();

            grpInput.SuspendLayout();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NGƯỜI DÙNG (USERS - CHỈ ADMIN)";

            // grpInput
            grpInput.BackColor = Color.White;
            grpInput.Controls.Add(lblUserId);
            grpInput.Controls.Add(txtUserId);
            grpInput.Controls.Add(lblUsername);
            grpInput.Controls.Add(txtUsername);
            grpInput.Controls.Add(lblRole);
            grpInput.Controls.Add(cboRole);
            grpInput.Controls.Add(lblFullName);
            grpInput.Controls.Add(txtFullName);
            grpInput.Controls.Add(chkIsActive);
            grpInput.Controls.Add(lblPassword);
            grpInput.Controls.Add(txtPassword);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(btnUpdate);
            grpInput.Controls.Add(btnDelete);
            grpInput.Controls.Add(btnLoad);
            grpInput.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpInput.ForeColor = Color.FromArgb(51, 65, 85);
            grpInput.Location = new Point(20, 50);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(880, 198);
            grpInput.TabIndex = 1;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin tài khoản người dùng";

            // lblUserId
            lblUserId.Font = new Font("Segoe UI", 9.5F);
            lblUserId.Location = new Point(20, 35);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(95, 23);
            lblUserId.TabIndex = 0;
            lblUserId.Text = "Mã User:";

            // txtUserId
            txtUserId.BackColor = Color.FromArgb(241, 245, 249);
            txtUserId.Font = new Font("Segoe UI", 9.5F);
            txtUserId.Location = new Point(120, 32);
            txtUserId.Name = "txtUserId";
            txtUserId.ReadOnly = true;
            txtUserId.Size = new Size(120, 27);
            txtUserId.TabIndex = 1;

            // lblUsername
            lblUsername.Font = new Font("Segoe UI", 9.5F);
            lblUsername.Location = new Point(265, 35);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(115, 23);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Tên đăng nhập:";

            // txtUsername
            txtUsername.Font = new Font("Segoe UI", 9.5F);
            txtUsername.Location = new Point(385, 32);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 27);
            txtUsername.TabIndex = 3;

            // lblRole
            lblRole.Font = new Font("Segoe UI", 9.5F);
            lblRole.Location = new Point(610, 35);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(65, 23);
            lblRole.TabIndex = 4;
            lblRole.Text = "Vai trò:";

            // cboRole
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 9.5F);
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier" });
            cboRole.Location = new Point(680, 32);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(175, 28);
            cboRole.TabIndex = 5;

            // lblFullName
            lblFullName.Font = new Font("Segoe UI", 9.5F);
            lblFullName.Location = new Point(20, 75);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(95, 23);
            lblFullName.TabIndex = 6;
            lblFullName.Text = "Họ và tên:";

            // txtFullName
            txtFullName.Font = new Font("Segoe UI", 9.5F);
            txtFullName.Location = new Point(120, 72);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(465, 27);
            txtFullName.TabIndex = 7;

            // chkIsActive
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 9.5F);
            chkIsActive.Location = new Point(610, 74);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(140, 25);
            chkIsActive.TabIndex = 8;
            chkIsActive.Text = "Đang hoạt động";
            chkIsActive.UseVisualStyleBackColor = true;

            // lblPassword
            lblPassword.Font = new Font("Segoe UI", 9.5F);
            lblPassword.Location = new Point(20, 115);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(95, 23);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Mật khẩu:";

            // txtPassword
            txtPassword.Font = new Font("Segoe UI", 9.5F);
            txtPassword.Location = new Point(120, 112);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Tối thiểu 6 ký tự (khi Sửa: để trống nếu không đổi mật khẩu)";
            txtPassword.Size = new Size(735, 27);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;

            // btnAdd
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(120, 150);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 34);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(257, 150);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(125, 34);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(394, 150);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 34);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // btnLoad
            btnLoad.BackColor = Color.FromArgb(71, 85, 105);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(531, 150);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(125, 34);
            btnLoad.TabIndex = 14;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            // grpSearch
            grpSearch.BackColor = Color.White;
            grpSearch.Controls.Add(lblKeyword);
            grpSearch.Controls.Add(txtKeyword);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSearch.ForeColor = Color.FromArgb(51, 65, 85);
            grpSearch.Location = new Point(20, 258);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(880, 66);
            grpSearch.TabIndex = 2;
            grpSearch.TabStop = false;
            grpSearch.Text = "Tìm kiếm theo Tên đăng nhập hoặc Họ tên";

            // lblKeyword
            lblKeyword.Font = new Font("Segoe UI", 9.5F);
            lblKeyword.Location = new Point(20, 28);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(140, 23);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Từ khóa tìm kiếm:";

            // txtKeyword
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Location = new Point(165, 25);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(555, 27);
            txtKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.BackColor = Color.FromArgb(15, 118, 110);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(732, 23);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(123, 31);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvUsers.ColumnHeadersHeight = 34;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.Location = new Point(20, 336);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 28;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(880, 244);
            dgvUsers.TabIndex = 3;
            dgvUsers.CellClick += dgvUsers_CellClick;

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(920, 600);
            Controls.Add(lblTitle);
            Controls.Add(grpInput);
            Controls.Add(grpSearch);
            Controls.Add(dgvUsers);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormUserManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Người dùng - Mini Supermarket";
            Load += FormUserManagement_Load;

            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private GroupBox grpInput = null!;
        private Label lblUserId = null!;
        private TextBox txtUserId = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private CheckBox chkIsActive = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnLoad = null!;
        private GroupBox grpSearch = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private DataGridView dgvUsers = null!;
    }
}
