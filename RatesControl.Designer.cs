namespace CurrencyConverterApp.Controls
{
    partial class RatesControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDateTitle;
        private System.Windows.Forms.Label lblDateValue;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrencyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrencyCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDateTitle = new System.Windows.Forms.Label();
            this.lblDateValue = new System.Windows.Forms.Label();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.colCurrencyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrencyCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new System.Drawing.Point(25, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(222, 23);
            this.lblTitle.Text = "أسعار العملات مقابل USD";

            this.lblDateTitle.AutoSize = true;
            this.lblDateTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblDateTitle.Location = new System.Drawing.Point(25, 65);
            this.lblDateTitle.Name = "lblDateTitle";
            this.lblDateTitle.Size = new System.Drawing.Size(49, 17);
            this.lblDateTitle.Text = "التاريخ:";

            this.lblDateValue.AutoSize = true;
            this.lblDateValue.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblDateValue.Location = new System.Drawing.Point(82, 65);
            this.lblDateValue.Name = "lblDateValue";
            this.lblDateValue.Size = new System.Drawing.Size(85, 17);
            this.lblDateValue.Text = "--/--/----";

            this.btnImportJson.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImportJson.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.btnImportJson.FlatAppearance.BorderSize = 0;
            this.btnImportJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportJson.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnImportJson.ForeColor = System.Drawing.Color.White;
            this.btnImportJson.Location = new System.Drawing.Point(535, 56);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(175, 34);
            this.btnImportJson.Text = "استيراد ملفات JSON";
            this.btnImportJson.UseVisualStyleBackColor = false;
            this.btnImportJson.Click += new System.EventHandler(this.btnImportJson_Click);

            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.White;
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvRates.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            headerStyle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRates.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvRates.ColumnHeadersHeight = 38;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCurrencyName,
            this.colCurrencyCode,
            this.colRate});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            cellStyle.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.dgvRates.DefaultCellStyle = cellStyle;
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.Location = new System.Drawing.Point(25, 105);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowTemplate.Height = 32;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(685, 420);

            this.colCurrencyName.HeaderText = "اسم العملة";
            this.colCurrencyName.Name = "colCurrencyName";
            this.colCurrencyName.ReadOnly = true;

            this.colCurrencyCode.HeaderText = "رمز العملة";
            this.colCurrencyCode.Name = "colCurrencyCode";
            this.colCurrencyCode.ReadOnly = true;

            this.colRate.HeaderText = "سعر الصرف مقابل الدولار";
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.btnImportJson);
            this.Controls.Add(this.lblDateValue);
            this.Controls.Add(this.lblDateTitle);
            this.Controls.Add(this.lblTitle);
            this.Name = "RatesControl";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(734, 560);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

