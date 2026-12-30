using System;
using System.Windows.Forms;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Controls
{
    public partial class ConvertControl : UserControl
    {
        private readonly Services.CurrencyManager _currencyManager;

        public ConvertControl(Services.CurrencyManager currencyManager, string preselectedFrom = null, string preselectedTo = null)
        {
            InitializeComponent();
            _currencyManager = currencyManager;
            LoadCurrencies(preselectedFrom, preselectedTo);
        }

        private void LoadCurrencies(string fromCode, string toCode)
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            DailyRate latest = _currencyManager.GetLatestRate();
            if (latest == null) return;

            foreach (string code in latest.Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (!string.IsNullOrEmpty(fromCode) && cmbFrom.Items.Contains(fromCode))
                cmbFrom.SelectedItem = fromCode;
            else if (cmbFrom.Items.Contains("USD"))
                cmbFrom.SelectedItem = "USD";
            else if (cmbFrom.Items.Count > 0)
                cmbFrom.SelectedIndex = 0;

            if (!string.IsNullOrEmpty(toCode) && cmbTo.Items.Contains(toCode))
                cmbTo.SelectedItem = toCode;
            else if (cmbTo.Items.Contains("ILS"))
                cmbTo.SelectedItem = "ILS";
            else if (cmbTo.Items.Count > 1)
                cmbTo.SelectedIndex = 1;
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملتين أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح أكبر من الصفر.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            try
            {
                string from = cmbFrom.SelectedItem.ToString();
                string to = cmbTo.SelectedItem.ToString();

                decimal result = _currencyManager.Convert(amount, from, to);
                decimal unitRate = _currencyManager.Convert(1m, from, to);

                lblResultValue.Text = $"{result:0.####} {to}";
                lblRateInfo.Text = $"1 {from} = {unitRate:0.####} {to}   |   {amount:0.##} {from} = {result:0.####} {to}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (from == to)
            {
                MessageBox.Show("لا يمكن إضافة نفس العملة كزوج مفضل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool added = _currencyManager.AddFavorite(from, to);
            if (added)
            {
                MessageBox.Show($"تمت إضافة الزوج ({from} → {to}) إلى المفضلة.", "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("هذا الزوج موجود بالفعل في قائمة المفضلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
