using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesLibrary.Models;
using StoreAndSalesUI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public partial class StoreTransferForm : Form
    {
        private readonly StoreData _storeData = new StoreData();
        private readonly ItemData _itemData = new ItemData();
        private readonly ItemUnitData _itemUnitData = new ItemUnitData();
        private readonly UnitData _unitData = new UnitData();
        private readonly StoreTransferData _transferData = new StoreTransferData();
        private readonly List<Store> _stores = new List<Store>();
        private readonly Dictionary<int, string> _unitNames = new Dictionary<int, string>();

        public StoreTransferForm()
        {
            InitializeComponent();
        }

        private void StoreTransferForm_Load(object sender, EventArgs e)
        {
            LoadStores();
            LoadTransferRows();
        }

        private void LoadStores()
        {
            _stores.Clear();
            _stores.AddRange((_storeData.GetAllStores() ?? new List<Store>()).Where(s => s.Status));
            fromStoreComboBox.DataSource = new List<Store>(_stores);
            fromStoreComboBox.DisplayMember = "StoreName";
            fromStoreComboBox.ValueMember = "Id";
            toStoreComboBox.DataSource = new List<Store>(_stores);
            toStoreComboBox.DisplayMember = "StoreName";
            toStoreComboBox.ValueMember = "Id";

            int defaultStoreId = _storeData.GetDefaultStoreId();
            if (_stores.Any(s => s.Id == defaultStoreId))
            {
                fromStoreComboBox.SelectedValue = defaultStoreId;
                toStoreComboBox.SelectedIndex = _stores.Count > 1 ? 1 : 0;
            }
        }

        private int SelectedStoreId(ComboBox comboBox)
        {
            int storeId;
            return comboBox.SelectedValue != null && int.TryParse(comboBox.SelectedValue.ToString(), out storeId) ? storeId : 0;
        }

        private void LoadTransferRows()
        {
            transferDataGridView.Rows.Clear();
            _unitNames.Clear();
            foreach (Unit unit in _unitData.GetAllUnits() ?? new List<Unit>())
                _unitNames[unit.Id] = unit.UnitName;

            var quantities = new Dictionary<string, int>();
            foreach (ItemUnitValue value in _itemData.GetAllItemQuantities(SelectedStoreId(fromStoreComboBox)) ?? new List<ItemUnitValue>())
                quantities[value.ItemId + ":" + value.UnitId] = value.ItemQuantity;

            foreach (Item item in _itemData.GetAllItems() ?? new List<Item>())
            {
                foreach (ItemUnit itemUnit in _itemUnitData.GetItemUnits(item.Id) ?? new List<ItemUnit>())
                {
                    int available;
                    quantities.TryGetValue(item.Id + ":" + itemUnit.UnitId, out available);
                    int rowIndex = transferDataGridView.Rows.Add(item.Id, itemUnit.UnitId, item.ItemName,
                        _unitNames.ContainsKey(itemUnit.UnitId) ? _unitNames[itemUnit.UnitId] : itemUnit.UnitId.ToString(),
                        available, 0);
                    transferDataGridView.Rows[rowIndex].Cells["quantityColumn"].ReadOnly = available <= 0;
                }
            }

            ApplyItemFilter();
        }

        private void ApplyItemFilter()
        {
            string searchText = (itemSearchTextBox.Text ?? string.Empty).Trim();

            foreach (DataGridViewRow row in transferDataGridView.Rows)
            {
                string itemName = Convert.ToString(row.Cells["itemNameColumn"].Value) ?? string.Empty;
                row.Visible = string.IsNullOrWhiteSpace(searchText)
                    || itemName.IndexOf(searchText, StringComparison.CurrentCultureIgnoreCase) >= 0;
            }
        }

        private void itemSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyItemFilter();
        }

        private void fromStoreComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated) LoadTransferRows();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in transferDataGridView.Rows)
                row.Cells["quantityColumn"].Value = 0;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            int fromStoreId = SelectedStoreId(fromStoreComboBox);
            int toStoreId = SelectedStoreId(toStoreComboBox);
            if (fromStoreId == 0 || toStoreId == 0 || fromStoreId == toStoreId)
            {
                MessageBox.Show("اختر مخزنين مختلفين.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var details = new List<StoreTransferDetail>();
            foreach (DataGridViewRow row in transferDataGridView.Rows)
            {
                int quantity;
                int available;
                if (!int.TryParse(Convert.ToString(row.Cells["quantityColumn"].Value), out quantity) || quantity <= 0)
                    continue;
                int.TryParse(Convert.ToString(row.Cells["availableColumn"].Value), out available);
                if (quantity > available)
                {
                    MessageBox.Show("لا يمكن ترحيل كمية أكبر من الرصيد المتاح للصنف: " + row.Cells["itemNameColumn"].Value, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                details.Add(new StoreTransferDetail
                {
                    ItemId = Convert.ToInt32(row.Cells["itemIdColumn"].Value),
                    UnitId = Convert.ToInt32(row.Cells["unitIdColumn"].Value),
                    Quantity = quantity
                });
            }

            if (details.Count == 0)
            {
                MessageBox.Show("أدخل كمية ترحيل واحدة على الأقل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل تريد حفظ عملية الترحيل؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _transferData.CreateTransfer(new StoreTransfer
                {
                    FromStoreId = fromStoreId,
                    ToStoreId = toStoreId,
                    TransferDate = DateTime.Now,
                    Notes = notesTextBox.Text.Trim(),
                    UserId = LoginDataHelper.UserId,
                    Details = details
                });
                MessageBox.Show("تم ترحيل الأصناف بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                notesTextBox.Clear();
                LoadTransferRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تعذر حفظ الترحيل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
