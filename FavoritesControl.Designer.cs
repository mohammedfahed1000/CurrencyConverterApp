namespace CurrencyConverterApp.Controls
{
    partial class FavoritesControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.Button btnUsePair;
        private System.Windows.Forms.Button btnDeletePair;
        private System.Windows.Forms.Label lblHint;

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
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUsePair = new System.Windows.Forms.Button();
            this.btnDeletePair = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new System.Drawing.Point(25, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(173, 23);
            this.lblTitle.Text = "الأزواج المفضلة";

            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(25, 55);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(293, 16);
            this.lblHint.Text = "ملاحظة: انقر نقراً مزدوجاً على أي زوج للانتقال إلى شاشة التحويل";

            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToResizeRows = false;
            this.dgvFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            this.dgvFavorites.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvFavorites.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            headerStyle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFavorites.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvFavorites.ColumnHeadersHeight = 38;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo,
            this.colRate});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            cellStyle.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.dgvFavorites.DefaultCellStyle = cellStyle;
            this.dgvFavorites.EnableHeadersVisualStyles = false;
            this.dgvFavorites.Location = new System.Drawing.Point(25, 85);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowTemplate.Height = 32;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(685, 385);
            this.dgvFavorites.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);

            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;

            this.colTo.HeaderText = "إلى عملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;

            this.colRate.HeaderText = "سعر التحويل الحالي";
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;

            this.btnUsePair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUsePair.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.btnUsePair.FlatAppearance.BorderSize = 0;
            this.btnUsePair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsePair.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnUsePair.ForeColor = System.Drawing.Color.White;
            this.btnUsePair.Location = new System.Drawing.Point(25, 490);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new System.Drawing.Size(175, 38);
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.UseVisualStyleBackColor = false;
            this.btnUsePair.Click += new System.EventHandler(this.btnUsePair_Click);

            this.btnDeletePair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeletePair.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDeletePair.FlatAppearance.BorderSize = 0;
            this.btnDeletePair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePair.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeletePair.ForeColor = System.Drawing.Color.White;
            this.btnDeletePair.Location = new System.Drawing.Point(215, 490);
            this.btnDeletePair.Name = "btnDeletePair";
            this.btnDeletePair.Size = new System.Drawing.Size(155, 38);
            this.btnDeletePair.Text = "حذف من المفضلة";
            this.btnDeletePair.UseVisualStyleBackColor = false;
            this.btnDeletePair.Click += new System.EventHandler(this.btnDeletePair_Click);

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.btnDeletePair);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblTitle);
            this.Name = "FavoritesControl";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(734, 560);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

