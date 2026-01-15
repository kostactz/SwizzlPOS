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
using Swizzl_POS.Utils;
using Microsoft.Win32;
using Swizzl_POS.Models;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Main application window that exposes top-level navigation and printing/report actions.
    /// </summary>
    public partial class MainView : MetroWindow
    {

        public MainViewModel mainViewModel;

        private ProgressDialogController printingProgressDialogController;

        private System.Windows.Forms.NotifyIcon notifier = new System.Windows.Forms.NotifyIcon();

        public MainView()
        {
            mainViewModel = new MainViewModel();
            DataContext = mainViewModel;

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);
            InitializeComponent();

            this.notifier.MouseDown += new System.Windows.Forms.MouseEventHandler(notifier_MouseDown);

            this.notifier.Icon = Properties.Resources.TRAY_ICON;

            this.notifier.Visible = true;
        }


        void notifier_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)

        {

            if (e.Button == System.Windows.Forms.MouseButtons.Right)

            {

                ContextMenu menu = (ContextMenu)this.FindResource("NotifierContextMenu");

                menu.IsOpen = true;

            }

        }



        private void Menu_Open(object sender, RoutedEventArgs e)
        {

            MessageBox.Show("Open");

        }



        private void Menu_Close(object sender, RoutedEventArgs e)
        {

            MessageBox.Show("Close");

        }



        private void tileNewCustomer_Click(object sender, RoutedEventArgs e)
        {
            NewCustomerView newCustomerView = new NewCustomerView();
            newCustomerView.ShowDialog();
        }

        private void tileSideMenu_Click(object sender, RoutedEventArgs e)
        {
            flyoutReports.IsOpen = false;
            flyoutAbout.IsOpen = false;
            flyoutSideMenu.IsOpen = true;
        }

        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            SettingsView settingsView = new SettingsView();
            settingsView.Show();
            Close();
        }


        private void tileNewTransaction_Click(object sender, RoutedEventArgs e)
        {
            Settings.Load();
            NewTransactionView newTransactionView = new NewTransactionView();
            newTransactionView.ShowDialog();
        }

        private void tileSettings_Click(object sender, RoutedEventArgs e)
        {
            SettingsView settingsView = new SettingsView();
            settingsView.ShowDialog();
            Close();
        }


        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            RuntimeSettings.Logout();
            LoginView l = new LoginView();
            l.Show();
            Close();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
        

        private void tileSearchCustomer_Click(object sender, RoutedEventArgs e)
        {
            SearchCustomerView searchCustomerView = new SearchCustomerView();
            searchCustomerView.Show();
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            flyoutSideMenu.IsOpen = false;
            flyoutReports.IsOpen = false;
            flyoutAbout.IsOpen = true;
        }

        private void tileReports_Click(object sender, RoutedEventArgs e)
        {
            flyoutSideMenu.IsOpen = false;
            flyoutAbout.IsOpen = false;
            flyoutReports.IsOpen = true;
        }

        private void tileLastTransactions_Click(object sender, RoutedEventArgs e)
        {
            LastTransactionsView lastTransactionsView = new LastTransactionsView();
            lastTransactionsView.Show();
        }

        private void btnAboutWebsite_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(Properties.Resources.HELP_WEBSITE_URL);
        }

        private void btnTrayExit_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnTraySettings_Click(object sender, RoutedEventArgs e)
        {
            SettingsView settingsView = new SettingsView();
            settingsView.ShowDialog();
            Close();
        }

        private void btnTransactionZetaPrintService_Click(object sender, RoutedEventArgs e)
        {
            flyoutReports.IsOpen = false;
            ExecuteTransactionZetaPrintService();
        }

        private async void ExecuteTransactionZetaPrintService()
        {
            await ShowPrintingProgress();
            List<Transaction> t = (await new Transaction().Get(
               String.Format("(store_id={0})and(manager_id={1})and(request_date={2})and(is_processed=1)and(is_canceled=0)", 
               RuntimeSettings.Store.Id, RuntimeSettings.Manager.Id, DateTime.Now.ToString("yyyy-M-d") ),
               String.Format("{0} ASC", new Transaction().IdField), 99999))
               .Cast<Transaction>().ToList();
            await Utils.Print.Thermal.TransactionZetaPrintService.PrintZeta(t);
            await HidePrintingProgress();
        }

        private async Task<bool> ShowPrintingProgress()
        {
            printingProgressDialogController = await this.ShowProgressAsync(Properties.Strings.TXT_PRINTING, Properties.Strings.TXT_PLEASE_WAIT, true) as ProgressDialogController;
            printingProgressDialogController.SetIndeterminate();
            printingProgressDialogController.SetCancelable(false);
            return true;
        }

        private async Task<bool> HidePrintingProgress()
        {
            try
            {
                await printingProgressDialogController.CloseAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Couldn't close async message: {0}", ex.Message);
            }
            return true;
        }

    }

    /// <summary>ViewModel for MainView exposing About info displayed in UI.</summary>
    public class MainViewModel
    {
        public String AboutVersion { get; set; }
        public String AboutManufacturer { get; set; }
        public String AboutDotNetVersion { get; set; }
        public String AboutOS { get; set; }
        public String AboutCurrLanguage { get; set; }
        public String AboutIs64Bit { get; set; }
        public String AboutContact { get; set; }

        public MainViewModel()
        {
            AboutCurrLanguage = Settings.Locale;
            AboutContact = Properties.Resources.MANUFACTURER_CONTACT_EMAIL;
            AboutVersion = Properties.Resources.VERSION_FULL;
            AboutManufacturer = Properties.Resources.MANUFACTURER;
            try
            {
                AboutDotNetVersion = (Convert.ToString(RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32).OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full\\").GetValue("Release")));
                AboutOS = Convert.ToString(System.Environment.OSVersion);
                AboutIs64Bit = Convert.ToString(System.Environment.Is64BitOperatingSystem);
            }catch(Exception e)
            {
                Console.WriteLine("Couldn't load computer information: {0}", e.Message);
            }
        }
    }
}
