namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public bool IsLoggingOut { get; private set; }

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            lblSubtitle.Text = $"Đang đăng nhập với quyền: {SessionManager.CurrentRole}";
            Text = $"Mini Supermarket - Trang chủ ({SessionManager.CurrentRole})";

            if (SessionManager.CurrentRole != "Admin")
            {
                btnUserManagement.Enabled = false;
                btnUserManagement.BackColor = Color.FromArgb(148, 163, 184);
                btnUserManagement.Text = "Quản lý Người dùng (Chỉ Admin)";
            }
        }

        private void btnOpenCategories_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormCategoryManagement>();
        }

        private void btnOpenCustomers_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormCustomerManagement>();
        }

        private void btnUserManagement_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormUserManagement>();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            foreach (var form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form is FormCategoryManagement || form is FormCustomerManagement || form is FormUserManagement)
                {
                    form.Close();
                }
            }

            SessionManager.Clear();
            IsLoggingOut = true;
            Close();
        }

        private static void OpenOrActivateForm<T>() where T : Form, new()
        {
            var existing = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                existing.Activate();
                return;
            }

            var form = new T();
            form.Show();
        }
    }
}
