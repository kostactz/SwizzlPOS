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
using Swizzl_POS.Views.NewTransactionViewUtils;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Window for creating and sending a new point-of-sale transaction.
    /// Handles goods selection, cart management and sending transactions to the API.
    /// </summary>
    public partial class NewTransactionView : MetroWindow
    {

        private ProgressDialogController loadingDataController;
        private ProgressDialogController transactionSendingController;

        private NewTransactionViewModel newTransactionViewModel;




        /// <summary>
        /// Initializes a new transaction window and loads data for the current locale.
        /// </summary>
        public NewTransactionView()
        {

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);
            InitializeComponent();

            if (newTransactionViewModel == null)
            {
                newTransactionViewModel = new NewTransactionViewModel();
                DataContext = newTransactionViewModel;
            }


            LoadData();

        }


        /// <summary>
        /// Initializes a new transaction window for an existing customer and preloads their goods.
        /// </summary>
        /// <param name="customer">Customer to attach to the new transaction.</param>
        public NewTransactionView(Customer customer)
        {

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);
            InitializeComponent();

            if (newTransactionViewModel == null)
            {
                newTransactionViewModel = new NewTransactionViewModel();
                DataContext = newTransactionViewModel;
            }

            newTransactionViewModel.Customer = customer;

            LoadData();

        }



        /// <summary>
        /// Loads available goods and their credit offers for the current customer into the view model.
        /// Returns null for compatibility with prior async usage.
        /// </summary>
        public async Task<bool?> LoadData()
        {
            Console.WriteLine("Loading Data with cnull: {0}", newTransactionViewModel.Customer == null);

            newTransactionViewModel.GoodList.Clear();
            if (newTransactionViewModel.Customer != null)
            {
                Console.WriteLine("LoadData() in Transaction, CustomerId: {0}", newTransactionViewModel.Customer.Id);
                try
                {
                    List<Good> gl = (await new Good().Get(
                        String.Format("(is_enabled=1)and(((is_gift=1)and(card_level_id={0})and(credits_cost<={1}))or(is_gift=0))",
                        newTransactionViewModel.Customer.CardLevelId, newTransactionViewModel.Customer.Credit))).Cast<Good>().ToList();
                    if (gl.Count > 0)
                    {
                        foreach (Good g in gl)
                        {
                            newTransactionViewModel.GoodList.Add(new TransactionItem() { Good = g });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            //try
            //{
            //    //newTransactionViewModel.CreditOfferList = new ObservableCollection<CreditOffer>();
            //    List<CreditOffer> co = (await new CreditOffer().Get(String.Format("(is_enabled=1)"))).Cast<CreditOffer>().ToList();

            //    if (co.Count > 0)
            //    {
            //        foreach (CreditOffer c in co)
            //        {

            //            foreach (TransactionItem t in newTransactionViewModel.GoodList)
            //            {
            //                if (c != null && t != null && t.Good.Id == c.GoodId)
            //                {
            //                    Console.WriteLine("GoodId: {0}, CreditOffer-GoodId: {1}", t.Good.Id, c.GoodId);
            //                    t.CreditOfferList.Add(c);
            //                }
            //            }
            //            //newTransactionViewModel.CreditOfferList.Add(c);
            //        }
            //    }
            //}catch(Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            List<CreditOffer> co = new List<CreditOffer>();

            foreach (TransactionItem good in newTransactionViewModel.GoodList)
            {
                foreach (CreditOffer offer in good.Good.CreditOffers)
                {
                    good.CreditOfferList.Add(offer);
                }
            }

            //hideLoadingDataDialog();

            return null;
        }

        /// <summary>
        /// Show dialog to enter or scan a customer card.
        /// </summary>
        private void tileEnterCard_Click(object sender, RoutedEventArgs e)
        {
            ShowEnterCardDialog();
        }

        /// <summary>
        /// Handler for the Send Transaction tile. Shows a progress dialog and sends the transaction.
        /// </summary>
        private async void tileSendTransaction_Click(object sender, RoutedEventArgs e)
        {
            await showTransactionSendingDialog();

            await SendTransaction();

            await hideTransactionSendingDialog();
        }


        /// <summary>
        /// Builds and posts the transaction and its items to the API, prints receipt if enabled,
        /// then clears the transaction and customer state.
        /// </summary>
        public async Task<bool> SendTransaction()
        {
            NewTransactionViewModel m = newTransactionViewModel;

            Console.WriteLine("CustomerId: {0}", newTransactionViewModel.Customer.Id);

            Transaction tr = m.Transaction;
            tr.RequestDate = DateTime.Now.ToString("yyyy-MM-dd");
            tr.RequestTime = DateTime.Now.ToString("HH:mm:ss");

            Transaction trR = (Transaction)await tr.Post();
            if (trR == null)
            {
                await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_SENDING_TRANSACTION_FAILED, Properties.Strings.TXT_MESSAGE_SENDING_TRANSACTION_FAILED, MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
                return true;
            }

            Console.WriteLine("TransactionId: {0}", trR.Id);

            foreach (TransactionItem t in m.CartList)
            {
                try
                {
                    TransactionGood tg = new TransactionGood()
                    {
                        GoodId = t.Good.Id,
                        Cost = t.Quantity,
                        TransactionId = trR.Id,
                        CustomerId = m.Customer.Id,
                        Unit = t.CreditOffer.Unit
                    };
                    TransactionGood tgR = (TransactionGood)await tg.Post();
                    if (trR == null)
                    {
                        await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_SENDING_TRANSACTION_ITEM_FAILED, String.Format(Properties.Strings.TXT_MESSAGE_SENDING_TRANSACTION_ITEM_FAILED), MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
                        return true;
                    }

                    Console.WriteLine("GoodBoughtId: {0}", tgR.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error Sending Transaction Item: {0}", ex.Message);
                }
            }

            
            if (Settings.PrintAfterTransaction)
                await Utils.Print.Thermal.TransactionSinglePrintService.PrintSingle(tr);

            
            /*Hide();
            Close();*/
            ClearTransaction();
            ClearCustomer();

            await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_SENDING_TRANSACTION_SUCCESSFUL, String.Format(Properties.Strings.TXT_MESSAGE_SENDING_TRANSACTION_SUCCESSFUL), MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });

            return true;
        }


        /// <summary>
        /// Shows a non-cancelable progress dialog while the transaction is being sent.
        /// </summary>
        private async Task<bool> showTransactionSendingDialog()
        {
            transactionSendingController = await this.ShowProgressAsync(Properties.Strings.TXT_SENDING_TRANSACTION, Properties.Strings.TXT_PLEASE_WAIT, true) as ProgressDialogController;
            transactionSendingController.SetIndeterminate();
            transactionSendingController.SetCancelable(false);
            return true;
        }

        /// <summary>
        /// Hides the progress dialog shown during transaction sending.
        /// </summary>
        private async Task<bool> hideTransactionSendingDialog()
        {
            try
            {
                await transactionSendingController.CloseAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Couldn't close async message: {0}", ex.Message);
            }
            return true;
        }


        private async void showLoadingDataDialog()
        {
            loadingDataController = await this.ShowProgressAsync(Properties.Strings.TXT_LOADING_DATA, Properties.Strings.TXT_PLEASE_WAIT, true) as ProgressDialogController;
            loadingDataController.SetIndeterminate();
        }

        private async void hideLoadingDataDialog()
        {
            try
            {
                await loadingDataController.CloseAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        /*private async void showEnterCardDialog()
        {

            //string repeatPassword = Dialogs.EnterCardDialog.Prompt("Repeat password", "Password confirm", inputType: Dialogs.EnterCardDialog.InputType.Password);

            LoginDialogData result = 
                await this.ShowLoginAsync("Authentication", "Enter your credentials", 
                    new LoginDialogSettings { 
                        ColorScheme = MetroDialogColorScheme.Accented, InitialUsername = "MahApps" , 
                    });
            if (result == null)
            {
                //User pressed cancel
            }
            else
            {
                MessageDialogResult messageResult = await this.ShowMessageAsync("Authentication Information", String.Format("Username: {0}\nPassword: {1}", result.Username, result.Password));
            }
        }
        */

        private async void ShowEnterCardDialog()
        {
            Utils.Views.TextBoxDialog textBoxDialog = new Utils.Views.TextBoxDialog(
                Properties.Strings.DIALOG_HEADER_ENTER_CARD,
                Properties.Strings.DIALOG_MESSAGE_ENTER_CARD,
                Properties.Strings.BTN_OK,
                Properties.Strings.BTN_CANCEL,
                this);
            await textBoxDialog.Show();

            String r = textBoxDialog.GetResponse();

            try
            {
                await FetchCustomerCard(r);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        private async Task<bool> FetchCustomerCard(String r)
        {
            if (r == null)
                return false;

            if (!r.All(Char.IsDigit))
                return false;

            int i = Int32.Parse(r);

            if (i > Properties.Settings.Default.MAX_CARD_NUM || i < Properties.Settings.Default.MIN_CARD_NUM)
                return false;

            Customer c = (Customer)await new Customer().GetSingle(String.Format("(card={0})and(is_enabled=1)", i));
            if (c == null)
                return false;

            newTransactionViewModel.Customer = c;

            ClearTransaction();

            await LoadData();

            Console.WriteLine("CustomerId: {0}", newTransactionViewModel.Customer.Id);

            return true;
        }

        private void tileAdd_Click(object sender, RoutedEventArgs e)
        {
            if (newTransactionViewModel.SelectedCreditOffer == null && newTransactionViewModel.GoodSelectedItem.Good.IsGift == false)
                return;

            TransactionItem t = null;

            if (newTransactionViewModel.GoodSelectedItem.Good.IsGift == true)
            {
                t = new TransactionItem()
                {
                    Good = newTransactionViewModel.GoodSelectedItem.Good,
                    Quantity = 1,
                    CreditOffer = new CreditOffer() { Unit = "PCS" }
                };
            }
            else if (newTransactionViewModel.GoodSelectedItem.Good.IsGift == false)
            {

                if (newTransactionViewModel.Quantity <= 0)
                    return;

                t = new TransactionItem()
                {
                    Good = newTransactionViewModel.GoodSelectedItem.Good,
                    Quantity = newTransactionViewModel.Quantity,
                    CreditOffer = newTransactionViewModel.SelectedCreditOffer
                };
            }

            newTransactionViewModel.CartList.Add(t);
            UpdateTransaction();
            newTransactionViewModel.Quantity = 0;

        }

        private void tileRemove_Click(object sender, RoutedEventArgs e)
        {
            newTransactionViewModel.CartList.Remove(newTransactionViewModel.CartSelectedItem);
            UpdateTransaction();
        }


        private async void UpdateTransaction()
        {
            if (newTransactionViewModel.Customer == null)
            {
                await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_SELECT_CUSTOMER_BEFORE_TRANSACTION, Properties.Strings.TXT_MESSAGE_SELECT_CUSTOMER_BEFORE_TRANSACTION, MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
                return;
            }

            int credit = 0;
            int positiveCredit = 0;
            float moneySpent = 0.0f;

            foreach (TransactionItem t in newTransactionViewModel.CartList)
            {
                if (t.Good == null)
                    continue;

                if (t.Good.IsGift == true)
                {
                    credit -= (int)t.Good.CreditsCost;
                }

                if (t.Good.IsGift == false)
                {
                    credit += (int)(t.CreditOffer.CreditsPerUnit * (float)t.Quantity);
                    positiveCredit += (int)(t.CreditOffer.CreditsPerUnit * (float)t.Quantity);
                    moneySpent += t.Quantity;
                }
            }
            newTransactionViewModel.Transaction = new Transaction()
            {
                Credit = credit,
                PositiveCredit = positiveCredit,
                ManagerId = RuntimeSettings.Manager.Id,
                StoreId = RuntimeSettings.Store.Id,
                DeviceId = RuntimeSettings.Device.Id,
                PreviousCardCredit = newTransactionViewModel.Customer.Credit,
                MoneySpent = moneySpent,
                CustomerId = newTransactionViewModel.Customer.Id
            };

            if (newTransactionViewModel.Customer != null &&
                newTransactionViewModel.Customer.Credit >= (-newTransactionViewModel.Transaction.Credit + newTransactionViewModel.Transaction.PositiveCredit))
            {
                newTransactionViewModel.BtnSendIsEnabled = true;
                if (newTransactionViewModel.Transaction.Credit == 0 &&
                    newTransactionViewModel.Transaction.PositiveCredit == 0)
                {
                    newTransactionViewModel.BtnSendIsEnabled = false;
                }
            }
            else
            {
                newTransactionViewModel.BtnSendIsEnabled = false;
            }
        }


        private void ClearTransaction()
        {

            try
            {

                if (newTransactionViewModel.GoodList != null)
                    for (int i = 0; i < newTransactionViewModel.GoodList.Count; i++)
                    {
                        newTransactionViewModel.GoodList[i].Good = null;
                        newTransactionViewModel.GoodList[i].CreditOffer = null;
                        newTransactionViewModel.GoodList[i].CreditOfferList.Clear();
                        newTransactionViewModel.GoodList[i].CreditOfferList = null;
                    }

                if (newTransactionViewModel.CartList != null)
                    for (int i = 0; i < newTransactionViewModel.CartList.Count; i++)
                    {
                        newTransactionViewModel.CartList[i].CreditOffer = null;
                        newTransactionViewModel.CartList[i].CreditOfferList.Clear();
                        newTransactionViewModel.CartList[i].CreditOfferList = null;
                    }

                if (newTransactionViewModel.TransactionGoodList != null) newTransactionViewModel.TransactionGoodList.Clear();
                if (newTransactionViewModel.CartList != null) newTransactionViewModel.CartList.Clear();
                if (newTransactionViewModel.CreditOfferList != null) newTransactionViewModel.CreditOfferList.Clear();
                if (newTransactionViewModel.GoodList != null) newTransactionViewModel.GoodList.Clear();
                if (newTransactionViewModel.UnitList != null) newTransactionViewModel.UnitList.Clear();

                newTransactionViewModel.Transaction = null;
                newTransactionViewModel.Transaction = new Transaction();

                GC.Collect();

            }
            catch (Exception ex)
            {
                MessageBox.Show(String.Format("Exception: {0}", "Couldn't Clean the previous Transaction"), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            UpdateTransaction();
        }

        private void ClearCustomer()
        {
            newTransactionViewModel.Customer = null;
            newTransactionViewModel.GoodList.Clear();
        }

        private void dataGridProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (newTransactionViewModel.GoodSelectedItem == null)
                    return;
                newTransactionViewModel.UnitList = new ObservableCollection<String>();
                foreach (CreditOffer co in newTransactionViewModel.GoodSelectedItem.CreditOfferList)
                {
                    newTransactionViewModel.UnitList.Add(co.Unit);
                }

                if (newTransactionViewModel.GoodSelectedItem != null)
                {
                    if (newTransactionViewModel.GoodSelectedItem.Good.IsGift == true)
                    {
                        newTransactionViewModel.SelectedCreditOffer = null;
                    }
                    else
                    {
                        if (newTransactionViewModel.GoodSelectedItem.CreditOfferList.Count > 0)
                        {
                            newTransactionViewModel.SelectedCreditOffer = newTransactionViewModel.GoodSelectedItem.CreditOfferList[0];
                        }
                        else
                        {
                            newTransactionViewModel.SelectedCreditOffer = null;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(String.Format("Exception: {0}", ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }
    }


    /// <summary>
    /// ViewModel for NewTransactionView holding goods, cart and transaction state.
    /// Exposes collections and selected items for data-binding in the view.
    /// </summary>
    public class NewTransactionViewModel : INotifyPropertyChanged
    {

        private Customer _customer;

        public ObservableCollection<TransactionItem> GoodList { get; set; }
        public ObservableCollection<TransactionItem> CartList { get; set; }


        public TransactionItem _cartSelectedItem { get; set; }
        public TransactionItem CartSelectedItem { get { return _cartSelectedItem; } set { _cartSelectedItem = value; OnPropertyChanged("CartSelectedItem"); } }

        public TransactionItem _goodSelectedItem { get; set; }
        public TransactionItem GoodSelectedItem { get { return _goodSelectedItem; } set { _goodSelectedItem = value; OnPropertyChanged("GoodSelectedItem"); } }

        public Customer Customer { get { return _customer; } set { _customer = value; OnPropertyChanged("Customer"); } }

        public float _quantity { get; set; }
        public float Quantity { get { return _quantity; } set { _quantity = value; OnPropertyChanged("Quantity"); } }


        private Transaction _transaction;
        public Transaction Transaction { get { return _transaction; } set { _transaction = value; OnPropertyChanged("Transaction"); } }
        public ObservableCollection<CreditOffer> CreditOfferList { get; set; }
        public ObservableCollection<TransactionGood> TransactionGoodList { get; set; }
        public ObservableCollection<String> UnitList { get; set; }


        private CreditOffer _selectedCreditOffer { get; set; }
        public CreditOffer SelectedCreditOffer { get { return _selectedCreditOffer; } set { _selectedCreditOffer = value; OnPropertyChanged("SelectedCreditOffer"); } }

        public bool _btnSendIsEnabled { get; set; }
        public bool BtnSendIsEnabled { get { return _btnSendIsEnabled; } set { _btnSendIsEnabled = value; OnPropertyChanged("BtnSendIsEnabled"); } }



        public NewTransactionViewModel()
        {
            GoodList = new ObservableCollection<TransactionItem>();
            CartList = new ObservableCollection<TransactionItem>();
            _transaction = new Transaction();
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


/** **/
namespace Swizzl_POS.Views.NewTransactionViewUtils
{
    /// <summary>
    /// Lightweight DTO used in lists to represent a Good with a selected quantity
    /// and associated credit offers while building a transaction cart.
    /// </summary>
    public class TransactionItem : NewTransactionView
    {

        public Good Good { get; set; }
        public float Quantity { get; set; }
        public ObservableCollection<CreditOffer> CreditOfferList { get; set; }
        public CreditOffer CreditOffer { get; set; }

        public TransactionItem()
        {
            CreditOfferList = new ObservableCollection<CreditOffer>();
        }

    }
}

