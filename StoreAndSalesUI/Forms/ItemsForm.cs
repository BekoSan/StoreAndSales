using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesLibrary.Models;
using StoreAndSalesUI.Helpers;
using StoreAndSalesUI.Interfaces;
using StoreAndSalesUI.ViewModels;
using System;
using System.Drawing;

using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;

namespace StoreAndSalesUI.Forms
{
    public partial class ItemsForm : Form, IUnitRequester
    {

        private enum ItemExpiryState
        {
            NotApplicable,
            Valid,
            Warning,
            Expired
        }

        public ItemsForm()
        {
            InitializeComponent();
        }

        #region Private Members

        private ItemData _itemData = new ItemData(UsefulMethods.ConnectionStringName());
        private ItemUnitData _itemUnitData = new ItemUnitData();
        private StoreData _storeData = new StoreData();
        private List<Store> _stores = new List<Store>();
        private Item _item = new Item();
        private List<ItemUnitView> _itemUnits = new List<ItemUnitView>();
        private List<Item> Items = new List<Item>();
        private UnitData _unitData = new UnitData();
        private UserLogData _userLogData = new UserLogData();
        private readonly Dictionary<int, int> _itemQuantities = new Dictionary<int, int>();
        private int _lastEditedItemId;
        private bool _isItemNameSortAscending = true;
        private static readonly StringComparer ItemNameComparer = StringComparer.Create(
            CultureInfo.GetCultureInfo("ar-SA"), true);

        #endregion

        #region Private Methods

        private void CollectData()
        {
            _item.ItemName = itemNameTextBox.Text;
            _item.ReorderLevel = reorderLevelTextBox.Text.ParseToInt();
            _item.HasExpiryDate = hasExpiryDateCheckBox.Checked;
            _item.ExpiryDate = hasExpiryDateCheckBox.Checked
                ? expiryDateTimePicker.Value.Date
                : (DateTime?)null;
            _item.ExpiryAlertDays = Convert.ToInt32(expiryAlertDaysNumericUpDown.Value);
            _item.ItemUnits.Clear();

            if (itemUnitsDataGridView.Rows.Count != 0)
            {
                foreach (DataGridViewRow dgvRow in itemUnitsDataGridView.Rows)
                {
                    _item.ItemUnits.Add(new ItemUnit
                    {
                        Id = dgvRow.Cells[1].Value.ToString().ParseToInt(),
                        ItemId = _item.Id,
                        UnitId = dgvRow.Cells[0].Value.ToString().ParseToInt(),
                        UnitPrice = dgvRow.Cells[3].Value.ToString().ParseToDecimal(),
                        ConversionFactor = ReadConversionFactor(dgvRow)
                    });
                }
            }
        }

        // خلية المعامل: فارغة = غير محدد، وأي نص غير رقمي يُعد 0 فيرفضه التحقق لاحقاً
        private static decimal? ReadConversionFactor(DataGridViewRow dgvRow)
        {
            string text = Convert.ToString(dgvRow.Cells[4].Value);
            if (string.IsNullOrWhiteSpace(text)) return null;
            return text.Trim().ParseToDecimal();
        }

        private void LoadItems()
        {
            Items = _itemData.GetAllItems() ?? new List<Item>();
            LoadItemQuantities();
            itemsDataGridView.AutoGenerateColumns = false;
            itemsDataGridView.DataSource = SortItems(Items);

        }

        private void LoadStores()
        {
            _stores = _storeData.GetAllStores() ?? new List<Store>();
            storesComboBox.DataSource = _stores;
            storesComboBox.ValueMember = "Id";
            storesComboBox.DisplayMember = "StoreName";
            storesComboBox.SelectedValue = _storeData.GetDefaultStoreId();
        }

        private int GetSelectedStoreId()
        {
            int selectedStoreId;
            return storesComboBox.SelectedValue != null
                && int.TryParse(storesComboBox.SelectedValue.ToString(), out selectedStoreId)
                ? selectedStoreId
                : _storeData.GetDefaultStoreId();
        }

        private List<Item> SortItems(IEnumerable<Item> source)
        {
            IOrderedEnumerable<Item> orderedItems = (source ?? Enumerable.Empty<Item>())
                .OrderBy(item => item.ItemName ?? string.Empty, ItemNameComparer);

            return _isItemNameSortAscending
                ? orderedItems.ToList()
                : orderedItems.Reverse().ToList();
        }

        private void UpdateSortButtonText()
        {
            sortItemsButton.Text = _isItemNameSortAscending
                ? "ترتيب: أ → ي / A → Z"
                : "ترتيب: ي → أ / Z → A";
        }

