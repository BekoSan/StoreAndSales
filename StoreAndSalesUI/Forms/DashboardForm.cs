using StoreAndSalesUI.Helpers;
using StoreAndSalesUI.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public partial class DashboardForm : Form
    {
        private ILogout _loginForm;

        public DashboardForm(ILogout logout = null)
        {
            InitializeComponent();
            ApplyMainMenuStyle();
            _loginForm = logout;
        }

        // الزر -> الصلاحية المطلوبة. null = للمدير فقط. أي زر غير مذكور يبقى معطلاً لغير المدير.
        private Dictionary<Button, string> ButtonPermissions()
        {
            return new Dictionary<Button, string>
            {
                { salesButton, Permission.Sales },
                { purchasesButton, Permission.Purchases },
                { customersButton, Permission.Customers },
                { suppliersButton, Permission.Suppliers },
                { itemsButton, Permission.Items },
                { unitsButton, Permission.Units },
                { storePreviewButton, Permission.StoreView },
                { storesButton, Permission.Stores },
                { storeTransferButton, Permission.StoreTransfer },
                { treasuryButton, Permission.Treasury },
                { userLogsButton, Permission.UserLogs },
                { usersButton, null },
                { backupFormButton, null },
                { rolesButton, null },
            };
        }

        private void ConfigureUserSession()
        {
            Dictionary<Button, string> map = ButtonPermissions();

            foreach (Button button in Controls.OfType<Button>())
            {
                if (button == signOutButton) continue;

                string required;
                button.Enabled = map.TryGetValue(button, out required)
                    ? UserSession.CanOpen(required)
                    : UserSession.IsAdmin;
            }

            SyncMainMenu();
        }

        private void itemsButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Items)) return;
            new ItemsForm().ShowDialog();
        }

        private void unitsButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Units)) return;
            new UnitsForm().ShowDialog();
        }

        private void suppliersButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Suppliers)) return;
            new SuppliersForm().ShowDialog();
        }

        private void customersButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Customers)) return;
            new CustomersForm().ShowDialog();
        }

        private void purchasesButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Purchases)) return;
            new PurchasesForm().ShowDialog();
        }

        private void salesButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Sales)) return;
            new SalesForm().ShowDialog();
        }

        private void storePreviewButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.StoreView)) return;
            new StoreViewForm().ShowDialog();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            ConfigureUserSession();
        }

        private void signOutButton_Click(object sender, EventArgs e)
        {
            _loginForm.Logout(this);
        }

        private void usersButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(null)) return;
            new UsersForm().ShowDialog();
        }

        private void backupFormButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(null)) return;
            new DatabaseAdminForm().ShowDialog();
        }

        private void userLogsButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.UserLogs)) return;
            new UserLogsForm().ShowDialog();
        }


        private void storesButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Stores)) return;
            new StoresForm().ShowDialog();
        }

        private void storeTransferButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.StoreTransfer)) return;
            new StoreTransferForm().ShowDialog();
        }


        private void DashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _loginForm.Logout(this);
        }

        private void treasuryButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(Permission.Treasury)) return;
            new TreasuryForm().ShowDialog();
        }

        private void rolesButton_Click(object sender, EventArgs e)
        {
            if (!UserSession.Require(null)) return;
            new RolesForm().ShowDialog();
        }
    }
}
