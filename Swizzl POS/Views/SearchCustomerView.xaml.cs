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

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Window that allows searching for customers and opening a new transaction for a selected customer.
    /// </summary>
    public partial class SearchCustomerView : MetroWindow
    {

        private ProgressDialogController loadingDataController;

        private SearchCustomerViewModel searchCustomerViewModel;



        public SearchCustomerView()
        {

            Console.WriteLine("SearchCustomer Started");
            searchCustomerViewModel = new SearchCustomerViewModel();


            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);


            /*if (searchCustomerViewModel == null)
            {
                searchCustomerViewModel = new SearchCustomerViewModel();
                DataContext = searchCustomerViewModel;
            }*/

            DataContext = searchCustomerViewModel;

            InitializeComponent();

        }




        /// <summary>
        /// Shows a non-cancelable progress dialog while customer search is running.
        /// </summary>
        private async Task<bool> showLoadingDataDialog()
        {
            loadingDataController = await this.ShowProgressAsync(Properties.Strings.TXT_HEADER_SEARCHING_CUSTOMER, Properties.Strings.TXT_MESSAGE_SEARCHING_CUSTOMER, true) as ProgressDialogController;
            loadingDataController.SetIndeterminate();
            loadingDataController.SetCancelable(false);
            return true;
        }

        /// <summary>
        /// Closes the progress dialog shown during customer search.
        /// </summary>
        private async Task<bool> hideLoadingDataDialog()
        {
            await loadingDataController.CloseAsync();
            return true;
        }

        private void dataGridCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void tileSetFilter_Click(object sender, RoutedEventArgs e)
        {
            flyoutFilter.IsOpen = true;
        }


        private async void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            flyoutFilter.IsOpen = false;

            await showLoadingDataDialog();
            await Search();
            await hideLoadingDataDialog();
        }


        /// <summary>
        /// Performs the customer search using the current filter and populates the view model list.
        /// </summary>
        private async Task<bool> Search()
        {
            List<Customer> cl;

            if (searchCustomerViewModel.Filter.All(Char.IsDigit))
            {
                cl = (await new Customer().Get(
                String.Format("(is_deleted=0)and(is_enabled=1)and(((first_name LIKE %{0}%)or(last_name LIKE %{0}%)or(phone_mobile LIKE %{0}%)or(phone_home LIKE %{0}%)or(email1 LIKE %{0}%)or(email2 LIKE %{0}%)or(vehicle_sign_1 LIKE %{0}%)or(vehicle_sign_2 LIKE %{0}%)or(vehicle_sign_3 LIKE %{0}%)or(card={0})))", searchCustomerViewModel.Filter)
                , 40)).Cast<Customer>().ToList();
            }
            else
            {
                cl = (await new Customer().Get(
                String.Format("(is_deleted=0)and(is_enabled=1)and(((first_name LIKE %{0}%)or(last_name LIKE %{0}%)or(phone_mobile LIKE %{0}%)or(phone_home LIKE %{0}%)or(email1 LIKE %{0}%)or(email2 LIKE %{0}%)or(vehicle_sign_1 LIKE %{0}%)or(vehicle_sign_2 LIKE %{0}%)or(vehicle_sign_3 LIKE %{0}%)))", searchCustomerViewModel.Filter)
                , 40)).Cast<Customer>().ToList();
            }

            searchCustomerViewModel.CustomerList.Clear();

            foreach (Customer c in cl)
            {
                searchCustomerViewModel.CustomerList.Add(new CustomerItem() { Customer = c });
            }

            return true;
        }

        /// <summary>
        /// Opens the details flyout when a customer row is double-clicked.
        /// </summary>
        private void dataGridCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            flyoutDoubleClick.IsOpen = true;
        }

        /// <summary>
        /// Opens a NewTransactionView for the selected customer.
        /// </summary>
        private void btnOpenTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (searchCustomerViewModel.CustomerSelectedItem == null)
                return;
            NewTransactionView newTransactionView = new NewTransactionView(searchCustomerViewModel.CustomerSelectedItem.Customer);
            newTransactionView.Show();

        }
    }


    /// <summary>
    /// ViewModel for SearchCustomerView exposing the customer list and current filter.
    /// </summary>
    public class SearchCustomerViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<CustomerItem> CustomerList { get; set; }
        
        private CustomerItem _customerSelectedItem { get; set; }
        public CustomerItem CustomerSelectedItem { get { return _customerSelectedItem; } set { _customerSelectedItem = value; OnPropertyChanged("CustomerSelectedItem"); } }

        private String _filter { get; set; }
        public String Filter { get { return _filter; } set { _filter = value; OnPropertyChanged("Filter"); } }
        
        public SearchCustomerViewModel() {
            CustomerList = new ObservableCollection<CustomerItem>();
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


    /// <summary>
    /// Wrapper used in UI lists to expose a Customer instance to data-binding.
    /// </summary>
    public class CustomerItem {

        public Customer Customer { get; set; }

        public CustomerItem() {; }

    }



}
