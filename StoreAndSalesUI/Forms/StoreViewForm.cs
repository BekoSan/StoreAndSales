using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesLibrary.Models;
using StoreAndSalesUI.Helpers;

namespace StoreAndSalesUI.Forms
{
    public partial class StoreViewForm : Form
    {
        public StoreViewForm()
        {
            InitializeComponent();
        }

        #region Private Members

        private readonly ItemData _itemData = new ItemData();
        private readonly StoreData _storeData = new StoreData();
        private List<Item> _items = new List<Item>();
        private readonly UnitData _unitData = new UnitData();
        private List<Unit> _units = new List<Unit>();
        private decimal _totalInventoryValue;
        private bool _isItemNameSortAscending = true;
        private static readonly StringComparer ItemNameComparer = StringComparer.Create(
            CultureInfo.GetCultureInfo("ar-SA"), true);
        private readonly ComboBox _storesComboBox = new ComboBox();

        private void InitializeStoreSelector()
        {
            _storesComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _storesComboBox.Font = new Font("Arial", 10F, FontStyle.Bold);
            _storesComboBox.Width = 220;
            _storesComboBox.Dock = DockStyle.Right;
            _storesComboBox.DataSource = _storeData.GetAllStores() ?? new List<Store>();
            _storesComboBox.ValueMember = "Id";
            _storesComboBox.DisplayMember = "StoreName";
            _storesComboBox.SelectedValue = _storeData.GetDefaultStoreId();
            _storesComboBox.SelectionChangeCommitted += (s, e) => FillGrid();
            headerPanel.Controls.Add(_storesComboBox);
        }

        private int GetSelectedStoreId()
        {
            int storeId;
            return _storesComboBox.SelectedValue != null && int.TryParse(_storesComboBox.SelectedValue.ToString(), out storeId)
                ? storeId : _storeData.GetDefaultStoreId();
        }

        #endregion

        private static string BuildKey(int itemId, int unitId)
        {
            return itemId + ":" + unitId;
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(225, 230, 235);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(47, 84, 120);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(47, 84, 120);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 34;
            grid.RowTemplate.Height = 28;
            grid.RowsDefaultCellStyle.BackColor = Color.White;
            grid.RowsDefaultCellStyle.ForeColor = Color.FromArgb(48, 58, 70);
            grid.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            grid.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(48, 58, 70);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            grid.SuspendLayout();

            try
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.SetValue(grid, true, null);
            }
            catch (Exception) { }
        }

        private void FillGrid()
        {
            SuspendLayout();
            try
            {
                _items = SortItems(_itemData.GetAllItems());
                _units = _unitData.GetAllUnits();

                List<ItemUnitValue> quantityRows = Properties.Settings.Default.IsQuantityFilter
                    ? _itemData.GetAllItemQuantitiesAfterDate(Properties.Settings.Default.FilterDate, GetSelectedStoreId())
                    : _itemData.GetAllItemQuantities(GetSelectedStoreId());

                List<ItemUnitValue> purchasePriceRows = _itemData.GetAllItemLatestPurchasePrices(GetSelectedStoreId());
                List<ItemUnitValue> salePriceRows = _itemData.GetAllItemSalePrices();

                var quantitiesByKey = new Dictionary<string, int>();
                foreach (var v in quantityRows)
                    quantitiesByKey[BuildKey(v.ItemId, v.UnitId)] = v.ItemQuantity;

                var purchasePricesByKey = new Dictionary<string, decimal>();
                foreach (var v in purchasePriceRows)
                    purchasePricesByKey[BuildKey(v.ItemId, v.UnitId)] = v.ItemPrice;

                var salePricesByKey = new Dictionary<string, decimal>();
                foreach (var v in salePriceRows)
                    salePricesByKey[BuildKey(v.ItemId, v.UnitId)] = v.ItemPrice;

                storeViewDataGridView.Rows.Clear();
                storeViewDataGridView.Columns.Clear();

                BuildColumns();
                FillRows(quantitiesByKey, purchasePricesByKey, salePricesByKey);
                UpdateTotalInventoryLabel();
                ApplySearchFilter();
            }
            finally
            {
                storeViewDataGridView.ResumeLayout();
                ResumeLayout();
            }
        }

        // أنواع الأعمدة لكل وحدة
        private enum ColType { Quantity, PurchasePrice, SalePrice, InventoryValue }

        private string ColName(int unitIndex, ColType type)
        {
            return "U" + unitIndex + "_" + type;
        }

