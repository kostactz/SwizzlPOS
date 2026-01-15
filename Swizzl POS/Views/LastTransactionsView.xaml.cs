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
using Swizzl_POS.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Swizzl_POS.Views.LastTransactionViewUtils;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Window that displays the most recent transactions for the current store/manager.
    /// Provides quick access to recent transaction details and associated customers.
    /// </summary>
    public partial class LastTransactionsView : MetroWindow
    {

        private ProgressDialogController loadingDataController;

        private LastTransactionsViewModel lastTransactionsViewModel;



        public LastTransactionsView()
        {
            lastTransactionsViewModel = new LastTransactionsViewModel();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);

            DataContext = lastTransactionsViewModel;

            InitializeComponent();

            Load();

        }




        /// <summary>
        /// Shows a non-cancelable progress dialog while last transactions are loading.
        /// </summary>
        private async Task<bool> showLoadingDataDialog()
        {
            loadingDataController = await this.ShowProgressAsync(Properties.Strings.TXT_HEADER_LOADING_LAST_TRANSACTIONS, Properties.Strings.TXT_MESSAGE_LOADING_LAST_TRANSACTIONS, true) as ProgressDialogController;
            loadingDataController.SetIndeterminate();
            loadingDataController.SetCancelable(false);
            return true;
        }

        /// <summary>
        /// Closes the loading progress dialog.
        /// </summary>
        private async Task<bool> hideLoadingDataDialog()
        {
            await loadingDataController.CloseAsync();
            return true;
        }


        /// <summary>
        /// Loads the last transactions with a progress indicator.
        /// </summary>
        private async void Load()
        {
            await showLoadingDataDialog();

            await LoadData();

            await hideLoadingDataDialog();
        }

        /// <summary>
        /// Fetches the last transactions from the API and populates the view model list.
        /// </summary>
        private async Task<bool> LoadData()
        {
            List < Transaction > tl  = (await new Transaction().Get(
                String.Format("(store_id={0})and(manager_id={1})", RuntimeSettings.Store.Id, RuntimeSettings.Manager.Id),
                String.Format("{0} DESC", new Transaction().IdField), 10))
                .Cast<Transaction>().ToList();

            lastTransactionsViewModel.TransactionList.Clear();

            if (tl.Count == 0) return false;

            foreach (Transaction t in tl)
            {
                if (t == null) continue;
                try
                {
                    lastTransactionsViewModel.TransactionList.Add(new TransactionItem()
                    {
                        Transaction = t,
                        Customer = (Customer)(await new Customer().GetSingle((int)t.CustomerId))
                    });
                }catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return true;
        }

        private void dataGridTransactions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void dataGridTransactions_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }


    /// <summary>
    /// ViewModel exposing the recent transactions collection for data-binding.
    /// </summary>
    public class LastTransactionsViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<TransactionItem> TransactionList { get; set; }
        
        private CustomerItem _transactionSelectedItem { get; set; }
        public CustomerItem TransactinoSelectedItem { get { return _transactionSelectedItem; } set { _transactionSelectedItem = value; OnPropertyChanged("TransactinoSelectedItem"); } }

        
        public LastTransactionsViewModel() {
            TransactionList = new ObservableCollection<TransactionItem>();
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


namespace Swizzl_POS.Views.LastTransactionViewUtils
{

    /// <summary>
    /// Simple container pairing a `Transaction` with its `Customer` used in the UI list.
    /// </summary>
    public class TransactionItem
    {
        public Transaction Transaction { get; set; }
        public Customer Customer { get; set; }

        public TransactionItem() { }
    }
}