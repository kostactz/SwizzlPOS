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
using MahApps.Metro.Controls.Dialogs;
using Swizzl_POS.Resources;
using Swizzl_POS.Models;
using Swizzl_POS.Utils;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Login window responsible for authentication and initial store/manager selection.
    /// </summary>
    public partial class LoginView : MetroWindow
    {

        public LoginViewModel loginViewModel;

        private ProgressDialogController loadingDataController;

        /// <summary>Initialize view, data context and load initial lists.</summary>
        public LoginView()
        {

            loginViewModel = new LoginViewModel();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);
            InitializeComponent();

            DataContext = this.loginViewModel;

            Load();
            DisplayAlphaMessage();
        }


        /// <summary>Populate store and manager lists from the API.</summary>
        private async Task<bool> Load()
        {

            loginViewModel.StoreList.Clear();

            var sl = await GetStoreList();

            foreach(Store s in sl)
            {
                loginViewModel.StoreList.Add(s);
            }

            loginViewModel.ManagerList.Clear();

            var ml = await GetManagerList();

            foreach (LoginManager m in ml)
            {
                loginViewModel.ManagerList.Add(m);
            }

            loginViewModel.Store = null;

            if (loginViewModel.StoreList.Count > 0)
            {
                if (Settings.DefaultStore != null)
                {
                    foreach (Store s in loginViewModel.StoreList)
                    {
                        if (s.Id == Settings.DefaultStore)
                            loginViewModel.Store = s;
                    }
                }
            }

            return true;

        }


        /// <summary>Show an indeterminate progress dialog indicating login is in progress.</summary>
        private async Task<bool> ShowLogginInMessage()
        {
            loadingDataController = await this.ShowProgressAsync(Properties.Strings.TXT_HEADER_LOGGING_IN, Properties.Strings.TXT_MESSAGE_LOGGING_IN, true) as ProgressDialogController;
            loadingDataController.SetIndeterminate();
            loadingDataController.SetCancelable(false);
            return true;
        }

        /// <summary>Close the login progress dialog if open.</summary>
        private async Task<bool> HideLogginInMessage()
        {
            try
            {
                await loadingDataController.CloseAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return true;
        }


        /// <summary>Fetch the list of stores from the API and return an observable collection.</summary>
        private async Task<ObservableCollection<Store>> GetStoreList()
        {

            var l = (await new Store().Get("")).Cast<Store>().ToList();

            var oc = new ObservableCollection<Store>();
            if (l.Count == 0)
            {
                await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_LOADING_FAILED, Properties.Strings.TXT_MESSAGE_LOADING_FAILED, MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
            }
            else
            {
                oc = new ObservableCollection<Store>();
                foreach (var item in l)
                    oc.Add(item);
            }

            return oc;
        }


        /// <summary>Fetch the list of login-managers from the API and return an observable collection.</summary>
        private async Task<ObservableCollection<LoginManager>> GetManagerList()
        {

            var l = (await new LoginManager().Get("")).Cast<LoginManager>().ToList();

            var oc = new ObservableCollection<LoginManager>();
            if (l.Count == 0)
            {
                await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_LOADING_FAILED, Properties.Strings.TXT_MESSAGE_LOADING_FAILED, MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
            }
            else
            {
                oc = new ObservableCollection<LoginManager>();
                foreach (var item in l)
                    oc.Add(item);
            }

            return oc;
        }



        /// <summary>Close the login window.</summary>
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>Handle Login button click: attempt authentication and open MainView on success.</summary>
        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            await ShowLogginInMessage();

            bool l = await Login();

            await HideLogginInMessage();

            if ( l )
            {
                MainView mainView = new MainView();
                mainView.Show();
                Close();
            }
            else
            {
                ShowLoginFailed();
            }
            
        }


        /// <summary>Attempt authentication against the API and initialize runtime context on success.</summary>
        private async Task<bool> Login()
        {

            var l = await new Login() { Username = loginViewModel.Username, Password = loginViewModel.Password }.Post();
            
            if(l!=null)
                RuntimeSettings.APISessionToken = ((Login)l).SessionToken;

            RuntimeSettings.Store = loginViewModel.Store;

            if (RuntimeSettings.Store != null)
            {
                Settings.DefaultStore = loginViewModel.Store.Id;
                Settings.Save();
            }

            RuntimeSettings.Username = loginViewModel.Username;
            RuntimeSettings.Password = loginViewModel.Password;
            
            if (RuntimeSettings.APISessionToken != null)
            {
                if(await SetDevice() && await SetManager())
                {
                    return true;
                }
            }

            return false;
        }


        /// <summary>Locate and set the configured device in runtime settings.</summary>
        private async Task<bool> SetDevice()
        {
            Device d =  (Device)await new Device().GetSingle( String.Format("(code={0})and(is_enabled=1)", Properties.Settings.Default.DEFAULT_DEVICE_CODE) );
            if (d != null) 
                RuntimeSettings.Device = d;

            if (RuntimeSettings.Device != null)
                return true;

            return false;

        }


        /// <summary>Resolve the manager record for the logged username and store it in runtime settings.</summary>
        private async Task<bool> SetManager()
        {
            Manager m = (Manager)await new Manager().GetSingle(String.Format("(dashboard_login={0})", loginViewModel.Username));
            if (m != null)
                RuntimeSettings.Manager = m;

            if (RuntimeSettings.Manager != null)
                return true;

            return false;
        }

        /// <summary>Display a localized login failure message to the user.</summary>
        private async void ShowLoginFailed()
        {
            await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_LOGIN_FAILED, Properties.Strings.TXT_MESSAGE_CREDENTIALS_WRONG, MessageDialogStyle.Affirmative , new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented } );
        }


        /// <summary>Keep the ViewModel password in sync with the password box control.</summary>
        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            loginViewModel.Password = txtPassword.Password;
        }

        /// <summary>Open the setup/settings dialog.</summary>
        private void btnSetup_Click(object sender, RoutedEventArgs e)
        {
            SettingsView s = new SettingsView();
            s.ShowDialog();
            Close();
        }

        /// <summary>Sync the username field when a manager is chosen from the dropdown.</summary>
        private void splitBtnManager_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            loginViewModel.Username = loginViewModel.Manager.Username;
        }

        /// <summary>Show a warning dialog when running an alpha build.</summary>
        private void DisplayAlphaMessage()
        {
            if (Properties.Resources.VERSION_IS_ALPHA == "TRUE")
            {
                MessageBox.Show("This is an Alpha Version, thus Certain issues and glitches might appear while using this software. For higher reliability, please only use Stable Releases!");
            }
        }
    }


    /// <summary>ViewModel backing the LoginView, exposing stores/managers and credentials for binding.</summary>
    public class LoginViewModel : INotifyPropertyChanged
    {
        private Store _store {get;set;}
        public Store Store { get { return _store; } set { _store = value; OnPropertyChanged("Store"); } }
        public ObservableCollection<Store> StoreList { get; set; }
        public ObservableCollection<LoginManager> ManagerList { get; set; }
        private LoginManager _manager { get; set; }
        public LoginManager Manager { get { return _manager; } set { _manager = value; OnPropertyChanged("Manager"); } }
        public String Username { get; set; }
        public String Password { get; set; }

        public LoginViewModel() {
            StoreList = new ObservableCollection<Store>();
            ManagerList = new ObservableCollection<LoginManager>();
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

    }
}