        private void SelectItem()
        {
            Item selectedItem = itemsDataGridView.CurrentRow == null
                ? null
                : itemsDataGridView.CurrentRow.DataBoundItem as Item;

            if (selectedItem == null)
            {
                return;
            }

            _item.Id = selectedItem.Id;
            _item.ItemName = selectedItem.ItemName;
            _item.ReorderLevel = selectedItem.ReorderLevel;
            _item.HasExpiryDate = selectedItem.HasExpiryDate;
            _item.ExpiryDate = selectedItem.ExpiryDate;
            _item.ExpiryAlertDays = selectedItem.ExpiryAlertDays;
            _itemUnits = _itemUnitData.GetItemUnits<ItemUnitView>(_item.Id);
        }

        private void LoadItemData()
        {
            itemNameTextBox.Text = _item.ItemName;
            reorderLevelTextBox.Text = _item.ReorderLevel.ToString();
            hasExpiryDateCheckBox.Checked = _item.HasExpiryDate;
            expiryDateTimePicker.Value = _item.ExpiryDate.HasValue
                ? _item.ExpiryDate.Value.Date
                : DateTime.Today.AddMonths(1);
            expiryAlertDaysNumericUpDown.Value = Math.Min(
                expiryAlertDaysNumericUpDown.Maximum,
                Math.Max(expiryAlertDaysNumericUpDown.Minimum,
                    _item.ExpiryAlertDays <= 0 ? 30 : _item.ExpiryAlertDays));
            UpdateExpiryControls();
        }

        private void LoadItemQuantities()
        {
            _itemQuantities.Clear();

            int defaultUnitId = UsefulMethods.GetDefaultUnitId();
            List<ItemUnitValue> allQuantities = Properties.Settings.Default.IsQuantityFilter
                    ? _itemData.GetAllItemQuantitiesAfterDate(Properties.Settings.Default.FilterDate, GetSelectedStoreId())
                    : _itemData.GetAllItemQuantities(GetSelectedStoreId())
                ?? new List<ItemUnitValue>();

            // تحميل الكميات باستعلام واحد ثم استخدام الوحدة الافتراضية فقط.
            foreach (ItemUnitValue itemQuantity in allQuantities)
            {
                if (itemQuantity.UnitId == defaultUnitId)
                {
                    _itemQuantities[itemQuantity.ItemId] = Math.Max(0, itemQuantity.ItemQuantity);
                }
            }

            // الأصناف التي لا يوجد لها سجل كمية تعرض صفراً بدلاً من تنفيذ استعلام إضافي.
            foreach (Item item in Items)
            {
                if (!_itemQuantities.ContainsKey(item.Id))
                {
                    _itemQuantities[item.Id] = 0;
                }
            }
        }

        private bool IsLowStock(Item item)
        {
            int quantity;
            return item != null
                && item.ReorderLevel > 0
                && _itemQuantities.TryGetValue(item.Id, out quantity)
                && quantity <= item.ReorderLevel;
        }

        private ItemExpiryState GetExpiryState(Item item)
        {
            if (item == null || !item.HasExpiryDate || !item.ExpiryDate.HasValue)
            {
                return ItemExpiryState.NotApplicable;
            }

            DateTime expiryDate = item.ExpiryDate.Value.Date;
            if (expiryDate < DateTime.Today)
            {
                return ItemExpiryState.Expired;
            }

            int alertDays = item.ExpiryAlertDays <= 0 ? 30 : item.ExpiryAlertDays;
            return expiryDate <= DateTime.Today.AddDays(alertDays)
                ? ItemExpiryState.Warning
                : ItemExpiryState.Valid;
        }

        private static string GetExpiryStatusText(Item item, ItemExpiryState state)
        {
            if (state == ItemExpiryState.NotApplicable)
            {
                return "لا ينطبق";
            }

            DateTime expiryDate = item.ExpiryDate.Value.Date;
            if (state == ItemExpiryState.Expired)
            {
                return string.Format("منتهي منذ {0} يوم", (DateTime.Today - expiryDate).Days);
            }

            if (state == ItemExpiryState.Warning)
            {
                return string.Format("ينتهي خلال {0} يوم", (expiryDate - DateTime.Today).Days);
            }

            return "صالح حتى " + expiryDate.ToString("yyyy/MM/dd");
        }

        private void UpdateExpiryControls()
        {
            bool hasExpiryDate = hasExpiryDateCheckBox.Checked;
            expiryDateTimePicker.Enabled = hasExpiryDate;
            expiryAlertDaysNumericUpDown.Enabled = hasExpiryDate;
            expiryDateLabel.Enabled = hasExpiryDate;
            expiryAlertDaysLabel.Enabled = hasExpiryDate;
        }

        private void itemsDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // منع ظهور نافذة DataGridView الافتراضية عند فشل تحويل قيمة عرضية.
            e.ThrowException = false;
        }

        private void itemsDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Item item = itemsDataGridView.Rows[e.RowIndex].DataBoundItem as Item;
            if (item == null)
            {
                return;
            }

