using System;
using System.Windows.Forms;

namespace CurrencyConverterApp.Controls
{
    public partial class FavoritesControl : UserControl
    {
        private readonly Services.CurrencyManager _currencyManager;
        private readonly Action<string, string> _onPairSelected;

        public FavoritesControl(Services.CurrencyManager currencyManager, Action<string, string> onPairSelected)
        {
            InitializeComponent();
            _currencyManager = currencyManager;
            _onPairSelected = onPairSelected;
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();
            var favorites = _currencyManager.GetFavorites();

            foreach (var pair in favorites)
            {
                string from = pair.Item1;
                string to = pair.Item2;
                string rateText = "-";

                try
                {
                    decimal rate = _currencyManager.Convert(1m, from, to);
                    rateText = $"1 {from} = {rate:0.####} {to}";
                }
                catch
                {
                    rateText = "غير متوفر";
                }

                dgvFavorites.Rows.Add(from, to, rateText);
            }
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج عملات من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = dgvFavorites.SelectedRows[0].Cells[0].Value.ToString();
            string to = dgvFavorites.SelectedRows[0].Cells[1].Value.ToString();
            _onPairSelected?.Invoke(from, to);
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                UseSelectedPair();
            }
        }

        private void btnDeletePair_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد الزوج المراد حذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = dgvFavorites.SelectedRows[0].Cells[0].Value.ToString();
            string to = dgvFavorites.SelectedRows[0].Cells[1].Value.ToString();

            _currencyManager.RemoveFavorite(from, to);
            LoadFavorites();
        }
    }
}
