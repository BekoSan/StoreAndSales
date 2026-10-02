namespace StoreAndSalesUI.Forms
{
    partial class StoreViewForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.storeViewDataGridView = new System.Windows.Forms.DataGridView();
            this.titleLabel = new System.Windows.Forms.Label();
            this.resetQuantityButton = new System.Windows.Forms.Button();
            this.inventoryTotalLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.searchPanel = new System.Windows.Forms.Panel();
            this.sortItemsButton = new System.Windows.Forms.Button();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.searchLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.storeViewDataGridView)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // storeViewDataGridView
            // 
            this.storeViewDataGridView.AllowUserToAddRows = false;
            this.storeViewDataGridView.AllowUserToDeleteRows = false;
            this.storeViewDataGridView.AllowUserToResizeColumns = false;
            this.storeViewDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.storeViewDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.storeViewDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.storeViewDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.storeViewDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(55)))), ((int)(((byte)(82)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(55)))), ((int)(((byte)(82)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.storeViewDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.storeViewDataGridView.ColumnHeadersHeight = 34;
            this.storeViewDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.storeViewDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.storeViewDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.storeViewDataGridView.EnableHeadersVisualStyles = false;
            this.storeViewDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.storeViewDataGridView.Location = new System.Drawing.Point(0, 138);
            this.storeViewDataGridView.MultiSelect = false;
            this.storeViewDataGridView.Name = "storeViewDataGridView";
            this.storeViewDataGridView.ReadOnly = true;
            this.storeViewDataGridView.RowHeadersVisible = false;
            this.storeViewDataGridView.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.storeViewDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.storeViewDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.storeViewDataGridView.Size = new System.Drawing.Size(1180, 642);
            this.storeViewDataGridView.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(24, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(1132, 62);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "استعراض المخزن";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // resetQuantityButton
            // 
            this.resetQuantityButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(84)))), ((int)(((byte)(75)))));
            this.resetQuantityButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.resetQuantityButton.FlatAppearance.BorderSize = 0;
            this.resetQuantityButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(57)))), ((int)(((byte)(51)))));
            this.resetQuantityButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.resetQuantityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.resetQuantityButton.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resetQuantityButton.ForeColor = System.Drawing.Color.White;
            this.resetQuantityButton.Location = new System.Drawing.Point(958, 12);
            this.resetQuantityButton.Margin = new System.Windows.Forms.Padding(0);
            this.resetQuantityButton.Name = "resetQuantityButton";
            this.resetQuantityButton.Size = new System.Drawing.Size(198, 62);
            this.resetQuantityButton.TabIndex = 2;
            this.resetQuantityButton.Text = "تصفير كميات المخزن";
            this.resetQuantityButton.UseVisualStyleBackColor = false;
            this.resetQuantityButton.Click += new System.EventHandler(this.resetQuantityButton_Click);
            // 
            // inventoryTotalLabel
            // 
            this.inventoryTotalLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(79)))), ((int)(((byte)(122)))));
            this.inventoryTotalLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inventoryTotalLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.inventoryTotalLabel.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventoryTotalLabel.ForeColor = System.Drawing.Color.White;
            this.inventoryTotalLabel.Location = new System.Drawing.Point(24, 12);
            this.inventoryTotalLabel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.inventoryTotalLabel.Name = "inventoryTotalLabel";
            this.inventoryTotalLabel.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.inventoryTotalLabel.Size = new System.Drawing.Size(302, 62);
            this.inventoryTotalLabel.TabIndex = 1;
            this.inventoryTotalLabel.Text = "إجمالي جرد المخزن: 0";
            this.inventoryTotalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.headerPanel.Controls.Add(this.resetQuantityButton);
            this.headerPanel.Controls.Add(this.inventoryTotalLabel);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.headerPanel.Size = new System.Drawing.Size(1180, 86);
            this.headerPanel.TabIndex = 0;
            // 
            // searchPanel
            // 
            this.searchPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.searchPanel.Controls.Add(this.sortItemsButton);
            this.searchPanel.Controls.Add(this.searchTextBox);
            this.searchPanel.Controls.Add(this.searchLabel);
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchPanel.Location = new System.Drawing.Point(0, 86);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Padding = new System.Windows.Forms.Padding(24, 10, 24, 8);
            this.searchPanel.Size = new System.Drawing.Size(1180, 52);
            this.searchPanel.TabIndex = 1;
            // 
            // sortItemsButton
            // 
            this.sortItemsButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.sortItemsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sortItemsButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sortItemsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.sortItemsButton.Location = new System.Drawing.Point(24, 10);
            this.sortItemsButton.Name = "sortItemsButton";
            this.sortItemsButton.Size = new System.Drawing.Size(160, 34);
            this.sortItemsButton.TabIndex = 2;
            this.sortItemsButton.Text = "ترتيب";
            this.sortItemsButton.UseVisualStyleBackColor = true;
            this.sortItemsButton.Click += new System.EventHandler(this.sortItemsButton_Click);
            // 
            // searchTextBox
            // 
            this.searchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchTextBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.searchTextBox.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchTextBox.Location = new System.Drawing.Point(223, 10);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(803, 27);
            this.searchTextBox.TabIndex = 1;
            this.searchTextBox.TextChanged += new System.EventHandler(this.searchTextBox_TextChanged);
            // 
            // searchLabel
            // 
            this.searchLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.searchLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.searchLabel.Location = new System.Drawing.Point(1026, 10);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(130, 34);
            this.searchLabel.TabIndex = 0;
            this.searchLabel.Text = "بحث في الأصناف";
            this.searchLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // StoreViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.storeViewDataGridView);
            this.Controls.Add(this.searchPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "StoreViewForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "استعراض المخزن";
            this.Load += new System.EventHandler(this.StoreViewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.storeViewDataGridView)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView storeViewDataGridView;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button resetQuantityButton;
        private System.Windows.Forms.Label inventoryTotalLabel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Button sortItemsButton;
    }
}
