using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp.Controls
{
    public partial class HistoryControl : UserControl
    {
        private readonly Services.CurrencyManager _currencyManager;

        public HistoryControl(Services.CurrencyManager currencyManager)
        {
            InitializeComponent();
            _currencyManager = currencyManager;
            LoadCurrencies();
            if (cmbPeriod.Items.Count > 0)
                cmbPeriod.SelectedIndex = 3;
            DrawChart();
        }

        private void LoadCurrencies()
        {
            cmbCurrency.Items.Clear();
            var codes = _currencyManager.GetAvailableCurrencyCodes();
            foreach (string code in codes)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            DrawChart();
        }

        private void DrawChart()
        {
            var series = chartHistory.Series["سعر الصرف"];
            series.Points.Clear();

            if (cmbCurrency.SelectedItem == null) return;
            string code = cmbCurrency.SelectedItem.ToString();

            int? days = null;
            switch (cmbPeriod.SelectedIndex)
            {
                case 0: days = 7; break;
                case 1: days = 14; break;
                case 2: days = 30; break;
                default: days = null; break;
            }

            List<Tuple<DateTime, decimal>> history = _currencyManager.GetHistory(code, days);
            if (history == null || history.Count == 0)
            {
                lblAvg.Text = "المتوسط: لا توجد بيانات";
                lblMin.Text = "الأدنى: -";
                lblMax.Text = "الأعلى: -";
                lblChange.Text = "التغير: -";
                return;
            }

            foreach (var point in history)
            {
                series.Points.AddXY(point.Item1.ToString("dd-MM"), (double)point.Item2);
            }

            decimal avg = history.Average(p => p.Item2);
            decimal min = history.Min(p => p.Item2);
            decimal max = history.Max(p => p.Item2);
            decimal first = history.First().Item2;
            decimal last = history.Last().Item2;

            decimal changeDiff = last - first;
            decimal changePercent = first != 0 ? (changeDiff / first) * 100m : 0m;

            lblAvg.Text = $"المتوسط: {avg:0.####}";
            lblMin.Text = $"الأدنى: {min:0.####}";
            lblMax.Text = $"الأعلى: {max:0.####}";

            string sign = changeDiff >= 0 ? "+" : "";
            lblChange.Text = $"التغير: {sign}{changeDiff:0.####} ({sign}{changePercent:0.##}%)";
            lblChange.ForeColor = changeDiff >= 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);
        }
    }
}
