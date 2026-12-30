namespace CurrencyConverterApp.Controls
{
    partial class ConvertControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Label lblResultValue;
        private System.Windows.Forms.Label lblRateInfo;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblRateInfo = new System.Windows.Forms.Label();
            this.lblResultValue = new System.Windows.Forms.Label();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.btnSwap = new System.Windows.Forms.Button();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new System.Drawing.Point(25, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(142, 23);
            this.lblTitle.Text = "تحويل العملات";

            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblRateInfo);
            this.pnlCard.Controls.Add(this.lblResultValue);
            this.pnlCard.Controls.Add(this.lblResultTitle);
            this.pnlCard.Controls.Add(this.btnAddFavorite);
            this.pnlCard.Controls.Add(this.btnConvert);
            this.pnlCard.Controls.Add(this.cmbTo);
            this.pnlCard.Controls.Add(this.lblTo);
            this.pnlCard.Controls.Add(this.btnSwap);
            this.pnlCard.Controls.Add(this.cmbFrom);
            this.pnlCard.Controls.Add(this.lblFrom);
            this.pnlCard.Controls.Add(this.txtAmount);
            this.pnlCard.Controls.Add(this.lblAmount);
            this.pnlCard.Location = new System.Drawing.Point(65, 70);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(600, 410);

            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblAmount.Location = new System.Drawing.Point(40, 35);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(52, 17);
            this.lblAmount.Text = "المبلغ:";

            this.txtAmount.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtAmount.Location = new System.Drawing.Point(130, 31);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(420, 25);
            this.txtAmount.Text = "100";

            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblFrom.Location = new System.Drawing.Point(40, 88);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(78, 17);
            this.lblFrom.Text = "من عملة:";

            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(130, 85);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(175, 24);

            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnSwap.Location = new System.Drawing.Point(318, 82);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(44, 30);
            this.btnSwap.Text = "⇄";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);

            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblTo.Location = new System.Drawing.Point(375, 88);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(74, 17);
            this.lblTo.Text = "إلى عملة:";

            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(455, 85);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(95, 24);

            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(40, 145);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(330, 40);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);

            this.btnAddFavorite.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnAddFavorite.FlatAppearance.BorderSize = 0;
            this.btnAddFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFavorite.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddFavorite.Location = new System.Drawing.Point(385, 145);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(165, 40);
            this.btnAddFavorite.Text = "☆ إضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);

            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblResultTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblResultTitle.Location = new System.Drawing.Point(40, 220);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(96, 17);
            this.lblResultTitle.Text = "نتيجة التحويل:";

            this.lblResultValue.AutoSize = true;
            this.lblResultValue.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblResultValue.ForeColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.lblResultValue.Location = new System.Drawing.Point(40, 250);
            this.lblResultValue.Name = "lblResultValue";
            this.lblResultValue.Size = new System.Drawing.Size(35, 26);
            this.lblResultValue.Text = "---";

            this.lblRateInfo.AutoSize = true;
            this.lblRateInfo.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.lblRateInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblRateInfo.Location = new System.Drawing.Point(40, 300);
            this.lblRateInfo.Name = "lblRateInfo";
            this.lblRateInfo.Size = new System.Drawing.Size(0, 16);

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.lblTitle);
            this.Name = "ConvertControl";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(734, 560);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

