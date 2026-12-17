using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesLibrary.Models;
using StoreAndSalesUI.Helpers;
using StoreAndSalesUI.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public partial class SalesForm : Form, IItemRequester, IUnitRequester, ISaleRequester
    {
        public SalesForm()
        {
            InitializeComponent();
            EnableGridDoubleBuffering(saleDetailsDataGridView);
            _chooseSaleForm = new ChooseSaleForm(this);

        }


        #region Private Members

        private CustomerData _customerData = new CustomerData();
        private List<Customer> _customers = new List<Customer>();
        private StoreData _storeData = new StoreData();
        private List<Store> _stores = new List<Store>();
        private SaleData _saleData = new SaleData(UsefulMethods.ConnectionStringName());
        private Sale _sale = new Sale();
        private SaleDetailData _saleDetailData = new SaleDetailData();
        private UnitData _unitData = new UnitData();
        private ItemUnitData _itemUnitData = new ItemUnitData();
        private ItemData _itemData = new ItemData();
        private decimal _totalCost = 0;
        private decimal _disscount = 0;
        private bool isEdit = false;
        private bool isSalePreview = false;
        private VoucherData _voucherData = new VoucherData();
        private Voucher _voucher = new Voucher();
        private ChooseSaleForm _chooseSaleForm;
        private ChooseItemForm _chooseItemForm;
        private readonly Dictionary<int, string> _itemNameCache = new Dictionary<int, string>();
        private readonly Dictionary<int, string> _unitNameCache = new Dictionary<int, string>();
        private UserLogData _userLogData = new UserLogData();

        #endregion

        #region Private Methods

        private void LoadCustomers()
        {
            _customers = _customerData.GetAllCustomers();
            customersComboBox.DataSource = _customers;
            customersComboBox.ValueMember = "Id";
            customersComboBox.DisplayMember = "CustomerName";
            customersComboBox.SelectedIndex = -1;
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

        private void CollectData()
        {
            _sale.CustomerId = (customersComboBox.SelectedValue == null) ? 0 : customersComboBox.SelectedValue.ToString().ParseToInt();
            _sale.StoreId = GetSelectedStoreId();
            _sale.Total = (_disscount == 0 ? _totalCost : _totalCost - _disscount); //totalTextBox.Text.ParseToDecimal();
            _sale.Disscount = _disscount;
            _sale.Notes = notesTextBox.Text;
            _sale.PaymentType = paymentTypeCheckBox.Checked;
            _sale.IsDisscount = isDisscountCheckBox.Checked;
            _sale.Status = (disscountTextBox.Text.ParseToDecimal() != 0
               && !isDisscountCheckBox.Checked ? false : true); ;
            _sale.UserId = LoginDataHelper.UserId;

            CollectSaleDetails();
        }

        private void CollectSaleDetails()
        {
            _sale.SaleDetails.Clear();

            foreach (DataGridViewRow row in saleDetailsDataGridView.Rows)
            {
                _sale.SaleDetails.Add(new SaleDetail
                {
                    ItemId = row.Cells[0].Value.ToString().ParseToInt(),
                    Quantity = row.Cells[3].Value.ToString().ParseToInt(),
                    Price = row.Cells[4].Value.ToString().ParseToDecimal(),
                    UnitId = row.Cells[5].Value.ToString().ParseToInt()
                });
            }
        }

        private void AddItemToSale()
        {
            // إنشاء الشاشة مرة واحدة فقط؛ إعادة إنشائها كانت تعيد استدعاء GetAllItems في كل مرة.
            if (_chooseItemForm == null || _chooseItemForm.IsDisposed)
            {
                _chooseItemForm = new ChooseItemForm(this, GetSelectedStoreId())
                {
                    TopLevel = false,
                    ControlBox = false,
                    Dock = DockStyle.Fill,
                    FormBorderStyle = FormBorderStyle.None
                };

                panel1.Controls.Add(_chooseItemForm);
                _chooseItemForm.Show();
            }
            else
            {
                _chooseItemForm.Visible = true;
                _chooseItemForm.BringToFront();
            }
            CalculateTotalCost();
            PreviewTotalCost(_totalCost);
        }

        private void ChangeUnit()
        {
            if (_sale.Id != 0) return;
            new ChooseUnitForm(this).ShowDialog();
        }

        private void CalculateTotalCost()
        {
            _totalCost = 0;

            foreach (DataGridViewRow row in saleDetailsDataGridView.Rows)
            {
                int quantity = row.Cells[3].Value.ToString().ParseToInt();
                decimal price = row.Cells[4].Value.ToString().ParseToDecimal();

                _totalCost += (quantity * price);
            }
        }

        private void UpdateLineTotal(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow)
            {
                return;
            }

            int quantity = Convert.ToString(row.Cells[3].Value).ParseToInt();
            decimal price = Convert.ToString(row.Cells[4].Value).ParseToDecimal();
            row.Cells["lineTotalColumn"].Value = quantity * price;
        }

        private void UpdateAllLineTotals()
        {
            foreach (DataGridViewRow row in saleDetailsDataGridView.Rows)
            {
                UpdateLineTotal(row);
            }
        }

        private void PreviewTotalCost(decimal totalCost)
        {
            totalTextBox.Text = totalCost.ToString("#,0");
        }

        private void UpdateUnpaidFlag(bool isUnpaid)
        {
            unpaidFlagLabel.Visible = isUnpaid;
            unpaidFlagLabel.Text = isUnpaid ? "غير خالصة - عليها متبقي" : string.Empty;
        }

        private void CalculateDisscount()
        {
            decimal totalAfterDisscount;

            _disscount = disscountTextBox.Text.ParseToDecimal();
            totalAfterDisscount = _totalCost - _disscount;
            if (_totalCost == 0) return;
            PreviewTotalCost(totalAfterDisscount);
        }

        private void LoadNextSaleId()
        {
            if (isSalePreview) return;
            saleIdTextBox.Text = (_saleData.GetLastSaleId() + 1).ToString();
        }

        private void ClearForm()
        {
            saleDetailsDataGridView.Rows.Clear();
            unpaidFlagLabel.Visible = false;

            customersComboBox.SelectedIndex = -1;
            notesTextBox.Clear();
            isDisscountCheckBox.Checked = false;
            paymentTypeCheckBox.Checked = false;
            isSalePreview = false;
        }

        private void ResetForm()
        {
            ClearForm();
            LoadNextSaleId();
            _totalCost = 0;
            _sale = new Sale();
            PreviewTotalCost(0);
            disscountTextBox.Text = "0";
            EnableDissableEditing(true);
        }

        private bool IsValidQuantity()
        {
            bool output = true;

            foreach (DataGridViewRow row in saleDetailsDataGridView.Rows)
            {
                if (row.Cells[3].Value.Equals("0") || row.Cells[3].Value.ToString().Trim().Equals(""))
                {
                    output = false;
                    break;
                }
            }

            return output;
        }

        private bool IsValidData()
        {
            bool output = true;

            if (_sale.CustomerId == 0)
            {
                MessageBox.Show("يجب إختيار العمــيل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
            }
            else if (_sale.SaleDetails.Count == 0)
            {
                MessageBox.Show("يجب إضافة صنف واحد على الأقل في الفاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
            }
            else if (IsValidQuantity() == false)
            {
                MessageBox.Show("يجب إدخال جميع الكميات  بصورة صحيحة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                output = false;
            }
            else if (!IsCustomerDebtWithinLimit(true))
            {
                output = false;
            }

            return output;
        }

        private Customer GetSelectedCustomer()
        {
            int customerId = customersComboBox.SelectedValue == null ? 0 : customersComboBox.SelectedValue.ToString().ParseToInt();
            return _customers.FirstOrDefault(customer => customer.Id == customerId);
        }

        private bool IsCustomerDebtWithinLimit(bool showMessage)
        {
            if (isDisscountCheckBox.Checked)
            {
                return true;
            }

            Customer customer = GetSelectedCustomer();
            if (customer == null || customer.CreditLimit <= 0)
            {
                return true;
            }

            decimal currentBalance = customer.Balance;
            decimal additionalDebt = Math.Max(0, _disscount);
            decimal projectedBalance = currentBalance + additionalDebt;

            if (currentBalance >= customer.CreditLimit || projectedBalance > customer.CreditLimit)
            {
                if (showMessage)
                {
                    decimal availableCredit = Math.Max(0, customer.CreditLimit - currentBalance);
                    MessageBox.Show(
                        $"لا يمكن تسجيل دين جديد للعميل {customer.CustomerName}.\n" +
                        $"الرصيد الحالي: {currentBalance:#,0}\n" +
                        $"حد الدين: {customer.CreditLimit:#,0}\n" +
                        $"المتاح للدين: {availableCredit:#,0}",
                        "تجاوز حد الدين",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return false;
            }

            return true;
        }

        private bool ConfirmSaleBelowLatestPurchasePrice()
        {
            var latestPurchasePrices = new Dictionary<string, decimal>();
            var warnings = new List<string>();

            foreach (DataGridViewRow row in saleDetailsDataGridView.Rows)
            {
                if (row == null || row.IsNewRow)
                {
                    continue;
                }

                int itemId = row.Cells[0].Value.ToString().ParseToInt();
                int unitId = row.Cells[5].Value.ToString().ParseToInt();
                decimal salePrice = row.Cells[4].Value.ToString().ParseToDecimal();
                string priceKey = itemId + ":" + unitId;

                decimal latestPurchasePrice;
                if (!latestPurchasePrices.TryGetValue(priceKey, out latestPurchasePrice))
                {
                    latestPurchasePrice = _itemData.GetItemLatestPurchasePrice(itemId, unitId, GetSelectedStoreId());
                    latestPurchasePrices[priceKey] = latestPurchasePrice;
                }

                // لا يوجد تنبيه إن لم يكن للصنف والوحدة سعر شراء مسجل بعد.
                if (latestPurchasePrice <= 0 || salePrice >= latestPurchasePrice)
                {
                    continue;
                }

                string itemName = Convert.ToString(row.Cells[1].Value);
                if (string.IsNullOrWhiteSpace(itemName))
                {
                    itemName = "الصنف رقم " + itemId;
                }

                string unitName = Convert.ToString(row.Cells[2].Value);
                if (string.IsNullOrWhiteSpace(unitName))
                {
                    unitName = "الوحدة رقم " + unitId;
                }

                warnings.Add(string.Format(
                    "• {0} ({1}): سعر البيع {2:#,0.##} أقل من آخر سعر شراء {3:#,0.##}",
                    itemName,
                    unitName,
                    salePrice,
                    latestPurchasePrice));
            }

            if (warnings.Count == 0)
            {
                return true;
            }

            string message = "تنبيه: توجد أصناف سيباع بعضها بأقل من رأس المال.\n\n"
                + string.Join("\n", warnings)
                + "\n\nرأس المال المستخدم هو آخر سعر شراء مسجل للصنف والوحدة نفسها."
                + "\nهل تريد متابعة حفظ الفاتورة؟";

            return MessageBox.Show(
                message,
                "تنبيه البيع أقل من رأس المال",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void Save()
        {
            try
            {
                if (_saleData.CreateSale(_sale))
                {
                    SaveSaleVoucher(_sale.Id);
                    PaymentForm.Record("بيع", _sale.Id, _sale.Total - _sale.Disscount, 1);
                    _userLogData.AddLog(LoginDataHelper.UserId, $"عملية بيع أصناف للعميل {customersComboBox.Text}");
                    MessageBox.Show("تمت الإضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("لم يتم حفظ الفاتورة، يرجى المحاولة مرة أخرى", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UsefulMethods.LogException(ex);
            }
        }

        private void EnableDissableEditing(bool isEnabled)
        {
            saveButton.Enabled = isEnabled;
            addItemButton.Enabled = isEnabled;
            saleDetailsDataGridView.ReadOnly = !isEnabled;
            saleDetailsDataGridView.Columns["colDelete"].Visible = isEnabled;
            disscountTextBox.Enabled = isEnabled;
            customersComboBox.Enabled = isEnabled;
            notesTextBox.Enabled = isEnabled;
            isDisscountCheckBox.Enabled = isEnabled;
            paymentTypeCheckBox.Enabled = isEnabled;
            printButton.Enabled = !isEnabled;
            returnButton.Enabled = !isEnabled;
        }

        private static void EnableGridDoubleBuffering(DataGridView grid)
        {
            try
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(grid, true, null);
            }
            catch (Exception)
            {
                // Double buffering is an optional UI optimization.
            }
        }

        private void LoadItemNameAndUnitFromRow(DataGridViewRow dgvRow)

        {
            if (dgvRow == null || dgvRow.IsNewRow)
            {
                return;
            }

            // RowPostPaint يستدعى عدة مرات؛ لا تعِد الاتصال بقاعدة البيانات إذا كانت القيم محمّلة.
            bool hasItemName = !string.IsNullOrWhiteSpace(Convert.ToString(dgvRow.Cells[1].Value));
            bool hasUnitName = !string.IsNullOrWhiteSpace(Convert.ToString(dgvRow.Cells[2].Value));
            if (hasItemName && hasUnitName)
            {
                return;
            }

            int itemId = dgvRow.Cells[0].Value.ToString().ParseToInt();
            int unitId = dgvRow.Cells[5].Value.ToString().ParseToInt();

            if (!_itemNameCache.TryGetValue(itemId, out string itemName))
            {
                itemName = _itemData.GetItem(itemId).ItemName;
                _itemNameCache[itemId] = itemName;
            }

            if (!_unitNameCache.TryGetValue(unitId, out string unitName))
            {
                unitName = _unitData.GetUnitById(unitId).UnitName;
                _unitNameCache[unitId] = unitName;
            }

            dgvRow.Cells[1].Value = itemName;
            dgvRow.Cells[2].Value = unitName;
        }

        private void FindSaleToPreview()
        {
            _chooseSaleForm.ShowDialog();
        }

        private bool isQuantityAvailable(int itemId, int unitId, int quantityToTake)
        {
            bool output = true;

            int itemQuantity =
                Properties.Settings.Default.IsQuantityFilter ?
               _itemData.GetItemQuantityFilter(itemId, unitId, Properties.Settings.Default.FilterDate, GetSelectedStoreId()) : _itemData.GetItemQuantity(itemId, unitId, GetSelectedStoreId());

            if (quantityToTake > itemQuantity)
            {
                output = false;
            }

            return output;
        }

        private bool IsItemAdded(int itemId)
        {
            bool output = false;

            foreach (DataGridViewRow dgvRow in saleDetailsDataGridView.Rows)
            {
                if (dgvRow.Cells[0].Value.ToString().ParseToInt() == itemId)
                {
                    output = true;
                    break;
                }
            }

            return output;
        }

        private void DeleteRow(int rowIndex)
        {
            if (MessageBox.Show("سيتم حذف الصنف من الفاتورة ، تأكيد؟",
                "حذف الصنف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.No) return;

            saleDetailsDataGridView.Rows.RemoveAt(rowIndex);
        }

        private void UpdateCustomerBalance()
        {
            if (customersComboBox.SelectedIndex == -1) return;

            if (isDisscountCheckBox.Checked == false)
            {
                int customerId = customersComboBox.SelectedValue.ToString().ParseToInt();
                decimal currentBalance = _customers.Find(c => c.Id == customerId).Balance;
                _customerData.UpdateBalance(customerId, (currentBalance + _disscount));
            }
        }


        private void ViewSaleReport()
        {
            ShowReportForm reportViewerForm = new ShowReportForm();
            reportViewerForm.GetSaleId(_sale.Id);
            reportViewerForm.ShowDialog();
        }

        private void SaveSaleVoucher(int saleId)
        {
            if (customersComboBox.SelectedIndex == -1) return;

            if (!isDisscountCheckBox.Checked && disscountTextBox.Text.ParseToDecimal() != 0)
            {
                int customerId = customersComboBox.SelectedValue.ToString().ParseToInt();
                decimal currentBalance = _customers.Find(c => c.Id == customerId).Balance;
                decimal newBalance = currentBalance + disscountTextBox.Text.ParseToDecimal();

                _voucher = new Voucher
                {
                    VoucherType = "R",
                    Amount = disscountTextBox.Text.ParseToDecimal(),
                    SaleId = saleId,
                    CustomerId = customerId,
                    Notes = $"المتبقي من الفاتورة رقم {saleId}",
                };

                _voucherData.CreateSaleVoucher(_voucher);
                _customerData.UpdateBalance(customerId, newBalance);
            }
        }

        #endregion

        public void AddItem(Item item)
        {
            if (item == null || IsItemAdded(item.Id) || isSalePreview)

            {
                return;
            }

            if (!IsCustomerDebtWithinLimit(true))
            {
                return;
            }

            int defaultUnitId = UsefulMethods.GetDefaultUnitId();

            List<ItemUnit> itemUnits = _itemUnitData.GetItemUnits(item.Id);
            ItemUnit defaultItemUnit = itemUnits.FirstOrDefault(itemUnit => itemUnit.UnitId == defaultUnitId);

            if (defaultItemUnit == null)
            {
                string defaultUnitName = _unitData.GetUnitById(defaultUnitId).UnitName;
                MessageBox.Show($"الوحدة {defaultUnitName} لا تنتمي لهذا الصـنف", "وحدة الصنف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_unitNameCache.TryGetValue(defaultUnitId, out string defaultUnitNameFromCache))
            {
                defaultUnitNameFromCache = _unitData.GetUnitById(defaultUnitId).UnitName;
                _unitNameCache[defaultUnitId] = defaultUnitNameFromCache;
            }

            int rowIndex = saleDetailsDataGridView.Rows.Add(
                item.Id,
                item.ItemName,
                defaultUnitNameFromCache,
                1,
                defaultItemUnit.UnitPrice,
                defaultUnitId);
            UpdateLineTotal(saleDetailsDataGridView.Rows[rowIndex]);

            if (!isQuantityAvailable(item.Id, defaultUnitId, 1))
            {
                MessageBox.Show($"لا تتوفر كمية كافية من الوحدة {defaultUnitNameFromCache} قم بتغيير الوحدة!!!", "الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                saleDetailsDataGridView.Rows.RemoveAt(rowIndex);
                CalculateTotalCost();
                PreviewTotalCost(_totalCost);
            }
        }

        public void AddUnit(Unit unit)
        {
            DataGridViewRow currentRow = saleDetailsDataGridView.CurrentRow;
            int itemId = currentRow.Cells[0].Value.ToString().ParseToInt();
            List<ItemUnit> itemUnits = _itemUnitData.GetItemUnits(itemId).Where(itemUnit => itemUnit.UnitId == unit.Id).ToList();

            if (itemUnits.Count == 0)
            {
                MessageBox.Show($"الوحدة {unit.UnitName} لا تنتمي لهذا الصـنف", "وحدة الصنف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!isQuantityAvailable(itemId, unit.Id, 1))
            {
                MessageBox.Show($"لا تتوفر كمية كافية من الوحدة {unit.UnitName} قم بتغيير الوحدة!!!", "الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            currentRow.Cells[2].Value = unit.UnitName;
            currentRow.Cells[5].Value = unit.Id;
            currentRow.Cells[4].Value = itemUnits.First().UnitPrice;
            UpdateLineTotal(currentRow);
        }

        public void PreviewSale(Sale sale)
        {
            isSalePreview = true;

            _sale.Id = sale.Id;
            saleIdTextBox.Text = sale.Id.ToString();
            customersComboBox.SelectedValue = sale.CustomerId;
            storesComboBox.SelectedValue = sale.StoreId;
            totalTextBox.Text = sale.Total.ToString("#,0");
            disscountTextBox.Text = sale.Disscount.ToString("#,0");
            notesTextBox.Text = sale.Notes;
            isDisscountCheckBox.Checked = sale.IsDisscount;
            paymentTypeCheckBox.Checked = sale.PaymentType;
            UpdateUnpaidFlag(!sale.Status);

            sale.SaleDetails = _saleDetailData.GetSaleDetails(sale.Id);

            saleDetailsDataGridView.Rows.Clear();

            sale.SaleDetails.ForEach(saleDetail =>
            {
                saleDetailsDataGridView.Rows.Add(saleDetail.ItemId, "", "", saleDetail.Quantity, saleDetail.Price, saleDetail.UnitId);
            });
            UpdateAllLineTotals();

            saleDetailsDataGridView.ClearSelection();

            EnableDissableEditing(false);
        }

        private void addItemButton_Click(object sender, EventArgs e)
        {
            AddItemToSale();
        }

        private void saleDetailsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (e.ColumnIndex)
            {
                case 2:
                    ChangeUnit();
                    break;
                case 7:
                    DeleteRow(e.RowIndex);
                    CalculateTotalCost();
                    PreviewTotalCost(_totalCost);
                    break;
            }
        }

        private void saleDetailsDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            string unitName = saleDetailsDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();
            int itemId = saleDetailsDataGridView.Rows[e.RowIndex].Cells[0].Value.ToString().ParseToInt();
            int unitId = saleDetailsDataGridView.Rows[e.RowIndex].Cells[5].Value.ToString().ParseToInt();
            int quantity = saleDetailsDataGridView.Rows[e.RowIndex].Cells[3].Value.ToString().ParseToInt();

            if (e.ColumnIndex == 4 || e.ColumnIndex == 3)
            {
                UpdateLineTotal(saleDetailsDataGridView.Rows[e.RowIndex]);
                if (_sale.Id == 0)
                {
                    isEdit = true;
                    if (!isQuantityAvailable(itemId, unitId, quantity))
                    {
                        MessageBox.Show($"لا تتوفر كمية كافية من الوحدة {unitName} قم بتغيير الوحدة!!!", "الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    isEdit = false;
                }
            }
            UpdateAllLineTotals();
            CalculateTotalCost();
            PreviewTotalCost(_totalCost);
        }

        private void disscountTextBox_TextChanged(object sender, EventArgs e)
        {
            CalculateDisscount();
        }

        private void newButton_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            CollectData();
            if (!IsValidData())
            {
                return;
            }

            if (!ConfirmSaleBelowLatestPurchasePrice())
            {
                return;
            }

            Save();
            ResetForm();
        }

        private void saleDetailsDataGridView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            LoadItemNameAndUnitFromRow(saleDetailsDataGridView.Rows[e.RowIndex]);
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            FindSaleToPreview();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            UpdateUnpaidFlag(false);
            LoadStores();
            LoadCustomers();

            LoadNextSaleId();
            AddItemToSale();
        }

        private void saleDetailsDataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //if (!isQuantityAvailable(saleDetailsDataGridView.Rows[e.RowIndex]))
            //{
            //    saleDetailsDataGridView.Rows.Remove(saleDetailsDataGridView.Rows[e.RowIndex]);
            //    return;
            //}
        }

        private void printButton_Click(object sender, EventArgs e)
        {
            ViewSaleReport();
        }

        private void returnButton_Click(object sender, EventArgs e)
        {

            new SaleReturnForm(_sale.Id, customersComboBox.SelectedValue.ToString().ParseToInt(),
            customersComboBox.Text, LoginDataHelper.UserId, storesComboBox.SelectedValue.ToString().ParseToInt(), _sale.Status).ShowDialog();

        }

        private void storesComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            _chooseItemForm.Dispose();
            AddItemToSale();
        }
    }
}
