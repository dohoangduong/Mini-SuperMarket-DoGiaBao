namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnOpenCategories_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormCategoryManagement>();
        }

        private void btnOpenCustomers_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormCustomerManagement>();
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
