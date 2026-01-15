using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using Swizzl_POS.Utils;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Window for editing application settings such as API endpoint, locale, theme and printers.
    /// Persists changes to the `Settings` store and triggers restart-required actions when needed.
    /// </summary>
    public partial class SettingsView : MetroWindow
    {

        MetroWindow ParentWindow { get; set; }

        SettingsViewModel settingsViewModel;

        /// <summary>
        /// Default constructor that initializes with default settings.
        /// </summary>
        public SettingsView() : this(null) { }

        /// <summary>
        /// Initializes the settings window optionally using values from an existing view model.
        /// </summary>
        /// <param name="_settingsViewModel">Optional existing settings to pre-populate the UI.</param>
        public SettingsView(SettingsViewModel _settingsViewModel)
        {

            settingsViewModel = new SettingsViewModel();

            settingsViewModel.Theme = new ThemeItem() { Title = "{THEME_TITLE}" };

            if (_settingsViewModel != null)
            {
                settingsViewModel.ApiEndpoint = _settingsViewModel.ApiEndpoint;
                settingsViewModel.ApiUrl = _settingsViewModel.ApiUrl;
                settingsViewModel.ApiKey = _settingsViewModel.ApiKey;
                settingsViewModel.DarkMode = _settingsViewModel.DarkMode;
                settingsViewModel.PrintAfterTransaction = _settingsViewModel.PrintAfterTransaction;
                
                settingsViewModel.OnlineConfigEnabled = _settingsViewModel.OnlineConfigEnabled;
                settingsViewModel.OnlineConfigUrl = _settingsViewModel.OnlineConfigUrl;
                settingsViewModel.AutoUpdate = _settingsViewModel.AutoUpdate;
                settingsViewModel.LastUpdate = _settingsViewModel.LastUpdate;
                settingsViewModel.LastOnlineConfig = _settingsViewModel.LastOnlineConfig;
                settingsViewModel.Theme = _settingsViewModel.Theme;
            }


            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(settingsViewModel.Locale.Code);

            DataContext = this.settingsViewModel;

            InitializeComponent();

        }

        /// <summary>
        /// Persist UI settings to the application's `Settings` store.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveSettings();
        }


        /// <summary>
        /// Copies values from the view model into the static `Settings`, saves them,
        /// then prompts the user to restart the application parts that require reload.
        /// </summary>
        private async void SaveSettings()
        {
            Settings.ApiEndpoint = settingsViewModel.ApiEndpoint;
            Settings.ApiUrl = settingsViewModel.ApiUrl;
            Settings.ApiKey = settingsViewModel.ApiKey;
            Settings.DarkMode = settingsViewModel.DarkMode;
            Settings.Locale = settingsViewModel.Locale.Code;
            Settings.OnlineConfigEnabled = settingsViewModel.OnlineConfigEnabled;
            Settings.OnlineConfigUrl = settingsViewModel.OnlineConfigUrl;
            Settings.AutoUpdate = settingsViewModel.AutoUpdate;
            Settings.Theme = settingsViewModel.Theme.Title;
            Settings.ThermalPrinterURI = settingsViewModel.ThermalPrinter;
            Settings.PrintAfterTransaction = settingsViewModel.PrintAfterTransaction;
            Settings.Save();

            await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_LOGOUT_NEEDED, Properties.Strings.TXT_MESSAGE_LOGOUT_NEEDED, MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
            RuntimeSettings.Logout();
            Startup.Run();
            Close();
        }


        /// <summary>
        /// Handles locale changes by saving the new locale and reopening the Settings window
        /// so the UI can be reinitialized under the selected culture.
        /// </summary>
        private void splitBtnLocale_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (Settings.Locale == settingsViewModel.Locale.Code)
            {
                return;
            }

            Settings.Locale = settingsViewModel.Locale.Code;
            Settings.Save();
            SettingsView settingsView = new SettingsView(settingsViewModel);
            settingsView.Show();
            this.Close();
        }

        /// <summary>
        /// Keeps the view model's API key in sync when the masked password control changes.
        /// </summary>
        private void pwdApiKey_PasswordChanged(object sender, RoutedEventArgs e)
        {
            settingsViewModel.ApiKey = pwdApiKey.Password;
        }

        /// <summary>
        /// Reset user settings to defaults, re-run startup sequence and close the window.
        /// </summary>
        private void btnResetUserSettings_Click(object sender, RoutedEventArgs e)
        {
            Settings.Reset();
            Startup.Run();
            Close();
        }

        private void splitBtnTheme_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void splitBtnThermalPrinter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


        /// <summary>
        /// Refreshes the list of installed thermal printers in the view model.
        /// </summary>
        private void btnReloadPrinters_Click(object sender, RoutedEventArgs e)
        {
            settingsViewModel.ReloadThermalPrinterList();
        }
    }


    public class SettingsViewModel : INotifyPropertyChanged
    {

        public String ApiUrl { get; set; }
        public bool DarkMode { get; set; }
        public bool PrintAfterTransaction { get; set; }
        public String ApiKey { get; set; }
        public String ApiEndpoint { get; set; }
        public ObservableCollection<Locale> LocaleList { get; set; }
        public Locale Locale { get; set; }

        public ObservableCollection<string> ThermalPrinterList { get; set; }

        private string _ThermalPrinter { get; set; }
        public string ThermalPrinter { get { return _ThermalPrinter; } set { _ThermalPrinter = value; OnPropertyChanged("ThermalPrinter"); } }

        private bool _onlineConfigEnabled { get; set; }
        public bool OnlineConfigEnabled { get { return _onlineConfigEnabled; } set { _onlineConfigEnabled = value; OnPropertyChanged("OnlineConfigEnabled"); } }
        public String OnlineConfigUrl { get; set; }
        public bool AutoUpdate { get; set; }
        public DateTime LastUpdate { get; set; }
        public DateTime LastOnlineConfig { get; set; }

        public ObservableCollection<ThemeItem> ThemeList { get; set; }

        private ThemeItem _theme { get; set; }
        public ThemeItem Theme { get { return _theme; } set { _theme = value; OnPropertyChanged("Theme"); } }



        public SettingsViewModel()
        {

            ApiEndpoint = Settings.ApiEndpoint;
            ApiUrl = Settings.ApiUrl;
            ApiKey = Settings.ApiKey;
            DarkMode = Settings.DarkMode;
            OnlineConfigEnabled = Settings.OnlineConfigEnabled;
            OnlineConfigUrl = Settings.OnlineConfigUrl;
            AutoUpdate = Settings.AutoUpdate;
            LastOnlineConfig = Settings.LastOnlineConfig;
            LastUpdate = Settings.LastUpdate;
            ThermalPrinter = Settings.ThermalPrinterURI;
            PrintAfterTransaction = Settings.PrintAfterTransaction;

            LocaleList = Locales.List;
            try
            {
                Locale = (Locale)LocaleList.Single(x => x.Code == Settings.Locale);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Locale = Locales.List[0];
            }

            ThemeList = new ObservableCollection<ThemeItem>();
            foreach (String s in ThemeMgr.Themes)
            {
                ThemeList.Add(new ThemeItem() { Title = s });
            }
            /*try
            {
                Theme = new ThemeItem() { Title = "Test" };
                //Theme = new ThemeItem() { Title = ThemeList.Single(x => x.Title == Settings.Theme).Title };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Theme = new ThemeItem() { Title = ThemeMgr.Themes[0] };
            }*/



            ThermalPrinterList = new ObservableCollection<string>();
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                Console.WriteLine("Printer: " + printer);
                ThermalPrinterList.Add( printer );
            }
            /*try
            {
                Theme = new ThemeItem() { Title = "Test" };
                //Theme = new ThemeItem() { Title = ThemeList.Single(x => x.Title == Settings.Theme).Title };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Theme = new ThemeItem() { Title = ThemeMgr.Themes[0] };
            }*/

        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        internal void ReloadThermalPrinterList()
        {
            ThermalPrinterList.Clear();
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                ThermalPrinterList.Add(printer);
            }
        }
    }

    public class ThemeItem
    {
        public String Title { get; set; }

    }

}
