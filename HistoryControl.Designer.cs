namespace CurrencyConverterApp.Controls
{
    partial class HistoryControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.ComboBox cmbPeriod;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistory;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Label lblChange;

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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.cmbPeriod = new System.Windows.Forms.ComboBox();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.chartHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblMax = new System.Windows.Forms.Label();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblAvg = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.pnlStats.SuspendLayout();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new System.Drawing.Point(25, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(170, 23);
            this.lblTitle.Text = "التحليل التاريخي";

            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrency.Location = new System.Drawing.Point(25, 58);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(61, 17);
            this.lblCurrency.Text = "العملة:";

            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(92, 55);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(120, 24);

            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.Location = new System.Drawing.Point(230, 58);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(55, 17);
            this.lblPeriod.Text = "الفترة:";

            this.cmbPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriod.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbPeriod.FormattingEnabled = true;
            this.cmbPeriod.Items.AddRange(new object[] {
            "آخر 7 أيام",
            "آخر 14 يوم",
            "آخر 30 يوم",
            "كل البيانات"});
            this.cmbPeriod.Location = new System.Drawing.Point(292, 55);
            this.cmbPeriod.Name = "cmbPeriod";
            this.cmbPeriod.Size = new System.Drawing.Size(145, 24);

            this.btnAnalyze.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.btnAnalyze.FlatAppearance.BorderSize = 0;
            this.btnAnalyze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyze.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnalyze.ForeColor = System.Drawing.Color.White;
            this.btnAnalyze.Location = new System.Drawing.Point(455, 52);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(130, 32);
            this.btnAnalyze.Text = "عرض التحليل";
            this.btnAnalyze.UseVisualStyleBackColor = false;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);

            chartArea1.Name = "ChartArea1";
            this.chartHistory.ChartAreas.Add(chartArea1);
            this.chartHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            legend1.Name = "Legend1";
            this.chartHistory.Legends.Add(legend1);
            this.chartHistory.Location = new System.Drawing.Point(25, 95);
            this.chartHistory.Name = "chartHistory";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "سعر الصرف";
            series1.BorderWidth = 3;
            this.chartHistory.Series.Add(series1);
            this.chartHistory.Size = new System.Drawing.Size(685, 345);

            this.pnlStats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStats.BackColor = System.Drawing.Color.White;
            this.pnlStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStats.Controls.Add(this.lblChange);
            this.pnlStats.Controls.Add(this.lblMax);
            this.pnlStats.Controls.Add(this.lblMin);
            this.pnlStats.Controls.Add(this.lblAvg);
            this.pnlStats.Location = new System.Drawing.Point(25, 455);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(685, 80);

            this.lblAvg.AutoSize = true;
            this.lblAvg.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAvg.Location = new System.Drawing.Point(20, 15);
            this.lblAvg.Name = "lblAvg";
            this.lblAvg.Size = new System.Drawing.Size(80, 16);
            this.lblAvg.Text = "المتوسط: -";

            this.lblMin.AutoSize = true;
            this.lblMin.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMin.Location = new System.Drawing.Point(260, 15);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(80, 16);
            this.lblMin.Text = "الأدنى: -";

            this.lblMax.AutoSize = true;
            this.lblMax.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMax.Location = new System.Drawing.Point(20, 46);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(80, 16);
            this.lblMax.Text = "الأعلى: -";

            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblChange.Location = new System.Drawing.Point(260, 46);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(80, 16);
            this.lblChange.Text = "التغير: -";

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.cmbPeriod);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.lblTitle);
            this.Name = "HistoryControl";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(734, 560);
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.pnlStats.ResumeLayout(false);
            this.pnlStats.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