            bool isSelected = itemsDataGridView.Rows[e.RowIndex].Selected;
            e.CellStyle.BackColor = isSelected
                ? Color.FromArgb(0, 150, 136)
                : Color.White;
            e.CellStyle.ForeColor = isSelected
                ? Color.White
                : Color.FromArgb(48, 58, 70);
            e.CellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            e.CellStyle.SelectionForeColor = Color.White;

            ItemExpiryState expiryState = GetExpiryState(item);

            if (e.ColumnIndex == expiryStatusColumn.Index)
            {
                e.Value = GetExpiryStatusText(item, expiryState);
                e.FormattingApplied = true;
            }

            if (e.ColumnIndex == itemSerialColumn.Index)
            {
                e.Value = (e.RowIndex + 1).ToString();
                e.FormattingApplied = true;
            }

            if (e.ColumnIndex == quantityColumn.Index)
            {
                int quantity;
                int displayQuantity = _itemQuantities.TryGetValue(item.Id, out quantity) ? quantity : 0;
                e.Value = displayQuantity.ToString("N0");
                e.FormattingApplied = true;
            }

            if (expiryState == ItemExpiryState.Expired)
            {
                e.CellStyle.BackColor = isSelected ? Color.Firebrick : Color.MistyRose;
                e.CellStyle.ForeColor = isSelected ? Color.White : Color.DarkRed;
                e.CellStyle.SelectionBackColor = Color.Firebrick;
                e.CellStyle.SelectionForeColor = Color.White;
                return;
            }

            if (expiryState == ItemExpiryState.Warning)
            {
                e.CellStyle.BackColor = isSelected ? Color.DarkGoldenrod : Color.LemonChiffon;
                e.CellStyle.ForeColor = isSelected ? Color.White : Color.SaddleBrown;
                e.CellStyle.SelectionBackColor = Color.DarkGoldenrod;
                e.CellStyle.SelectionForeColor = Color.White;
                return;
            }

            if (!IsLowStock(item))
            {
                return;
            }

