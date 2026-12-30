using System;
using System.Windows.Forms;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Controls
{
    public partial class RatesControl : UserControl
    {
        private readonly Services.CurrencyManager _currencyManager;

        public RatesControl(Services.CurrencyManager currencyManager)
        {
            InitializeComponent();
            _currencyManager = currencyManager;
            RefreshRatesTable();
        }

        private void RefreshRatesTable()
        {
            dgvRates.Rows.Clear();
            DailyRate latest = _currencyManager.GetLatestRate();

            if (latest == null)
            {
                lblDateValue.Text = "لا توجد بيانات";
                return;
            }

            lblDateValue.Text = latest.Date.ToString("dd-MM-yyyy");

            foreach (var item in latest.Rates)
            {
                string code = item.Key;
                string arabicName = CurrencyCatalog.GetArabicName(code);
                string formattedRate = item.Value.ToString("0.####");

                dgvRates.Rows.Add(arabicName, code, formattedRate);
            }
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر ملفات أسعار العملات (JSON)";
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    int importedCount = 0;
                    foreach (string filePath in ofd.FileNames)
                    {
                        try
                        {
                            _currencyManager.LoadSingleFile(filePath);
                            importedCount++;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"تعذر استيراد الملف:\n{System.IO.Path.GetFileName(filePath)}\n\nالسبب: {ex.Message}",
                                "تنبيه استيراد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                    if (importedCount > 0)
                    {
                        RefreshRatesTable();
                        MessageBox.Show($"تم استيراد {importedCount} ملف بنجاح.", "نجاح الاستيراد",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
