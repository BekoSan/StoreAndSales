namespace StoreAndSalesUI
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dueLabel = new System.Windows.Forms.Label();
            this.cashTitle = new System.Windows.Forms.Label();
            this.cashBox = new System.Windows.Forms.NumericUpDown();
            this.bankTitle = new System.Windows.Forms.Label();
            this.bankBox = new System.Windows.Forms.NumericUpDown();
            this.okButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.cashBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bankBox)).BeginInit();
            this.SuspendLayout();
            // 
            // dueLabel
            // 
            this.dueLabel.Location = new System.Drawing.Point(12, 12);
            this.dueLabel.Name = "dueLabel";
            this.dueLabel.Size = new System.Drawing.Size(296, 27);
            this.dueLabel.TabIndex = 0;
            // 
            // cashTitle
            // 
            this.cashTitle.Location = new System.Drawing.Point(12, 52);
            this.cashTitle.Name = "cashTitle";
            this.cashTitle.Size = new System.Drawing.Size(90, 27);
            this.cashTitle.TabIndex = 1;
            this.cashTitle.Text = "كاش";
            // 
            // cashBox
            // 
            this.cashBox.DecimalPlaces = 2;
            this.cashBox.Location = new System.Drawing.Point(110, 50);
            this.cashBox.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.cashBox.Name = "cashBox";
            this.cashBox.Size = new System.Drawing.Size(190, 30);
            this.cashBox.TabIndex = 2;
            // 
            // bankTitle
            // 
            this.bankTitle.Location = new System.Drawing.Point(12, 88);
            this.bankTitle.Name = "bankTitle";
            this.bankTitle.Size = new System.Drawing.Size(90, 27);
            this.bankTitle.TabIndex = 3;
            this.bankTitle.Text = "بنكك";
            // 
            // bankBox
            // 
            this.bankBox.DecimalPlaces = 2;
            this.bankBox.Location = new System.Drawing.Point(110, 86);
            this.bankBox.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.bankBox.Name = "bankBox";
            this.bankBox.Size = new System.Drawing.Size(190, 30);
            this.bankBox.TabIndex = 4;
            this.bankBox.ValueChanged += new System.EventHandler(this.bankBox_ValueChanged);
            // 
            // okButton
            // 
            this.okButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.okButton.FlatAppearance.BorderSize = 0;
            this.okButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.okButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.okButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.okButton.ForeColor = System.Drawing.Color.White;
            this.okButton.Location = new System.Drawing.Point(110, 125);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(190, 32);
            this.okButton.TabIndex = 5;
            this.okButton.Text = "تأكيد";
            this.okButton.UseVisualStyleBackColor = false;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // PaymentForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(320, 170);
            this.Controls.Add(this.dueLabel);
            this.Controls.Add(this.cashTitle);
            this.Controls.Add(this.cashBox);
            this.Controls.Add(this.bankTitle);
            this.Controls.Add(this.bankBox);
            this.Controls.Add(this.okButton);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "طريقة الدفع";
            ((System.ComponentModel.ISupportInitialize)(this.cashBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bankBox)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label dueLabel;
        private System.Windows.Forms.Label cashTitle;
        private System.Windows.Forms.NumericUpDown cashBox;
        private System.Windows.Forms.Label bankTitle;
        private System.Windows.Forms.NumericUpDown bankBox;
        private System.Windows.Forms.Button okButton;
    }
}
