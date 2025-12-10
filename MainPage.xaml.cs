using MauiApp25.Model;

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp25
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        int _selectedLang = (int)LSettings.langSelect;

        public int SelectedLang
        {
            get => _selectedLang;
            set
            {
                if (_selectedLang == value)
                    return;
                _selectedLang = value;
                LSettings.langSelect = (LangSelect)value;
                OnPropertyChanged();
                SetLang();
            }
        }

        private void SetLang()
        {
            btnTamam.Text = LSettings.lang.GetString("STR_OK");
            lblDilSec.Text = LSettings.lang.GetString("STR_SELECT_LANG");
            lblBilgi.Text = LSettings.lang.GetString("STR_LANG_NOTIFICATION");
        }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            SelectedLang = (int)LSettings.langSelect; // picker'ı senkronize eder
            SetLang();
        }

        private void Picker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is Picker p)
                SelectedLang = p.SelectedIndex;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
