namespace StoreAndSalesUI
{
    partial class TreasuryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.datePicker = new System.Windows.Forms.DateTimePicker();
            this.cashLabel = new System.Windows.Forms.Label();
            this.bankLabel = new System.Windows.Forms.Label();
            this.debtLabel = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.typeBox = new System.Windows.Forms.ComboBox();
            this.accountBox = new System.Windows.Forms.ComboBox();
            this.amountBox = new System.Windows.Forms.NumericUpDown();
            this.notesBox = new System.Windows.Forms.TextBox();
            this.addButton = new System.Windows.Forms.Button();
            this.countLabel = new System.Windows.Forms.Label();
            this.countBox = new System.Windows.Forms.NumericUpDown();
            this.diffLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.amountBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.countBox)).BeginInit();
            this.SuspendLayout();
            // 
            // datePicker
            // 
            this.datePicker.CustomFormat = "";
            this.datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePicker.Location = new System.Drawing.Point(12, 12);
            this.datePicker.Name = "datePicker";
            this.datePicker.Size = new System.Drawing.Size(200, 30);
            this.datePicker.TabIndex = 0;
            this.datePicker.ValueChanged += new System.EventHandler(this.Reload);
            // 
            // cashLabel
            // 
            this.cashLabel.Location = new System.Drawing.Point(12, 48);
            this.cashLabel.Name = "cashLabel";
            this.cashLabel.Size = new System.Drawing.Size(736, 27);
            this.cashLabel.TabIndex = 1;
            this.cashLabel.Text = "الكاش";
            // 
            // bankLabel
            // 
            this.bankLabel.Location = new System.Drawing.Point(12, 78);
            this.bankLabel.Name = "bankLabel";
            this.bankLabel.Size = new System.Drawing.Size(736, 27);
            this.bankLabel.TabIndex = 2;
            this.bankLabel.Text = "بنكك";
            // 
            // debtLabel
            // 
            this.debtLabel.Location = new System.Drawing.Point(12, 108);
            this.debtLabel.Name = "debtLabel";
            this.debtLabel.Size = new System.Drawing.Size(736, 27);
            this.debtLabel.TabIndex = 3;
            this.debtLabel.Text = "الديون والمرتجع";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToResizeColumns = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grid.ColumnHeadersHeight = 36;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Location = new System.Drawing.Point(12, 140);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid.RowTemplate.Height = 30;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(736, 290);
            this.grid.TabIndex = 4;
            this.grid.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.grid_RowPostPaint);
            // 
            // typeBox
            // 
            this.typeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.typeBox.Items.AddRange(new object[] {
            "منصرف",
            "إيداع / رصيد افتتاحي",
            "سحب"});
            this.typeBox.Location = new System.Drawing.Point(12, 445);
            this.typeBox.Name = "typeBox";
            this.typeBox.Size = new System.Drawing.Size(130, 31);
            this.typeBox.TabIndex = 5;
            // 
            // accountBox
            // 
            this.accountBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.accountBox.Items.AddRange(new object[] {
            "كاش",
            "بنكك"});
            this.accountBox.Location = new System.Drawing.Point(150, 445);
            this.accountBox.Name = "accountBox";
            this.accountBox.Size = new System.Drawing.Size(90, 31);
            this.accountBox.TabIndex = 6;
            // 
            // amountBox
            // 
            this.amountBox.DecimalPlaces = 2;
            this.amountBox.Location = new System.Drawing.Point(248, 445);
            this.amountBox.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.amountBox.Name = "amountBox";
            this.amountBox.Size = new System.Drawing.Size(120, 30);
            this.amountBox.TabIndex = 7;
            this.amountBox.ThousandsSeparator = true;
            // 
            // notesBox
            // 
            this.notesBox.Location = new System.Drawing.Point(376, 445);
            this.notesBox.Name = "notesBox";
            this.notesBox.Size = new System.Drawing.Size(260, 30);
            this.notesBox.TabIndex = 8;
            // 
            // addButton
            // 
            this.addButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.addButton.FlatAppearance.BorderSize = 0;
            this.addButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.addButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.addButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.Location = new System.Drawing.Point(644, 443);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(104, 32);
            this.addButton.TabIndex = 9;
            this.addButton.Text = "حفظ";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // countLabel
            // 
            this.countLabel.Location = new System.Drawing.Point(12, 500);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(210, 27);
            this.countLabel.TabIndex = 10;
            this.countLabel.Text = "الكاش الفعلي بعد العد:";
            // 
            // countBox
            // 
            this.countBox.DecimalPlaces = 2;
            this.countBox.Location = new System.Drawing.Point(230, 498);
            this.countBox.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.countBox.Name = "countBox";
            this.countBox.Size = new System.Drawing.Size(140, 30);
            this.countBox.TabIndex = 11;
            this.countBox.ThousandsSeparator = true;
            this.countBox.ValueChanged += new System.EventHandler(this.countBox_ValueChanged);
            // 
            // diffLabel
            // 
            this.diffLabel.Location = new System.Drawing.Point(385, 500);
            this.diffLabel.Name = "diffLabel";
            this.diffLabel.Size = new System.Drawing.Size(360, 27);
            this.diffLabel.TabIndex = 12;
            // 
            // TreasuryForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.datePicker);
            this.Controls.Add(this.cashLabel);
            this.Controls.Add(this.bankLabel);
            this.Controls.Add(this.debtLabel);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.typeBox);
            this.Controls.Add(this.accountBox);
            this.Controls.Add(this.amountBox);
            this.Controls.Add(this.notesBox);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.countLabel);
            this.Controls.Add(this.countBox);
            this.Controls.Add(this.diffLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TreasuryForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الخزينة اليومية";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.amountBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.countBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DateTimePicker datePicker;
        private System.Windows.Forms.Label cashLabel;
        private System.Windows.Forms.Label bankLabel;
        private System.Windows.Forms.Label debtLabel;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.ComboBox typeBox;
        private System.Windows.Forms.ComboBox accountBox;
        private System.Windows.Forms.NumericUpDown amountBox;
        private System.Windows.Forms.TextBox notesBox;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.NumericUpDown countBox;
        private System.Windows.Forms.Label diffLabel;
    }
}
