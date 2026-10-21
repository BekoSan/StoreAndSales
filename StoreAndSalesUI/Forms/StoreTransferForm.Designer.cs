namespace StoreAndSalesUI.Forms
{
    partial class StoreTransferForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.fromStoreLabel = new System.Windows.Forms.Label();
            this.fromStoreComboBox = new System.Windows.Forms.ComboBox();
            this.toStoreLabel = new System.Windows.Forms.Label();
            this.toStoreComboBox = new System.Windows.Forms.ComboBox();
            this.notesLabel = new System.Windows.Forms.Label();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.itemSearchLabel = new System.Windows.Forms.Label();
            this.itemSearchTextBox = new System.Windows.Forms.TextBox();
            this.transferDataGridView = new System.Windows.Forms.DataGridView();
            this.itemIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.availableColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.actionsPanel = new System.Windows.Forms.Panel();
            this.clearButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transferDataGridView)).BeginInit();
            this.actionsPanel.SuspendLayout();
            this.SuspendLayout();
            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.fromStoreLabel);
            this.headerPanel.Controls.Add(this.fromStoreComboBox);
            this.headerPanel.Controls.Add(this.toStoreLabel);
            this.headerPanel.Controls.Add(this.toStoreComboBox);
            this.headerPanel.Controls.Add(this.notesLabel);
            this.headerPanel.Controls.Add(this.notesTextBox);
            this.headerPanel.Controls.Add(this.itemSearchLabel);
            this.headerPanel.Controls.Add(this.itemSearchTextBox);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(18);
            this.headerPanel.Size = new System.Drawing.Size(1050, 170);
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(425, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(195, 29);
            this.titleLabel.Text = "ترحيل الأصناف";
            // fromStoreLabel
            this.fromStoreLabel.AutoSize = true;
            this.fromStoreLabel.ForeColor = System.Drawing.Color.White;
            this.fromStoreLabel.Location = new System.Drawing.Point(814, 73);
            this.fromStoreLabel.Text = "من المخزن";
            // fromStoreComboBox
            this.fromStoreComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fromStoreComboBox.Location = new System.Drawing.Point(600, 69);
            this.fromStoreComboBox.Name = "fromStoreComboBox";
            this.fromStoreComboBox.Size = new System.Drawing.Size(205, 27);
            this.fromStoreComboBox.SelectedIndexChanged += new System.EventHandler(this.fromStoreComboBox_SelectedIndexChanged);
            // toStoreLabel
            this.toStoreLabel.AutoSize = true;
            this.toStoreLabel.ForeColor = System.Drawing.Color.White;
            this.toStoreLabel.Location = new System.Drawing.Point(535, 73);
            this.toStoreLabel.Text = "إلى";
            // toStoreComboBox
            this.toStoreComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toStoreComboBox.Location = new System.Drawing.Point(315, 69);
            this.toStoreComboBox.Name = "toStoreComboBox";
            this.toStoreComboBox.Size = new System.Drawing.Size(205, 27);
            // notesLabel
            this.notesLabel.AutoSize = true;
            this.notesLabel.ForeColor = System.Drawing.Color.White;
            this.notesLabel.Location = new System.Drawing.Point(245, 73);
            this.notesLabel.Text = "ملاحظات";
            // notesTextBox
            this.notesTextBox.Location = new System.Drawing.Point(18, 69);
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.Size = new System.Drawing.Size(210, 26);
            // itemSearchLabel
            this.itemSearchLabel.AutoSize = true;
            this.itemSearchLabel.ForeColor = System.Drawing.Color.White;
            this.itemSearchLabel.Location = new System.Drawing.Point(920, 122);
            this.itemSearchLabel.Name = "itemSearchLabel";
            this.itemSearchLabel.Size = new System.Drawing.Size(85, 19);
            this.itemSearchLabel.Text = "بحث عن الصنف";
            // itemSearchTextBox
            this.itemSearchTextBox.Location = new System.Drawing.Point(315, 118);
            this.itemSearchTextBox.Name = "itemSearchTextBox";
            this.itemSearchTextBox.Size = new System.Drawing.Size(590, 26);
            this.itemSearchTextBox.TabIndex = 6;
            this.itemSearchTextBox.TextChanged += new System.EventHandler(this.itemSearchTextBox_TextChanged);
            // transferDataGridView
            this.transferDataGridView.AllowUserToAddRows = false;
            this.transferDataGridView.AllowUserToDeleteRows = false;
            this.transferDataGridView.AutoGenerateColumns = false;
            this.transferDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.transferDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.transferDataGridView.ColumnHeadersHeight = 34;
            this.transferDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.itemIdColumn, this.unitIdColumn, this.itemNameColumn, this.unitNameColumn, this.availableColumn, this.quantityColumn });
            this.transferDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.transferDataGridView.Location = new System.Drawing.Point(0, 170);
            this.transferDataGridView.MultiSelect = false;
            this.transferDataGridView.Name = "transferDataGridView";
            this.transferDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.transferDataGridView.RowHeadersVisible = false;
            this.transferDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.transferDataGridView.Size = new System.Drawing.Size(1050, 470);
            // columns
            this.itemIdColumn.DataPropertyName = "ItemId";
            this.itemIdColumn.HeaderText = "ItemId";
            this.itemIdColumn.Name = "itemIdColumn";
            this.itemIdColumn.Visible = false;
            this.unitIdColumn.DataPropertyName = "UnitId";
            this.unitIdColumn.HeaderText = "UnitId";
            this.unitIdColumn.Name = "unitIdColumn";
            this.unitIdColumn.Visible = false;
            this.itemNameColumn.HeaderText = "اسم الصنف";
            this.itemNameColumn.Name = "itemNameColumn";
            this.itemNameColumn.ReadOnly = true;
            this.unitNameColumn.HeaderText = "الوحدة";
            this.unitNameColumn.Name = "unitNameColumn";
            this.unitNameColumn.ReadOnly = true;
            this.availableColumn.HeaderText = "الرصيد المتاح";
            this.availableColumn.Name = "availableColumn";
            this.availableColumn.ReadOnly = true;
            this.quantityColumn.HeaderText = "كمية الترحيل";
            this.quantityColumn.Name = "quantityColumn";
            // actionsPanel
            this.actionsPanel.BackColor = System.Drawing.Color.FromArgb(246, 248, 251);
            this.actionsPanel.Controls.Add(this.clearButton);
            this.actionsPanel.Controls.Add(this.saveButton);
            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.actionsPanel.Location = new System.Drawing.Point(0, 640);
            this.actionsPanel.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
            this.actionsPanel.Size = new System.Drawing.Size(1050, 60);
            // clearButton
            this.clearButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.clearButton.Location = new System.Drawing.Point(18, 10);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(120, 40);
            this.clearButton.Text = "مسح الكميات";
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // saveButton
            this.saveButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.saveButton.Location = new System.Drawing.Point(852, 10);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(180, 40);
            this.saveButton.Text = "حفظ الترحيل";
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // StoreTransferForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 700);
            this.Controls.Add(this.transferDataGridView);
            this.Controls.Add(this.actionsPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "StoreTransferForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ترحيل الأصناف بين المخازن";
            this.Load += new System.EventHandler(this.StoreTransferForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transferDataGridView)).EndInit();
            this.actionsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label fromStoreLabel;
        private System.Windows.Forms.ComboBox fromStoreComboBox;
        private System.Windows.Forms.Label toStoreLabel;
        private System.Windows.Forms.ComboBox toStoreComboBox;
        private System.Windows.Forms.Label notesLabel;
        private System.Windows.Forms.TextBox notesTextBox;
        private System.Windows.Forms.Label itemSearchLabel;
        private System.Windows.Forms.TextBox itemSearchTextBox;
        private System.Windows.Forms.DataGridView transferDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn availableColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
        private System.Windows.Forms.Panel actionsPanel;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button saveButton;
    }
}
