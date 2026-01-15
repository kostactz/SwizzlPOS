using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Threading;
using System.Globalization;
using MahApps.Metro.Controls;
using Swizzl_POS.Resources;
using Swizzl_POS.Utils;
using System.Collections.ObjectModel;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// First-run setup window allowing the user to configure locale and online configuration.
    /// Walks through tabs and persists initial settings required by the application.
    /// </summary>
    public partial class SetupView : MetroWindow
    {

        private int _currentTabIndex = 0;

        private static int _maxTabIndex = 1;

        SetupViewModel setupViewModel;


        /// <summary>
        /// Default constructor used by the installer/startup sequence.
        /// </summary>
        public SetupView() : this(null) { }


        /// <summary>
        /// Initializes the setup UI optionally using an existing view model instance.
        /// </summary>
        /// <param name="_setupViewModel">Existing setup model to prefill values, or null.</param>
        public SetupView(SetupViewModel _setupViewModel )
        {
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);
            InitializeComponent();

            setupViewModel = new SetupViewModel();

            if (_setupViewModel == null)
            {
                setupViewModel.LocaleList = Locales.List;
                setupViewModel.OnlineConfigEnabled = Settings.OnlineConfigEnabled;
                setupViewModel.OnlineConfigUrl = Settings.OnlineConfigUrl;
            }
            else
            {
                setupViewModel.LocaleList = Locales.List;
                setupViewModel.OnlineConfigUrl = Settings.OnlineConfigUrl;
                setupViewModel.OnlineConfigEnabled = Settings.OnlineConfigEnabled;
            }

            setupViewModel.Locale = (Locale)setupViewModel.LocaleList.Single(x => x.Code == Settings.Locale);

            DataContext = this.setupViewModel;

        }

        void T_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                //do work when tab is changed
            }
        }

        /// <summary>
        /// Advances the wizard to the next tab or finishes the setup when completed.
        /// </summary>
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (tabControlSetup.SelectedIndex == _maxTabIndex)
            {
                Finish();
            }
            else
            {
                tabControlSetup.SelectedIndex++;
            }
        }

        private void tabControlSetup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _currentTabIndex = tabControlSetup.SelectedIndex;

            if (_currentTabIndex == 0)
            {
                btnPrevious.IsEnabled = false;
            }
            else
            {
                btnPrevious.IsEnabled = true;
            }

            if (_currentTabIndex == _maxTabIndex)
            {
                btnNext.Content = Properties.Strings.BTN_FINISH;
            }
            else
            {
                btnNext.Content = Properties.Strings.BTN_NEXT;
            }

            TabUpdated();

        }

        /// <summary>
        /// Called when the selected setup tab changes (placeholder for future logic).
        /// </summary>
        private void TabUpdated()
        {

        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if(tabControlSetup.SelectedIndex != 0)
            {
                tabControlSetup.SelectedIndex--;
            }
        }


        /// <summary>
        /// Finalizes setup by saving settings and running application startup.
        /// </summary>
        private void Finish()
        {
            SaveSettings();
            /*LoginView loginView = new LoginView();
            loginView.Show();*/
            Startup.Run();
            this.Close();
        }

        /// <summary>
        /// Handles locale selection changes by saving and reopening the setup view under
        /// the new culture so labels are displayed in the selected language.
        /// </summary>
        private void splitBtnLocale_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Settings.Locale == setupViewModel.Locale.Code)
            {
                return;
            }

            Settings.Locale = setupViewModel.Locale.Code;
            Settings.Save();
            SetupView setupView = new SetupView(setupViewModel);
            setupView.Show();
            this.Close();
        }

        private void toggleOnlineConfiguration_IsCheckedChanged(object sender, EventArgs e)
        {
            if( setupViewModel.OnlineConfigEnabled)
            {
                ;
            }
        }


        /// <summary>
        /// Persists the minimal required setup settings to the `Settings` store.
        /// </summary>
        public void SaveSettings()
        {
            Settings.IsSetup = true;
            Settings.OnlineConfigEnabled = setupViewModel.OnlineConfigEnabled;
            Settings.OnlineConfigUrl = setupViewModel.OnlineConfigUrl;
            Settings.Save();
        }
    }


    public class SetupViewModel
    {
        public String OnlineConfigUrl { get; set; }
        public ObservableCollection<Locale> LocaleList { get; set; }
        public Locale Locale { get; set; }
        public bool OnlineConfigEnabled { get; set; }

        public SetupViewModel() {; }
    }
}