            isSelected = itemsDataGridView.Rows[e.RowIndex].Selected;
            e.CellStyle.BackColor = isSelected ? Color.IndianRed : Color.MistyRose;
            e.CellStyle.ForeColor = isSelected ? Color.White : Color.DarkRed;
            e.CellStyle.SelectionBackColor = Color.IndianRed;
            e.CellStyle.SelectionForeColor = Color.White;
        }

        private void LoadItemUnits()
        {
            itemUnitsDataGridView.Rows.Clear();

            _itemUnits.ForEach(itemUnit =>
            {
                itemUnitsDataGridView.Rows.Add(itemUnit.Id, itemUnit.ItemUnitId, itemUnit.UnitName, itemUnit.UnitPrice, itemUnit.ConversionFactor);
            });
        }

        private void ClearForm()
        {
            itemNameTextBox.Clear();
            reorderLevelTextBox.Clear();
            hasExpiryDateCheckBox.Checked = false;
            expiryDateTimePicker.Value = DateTime.Today.AddMonths(1);
            expiryAlertDaysNumericUpDown.Value = 30;
            UpdateExpiryControls();
            itemUnitsDataGridView.Rows.Clear();

            searchTextBox.Clear();
            _item = new Item();
        }

        private void ChooseUnitToAdd()
        {
            new ChooseUnitForm(this).ShowDialog();
        }

        private void LoadDefaultUnit()
        {
            var unit = _unitData.GetUnitById(UsefulMethods.GetDefaultUnitId());
            itemUnitsDataGridView.Rows.Add(unit.Id, 0, unit.UnitName, 0, 1);   // الوحدة الأساسية معاملها 1
        }

        private bool IsValidData()
        {
            bool output = true;

            if (_item.ItemName.Length == 0)
            {
                MessageBox.Show("يجب إدخال إسم الصنف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
                itemNameTextBox.Focus();
            }
            else if (_item.ReorderLevel < 0)
            {
                MessageBox.Show("يجب أن يكون حد إعادة الطلب صفرًا أو أكبر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
                reorderLevelTextBox.Focus();
            }
            else if (_item.ItemUnits.Count == 0)
            {

                MessageBox.Show("يجب إضافة وحدة على الأقل للصنف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
                addUnitButton.Focus();
            }
            else if (_item.ItemUnits.Count > 1
                && _item.ItemUnits.Any(unit => !unit.ConversionFactor.HasValue || unit.ConversionFactor.Value <= 0))
            {
                MessageBox.Show("عند وجود أكثر من وحدة يجب إدخال عمود (تعادل) لكل وحدة بقيمة أكبر من صفر.\nمثال: الحبة = 1 ، الكرتونة = 12",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
                itemUnitsDataGridView.Focus();
            }

            return output;
        }

        private bool IsUnitDublicated(int unitId)
        {
            bool output = false;
            foreach (DataGridViewRow dgvRow in itemUnitsDataGridView.Rows)
            {
                if (dgvRow.Cells[0].Value.ToString().ParseToInt() == unitId)
                {
                    output = true;
                    break;
                }
            }

            return output;
        }

        private bool Save()
        {
            try
            {
                if (_item.Id != 0)
                {
                    if (MessageBox.Show("سيتم تعديل البيانات ، هل أنت متأكد؟", "تأكيد التعديل",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        return false;
                    }

                    _itemData.EditItem(_item);
                    _lastEditedItemId = _item.Id;
                    _userLogData.AddLog(LoginDataHelper.UserId, $"تم تعديل الصنــف {_item.ItemName}");

                    MessageBox.Show("تم التعديل بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _lastEditedItemId = 0;
                    _itemData.CreateItem(_item);
                    _userLogData.AddLog(LoginDataHelper.UserId, $"تمت إضافة الصنـــف {_item.ItemName}");
                    MessageBox.Show("تمت الإضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UsefulMethods.LogException(ex);
                return false;
            }
        }

        private void ArchiveItem()
        {
            if (_item.Id == 0) return;
            if (!UserSession.Require(Permission.DeleteRecords)) return;
            try
            {
                if (MessageBox.Show("هل أنت متأكد من الحــذف؟", "تأكيد الحــذف",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.No) return;
                _itemData.ArchiveItem(_item.Id);
                _userLogData.AddLog(LoginDataHelper.UserId, $"تم حـــذف الصنــف {_item.ItemName}");
                MessageBox.Show("تم الحذف بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UsefulMethods.LogException(ex);
            }
        }

        private void ResetForm()
        {
            ClearForm();
            LoadItems();
            FocusItem(_lastEditedItemId);
            _lastEditedItemId = 0;
            LoadDefaultUnit();
        }

        private void FocusItem(int itemId)
        {
            if (itemId == 0 || itemsDataGridView.Rows.Count == 0)
            {
                return;
            }

            for (int rowIndex = 0; rowIndex < itemsDataGridView.Rows.Count; rowIndex++)
            {
                Item item = itemsDataGridView.Rows[rowIndex].DataBoundItem as Item;
                if (item == null || item.Id != itemId)
                {
                    continue;
                }

                itemsDataGridView.ClearSelection();
                itemsDataGridView.Rows[rowIndex].Selected = true;
                itemsDataGridView.CurrentCell = itemsDataGridView.Rows[rowIndex].Cells[itemNameColumn.Index];
                itemsDataGridView.FirstDisplayedScrollingRowIndex = rowIndex;
                return;
            }
        }

        private void Search(string searchText)
        {
            var filter = Items.Where(item => item.ItemName.Contains(searchText)).ToList();
            itemsDataGridView.AutoGenerateColumns = false;
            itemsDataGridView.DataSource = SortItems(filter);
        }

        #endregion

        #region Public Methods

        public void AddUnit(Unit unit)
        {

            if (itemUnitsDataGridView.Rows.Count > 0)
            {
                if (IsUnitDublicated(unit.Id) == false)
                    itemUnitsDataGridView.Rows.Add(unit.Id, 0, unit.UnitName, 0, null);
            }
            else
            {
                itemUnitsDataGridView.Rows.Add(unit.Id, 0, unit.UnitName, 0, null);
            }
        }

        #endregion

        private void saveButton_Click(object sender, EventArgs e)
        {
            CollectData();
            if (!IsValidData())
            {
                return;
            }

            if (Save())
            {
                ResetForm();
            }
        }

        private void reorderLevelTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ItemsForm_Load(object sender, EventArgs e)
        {
            UpdateExpiryControls();
            LoadStores();
            LoadItems();
            LoadDefaultUnit();
        }

        private void itemsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectItem();
            LoadItemData();
            LoadItemUnits();
        }

        private void addUnitButton_Click(object sender, EventArgs e)
        {
            ChooseUnitToAdd();
        }

        private void newButton_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            ArchiveItem();
            ResetForm();
        }

        private void itemMovementReportButton_Click(object sender, EventArgs e)
        {
            if (_item.Id == 0)
            {
                MessageBox.Show("يجب اختيار صنف أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (ItemMovementReportForm reportForm = new ItemMovementReportForm(_item.Id, _item.ItemName))
            {
                reportForm.ShowDialog(this);
            }
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            Search(searchTextBox.Text);
        }

        private void sortItemsButton_Click(object sender, EventArgs e)
        {
            _isItemNameSortAscending = !_isItemNameSortAscending;
            UpdateSortButtonText();
            Search(searchTextBox.Text);
        }

        private void hasExpiryDateCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExpiryControls();
        }

        private void storesComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadItemQuantities();
            itemsDataGridView.Refresh();
        }
    }
}
