using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Controls;

namespace CurrencyConverterApp
{
    public partial class MainForm : Form
    {
        private readonly Services.CurrencyManager _currencyManager;
        private bool _isSidebarExpanded = true;
        private Button _activeMenuButton;

        public MainForm()
        {
            InitializeComponent();
            _currencyManager = new Services.CurrencyManager();
            LoadInitialRates();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void LoadInitialRates()
        {
            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            _currencyManager.LoadFromFolder(dataFolder);
        }

        private void btnMenuToggle_Click(object sender, EventArgs e)
        {
            if (_isSidebarExpanded)
            {
                pnlSidebar.Width = 54;
                btnMenuToggle.Text = "☰";
                btnRates.Text = "💲";
                btnConvert.Text = "⇄";
                btnFavorites.Text = "☆";
                btnHistory.Text = "📈";
                btnLogout.Text = "🚪";
                _isSidebarExpanded = false;
            }
            else
            {
                pnlSidebar.Width = 210;
                btnMenuToggle.Text = "☰   القائمة";
                btnRates.Text = "💲   أسعار العملات";
                btnConvert.Text = "⇄   تحويل العملات";
                btnFavorites.Text = "☆   المفضلة";
                btnHistory.Text = "📈   التحليل التاريخي";
                btnLogout.Text = "🚪   تسجيل الخروج";
                _isSidebarExpanded = true;
            }
        }

        private void HighlightActiveButton(Button selectedButton)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = Color.FromArgb(44, 62, 80);
            }
            _activeMenuButton = selectedButton;
            _activeMenuButton.BackColor = Color.FromArgb(15, 108, 189);
        }

        public void OpenChildControl(UserControl childControl)
        {
            pnlContent.Controls.Clear();
            childControl.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childControl);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnRates);
            OpenChildControl(new RatesControl(_currencyManager));
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnConvert);
            OpenChildControl(new ConvertControl(_currencyManager));
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnFavorites);
            OpenChildControl(new FavoritesControl(_currencyManager, (from, to) =>
            {
                HighlightActiveButton(btnConvert);
                OpenChildControl(new ConvertControl(_currencyManager, from, to));
            }));
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnHistory);
            OpenChildControl(new HistoryControl(_currencyManager));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _currencyManager.ClearSessionData();
            this.Close();
        }
    }
}