        private void BuildColumns()
        {
            // عمود مخفي للـ ItemId
            var idCol = new DataGridViewTextBoxColumn { Name = "itemIdColumn", Visible = false };
            storeViewDataGridView.Columns.Add(idCol);

            // م
            var serialCol = new DataGridViewTextBoxColumn
            {
                Name = "itemSerialColumn",
                HeaderText = "م",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 45
            };
            serialCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            storeViewDataGridView.Columns.Add(serialCol);

            // اسم الصنف
            var nameCol = new DataGridViewTextBoxColumn
            {
                Name = "itemNameColumn",
                HeaderText = "اسم الصنف",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                //Width = 200
            };
            nameCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            storeViewDataGridView.Columns.Add(nameCol);

            // لكل وحدة: 4 أعمدة
            for (int i = 0; i < _units.Count; i++)
            {
                string unitName = _units[i].UnitName;

                AddUnitCol(ColName(i, ColType.Quantity), unitName + "\nكمية", false);
                AddUnitCol(ColName(i, ColType.PurchasePrice), unitName + "\nس.شراء", true);
                AddUnitCol(ColName(i, ColType.SalePrice), unitName + "\nس.بيع", true);
                AddUnitCol(ColName(i, ColType.InventoryValue), unitName + "\nقيمة الجرد", true, Color.FromArgb(230, 245, 255));
            }

            // إجمالي قيمة الجرد
            var totalCol = new DataGridViewTextBoxColumn
            {
                Name = "totalColumn",
                HeaderText = "إجمالي\nقيمة الجرد",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                //Width = 110
            };
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            totalCol.DefaultCellStyle.Format = "N0";
            totalCol.DefaultCellStyle.Font = new Font("Consolas", 9, FontStyle.Bold);
            totalCol.DefaultCellStyle.BackColor = Color.FromArgb(215, 235, 255);
            totalCol.DefaultCellStyle.ForeColor = Color.FromArgb(31, 58, 95);
            storeViewDataGridView.Columns.Add(totalCol);

            storeViewDataGridView.ColumnHeadersHeight = 46;
        }

        private void AddUnitCol(string name, string header, bool isPrice, Color? backColor = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                //Width = isPrice ? 90 : 70
            };
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Font = new Font("Consolas", 9);
            if (isPrice) col.DefaultCellStyle.Format = "N0";
            if (backColor.HasValue) col.DefaultCellStyle.BackColor = backColor.Value;
            storeViewDataGridView.Columns.Add(col);
        }

        private void FillRows(
            Dictionary<string, int> quantities,
            Dictionary<string, decimal> purchasePrices,
            Dictionary<string, decimal> salePrices)
        {
            _totalInventoryValue = 0;

            for (int itemIndex = 0; itemIndex < _items.Count; itemIndex++)
            {
                Item item = _items[itemIndex];
                int rowIndex = storeViewDataGridView.Rows.Add(item.Id, itemIndex + 1, item.ItemName);
                DataGridViewRow row = storeViewDataGridView.Rows[rowIndex];

                decimal rowTotal = 0;

                for (int i = 0; i < _units.Count; i++)
                {
                    string key = BuildKey(item.Id, _units[i].Id);

                    int qty; quantities.TryGetValue(key, out qty);
                    decimal pp; purchasePrices.TryGetValue(key, out pp);
                    decimal sp; salePrices.TryGetValue(key, out sp);
                    decimal val = qty * pp;

                    row.Cells[ColName(i, ColType.Quantity)].Value = qty;
                    row.Cells[ColName(i, ColType.PurchasePrice)].Value = pp;
                    row.Cells[ColName(i, ColType.SalePrice)].Value = sp;
                    row.Cells[ColName(i, ColType.InventoryValue)].Value = val;

                    rowTotal += val;
                }

                row.Cells["totalColumn"].Value = rowTotal;
                _totalInventoryValue += rowTotal;
            }
        }

        private List<Item> SortItems(IEnumerable<Item> source)
        {
            IOrderedEnumerable<Item> orderedItems = (source ?? Enumerable.Empty<Item>())
                .OrderBy(item => item.ItemName ?? string.Empty, ItemNameComparer);

            return _isItemNameSortAscending
                ? orderedItems.ToList()
                : orderedItems.Reverse().ToList();
        }

        private void UpdateSortItemsButtonText()
        {
            sortItemsButton.Text = _isItemNameSortAscending
                ? "ترتيب: أ → ي / A → Z"
                : "ترتيب: ي → أ / Z → A";
        }

        private void UpdateTotalInventoryLabel()
        {
            inventoryTotalLabel.Text = "إجمالي جرد المخزن: " + _totalInventoryValue.ToString("N0");
        }

        private void ApplySearchFilter()
        {
            string searchText = searchTextBox.Text == null ? string.Empty : searchTextBox.Text.Trim();

            if (!storeViewDataGridView.Columns.Contains("itemNameColumn")) return;

            storeViewDataGridView.SuspendLayout();
            try
            {
                storeViewDataGridView.ClearSelection();
                foreach (DataGridViewRow row in storeViewDataGridView.Rows)
                {
                    if (row.IsNewRow) continue;
                    string itemName = Convert.ToString(row.Cells["itemNameColumn"].Value) ?? string.Empty;
                    row.Visible = string.IsNullOrWhiteSpace(searchText)
                        || itemName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            finally
            {
                storeViewDataGridView.ResumeLayout();
            }
        }

        private void ResetStoreQuantity()
        {
            if (MessageBox.Show("هل أنت متأكد من تصفير جميع الكميات في المخزن؟!", "تأكيد تصفير المخزن", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
                return;

            int storeId = GetSelectedStoreId();
            //_storeData.ResetStoreQuantities(storeId);
            FillGrid();
        }

        private void resetQuantityButton_Click(object sender, EventArgs e) => ResetStoreQuantity();
        private void searchTextBox_TextChanged(object sender, EventArgs e) => ApplySearchFilter();

        private void sortItemsButton_Click(object sender, EventArgs e)
        {
            _isItemNameSortAscending = !_isItemNameSortAscending;
            UpdateSortItemsButtonText();
            FillGrid();
        }

        private void StoreViewForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid(storeViewDataGridView);
            InitializeStoreSelector();
            UpdateSortItemsButtonText();
            FillGrid();
        }
    }
}
