using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesLibrary.Models;
using StoreAndSalesUI.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public class RolesForm : Form
    {
        private readonly RoleData _roleData = new RoleData();
        private readonly UserData _userData = new UserData();
        private readonly UserLogData _userLogData = new UserLogData();

        private readonly ListBox _rolesList = new ListBox();
        private readonly TextBox _newRoleBox = new TextBox();
        private readonly Button _addButton = new Button();
        private readonly Button _deleteButton = new Button();
        private readonly Button _saveButton = new Button();
        private readonly CheckedListBox _permissionsList = new CheckedListBox();
        private readonly Label _hintLabel = new Label();

        private bool _loading;

        public RolesForm()
        {
            Text = "الأدوار والصلاحيات";
            RightToLeft = RightToLeft.Yes;
            Font = new Font("Arial", 11F);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(760, 460);
            MinimumSize = new Size(700, 420);

            BuildLayout();

            Shown += RolesForm_Shown;
            _rolesList.SelectedIndexChanged += (s, e) => ShowSelectedRole();
            _addButton.Click += (s, e) => AddRole();
            _deleteButton.Click += (s, e) => DeleteRole();
            _saveButton.Click += (s, e) => SavePermissions();
        }

        private void BuildLayout()
        {
            var rolesPanel = new Panel { Dock = DockStyle.Right, Width = 270, Padding = new Padding(8) };
            var rolesTitle = new Label { Text = "الأدوار", Dock = DockStyle.Top, Height = 28, Font = new Font("Arial", 11F, FontStyle.Bold) };

            var addPanel = new Panel { Dock = DockStyle.Bottom, Height = 76 };
            _newRoleBox.Dock = DockStyle.Top;
            _addButton.Text = "إضافة دور";
            _addButton.Dock = DockStyle.Bottom;
            _addButton.Height = 32;
            _deleteButton.Text = "حذف الدور المحدد";
            _deleteButton.Dock = DockStyle.Bottom;
            _deleteButton.Height = 32;
            addPanel.Controls.Add(_addButton);
            addPanel.Controls.Add(_newRoleBox);

            var deletePanel = new Panel { Dock = DockStyle.Bottom, Height = 38 };
            deletePanel.Controls.Add(_deleteButton);

            _rolesList.Dock = DockStyle.Fill;
            _rolesList.DisplayMember = "RoleName";
            _rolesList.ValueMember = "Id";

            rolesPanel.Controls.Add(_rolesList);
            rolesPanel.Controls.Add(deletePanel);
            rolesPanel.Controls.Add(addPanel);
            rolesPanel.Controls.Add(rolesTitle);

            var permissionsPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            var permissionsTitle = new Label { Text = "صلاحيات الدور المحدد", Dock = DockStyle.Top, Height = 28, Font = new Font("Arial", 11F, FontStyle.Bold) };
            _hintLabel.Dock = DockStyle.Top;
            _hintLabel.Height = 24;
            _hintLabel.ForeColor = Color.DimGray;

            _permissionsList.Dock = DockStyle.Fill;
            _permissionsList.CheckOnClick = true;
            _permissionsList.IntegralHeight = false;
            foreach (var info in Permission.Grantable)
            {
                _permissionsList.Items.Add(new PermissionItem { Key = info.Key, Label = info.Label });
            }

            _saveButton.Text = "حفظ الصلاحيات";
            _saveButton.Dock = DockStyle.Bottom;
            _saveButton.Height = 36;

            permissionsPanel.Controls.Add(_permissionsList);
            permissionsPanel.Controls.Add(_saveButton);
            permissionsPanel.Controls.Add(_hintLabel);
            permissionsPanel.Controls.Add(permissionsTitle);

            Controls.Add(permissionsPanel);
            Controls.Add(rolesPanel);
        }

        private sealed class PermissionItem
        {
            public string Key;
            public string Label;
            public override string ToString() { return Label; }
        }

        private UserRoleModel SelectedRole
        {
            get { return _rolesList.SelectedItem as UserRoleModel; }
        }

        private void RolesForm_Shown(object sender, EventArgs e)
        {
            if (!UserSession.RequireAdmin())
            {
                Close();
                return;
            }
            LoadRoles(null);
        }

        private void LoadRoles(int? selectId)
        {
            try
            {
                _loading = true;
                List<UserRoleModel> roles = _userData.GetAllRoles();
                _rolesList.DataSource = null;
                _rolesList.DisplayMember = "RoleName";
                _rolesList.ValueMember = "Id";
                _rolesList.DataSource = roles;

                UserRoleModel toSelect = roles.FirstOrDefault(r => selectId.HasValue && r.Id == selectId.Value)
                                         ?? roles.FirstOrDefault();
                if (toSelect != null) _rolesList.SelectedItem = toSelect;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                _loading = false;
            }
            ShowSelectedRole();
        }

        private void ShowSelectedRole()
        {
            if (_loading) return;

            UserRoleModel role = SelectedRole;
            bool hasRole = role != null;
            bool isAdminRole = hasRole && role.Id == UserSession.AdminRoleId;

            _permissionsList.Enabled = hasRole && !isAdminRole;
            _saveButton.Enabled = hasRole && !isAdminRole;
            _deleteButton.Enabled = hasRole && !isAdminRole;
            _hintLabel.Text = isAdminRole ? "المدير يملك كل الصلاحيات ولا تُعدَّل." : "";

            if (!hasRole) return;

            try
            {
                var granted = new HashSet<string>(_roleData.GetPermissions(role.Id), StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < _permissionsList.Items.Count; i++)
                {
                    var item = (PermissionItem)_permissionsList.Items[i];
                    _permissionsList.SetItemChecked(i, isAdminRole || granted.Contains(item.Key));
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SavePermissions()
        {
            UserRoleModel role = SelectedRole;
            if (role == null) return;

            try
            {
                List<string> keys = _permissionsList.CheckedItems.Cast<PermissionItem>().Select(i => i.Key).ToList();
                _roleData.SavePermissions(role.Id, keys);
                _userLogData.AddLog(LoginDataHelper.UserId, $"تم تعديل صلاحيات الدور {role.RoleName}");
                MessageBox.Show("تم حفظ الصلاحيات. تسري على المستخدم عند تسجيل دخوله التالي.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void AddRole()
        {
            string name = _newRoleBox.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("اكتب اسم الدور أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = _roleData.CreateRole(name);
                _userLogData.AddLog(LoginDataHelper.UserId, $"تمت إضافة الدور {name}");
                _newRoleBox.Clear();
                LoadRoles(id);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void DeleteRole()
        {
            UserRoleModel role = SelectedRole;
            if (role == null) return;

            if (MessageBox.Show($"سيتم حذف الدور {role.RoleName}، هل أنت متأكد؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No) return;

            try
            {
                _roleData.DeleteRole(role.Id);
                _userLogData.AddLog(LoginDataHelper.UserId, $"تم حذف الدور {role.RoleName}");
                LoadRoles(null);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private static void ShowError(Exception ex)
        {
            UsefulMethods.LogException(ex);
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
