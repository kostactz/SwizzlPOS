using System;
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
using Swizzl_POS.Utils;
using MahApps.Metro.Controls;
using Swizzl_POS.Models;
using System.ComponentModel;
using MahApps.Metro.Controls.Dialogs;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Window responsible for creating new customers and validating input before submission.
    /// </summary>
    public partial class NewCustomerView : MetroWindow
    {

        NewCustomerViewModel newCustomerViewModel;

        public NewCustomerView()
        {

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);

            newCustomerViewModel = new NewCustomerViewModel();

            InitializeComponent();

            DataContext = newCustomerViewModel; 
        }

        /// <summary>Validate and return the numeric card if valid and unused, otherwise null.</summary>
        private async Task<int?> GetCard()
        {
            if (newCustomerViewModel.Card == null)
                return null;

            if (newCustomerViewModel.Card.Length > 9)
                return null;

            String s = newCustomerViewModel.Card;
            if (!s.All(char.IsDigit))
                return null;
            int c = Int32.Parse(s);

            if (c < Properties.Settings.Default.MIN_CARD_NUM || c > Properties.Settings.Default.MAX_CARD_NUM)
                return null;

            Customer cu = (Customer) await new Customer().GetSingle( String.Format("(card={0})", c) );
            if (cu == null)
                return c;

            await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_CUSTOMER_CREATION_CARD_FAILED, String.Format(Properties.Strings.TXT_MESSAGE_CUSTOMER_CREATION_CARD_FAILED), MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });

            return null;
        }

        /// <summary>Resolve referral customer id from entered referral card, or show an error.</summary>
        private async Task<int?> GetReferralCustomerId()
        {
            if (newCustomerViewModel.ReferralCard == null)
                return null;

            if (newCustomerViewModel.ReferralCard.Length > 9)
                return null;

            String s = newCustomerViewModel.ReferralCard;
            if (!s.All(char.IsDigit))
                return -1;
            int c = Int32.Parse(s);

            if (
                c < Properties.Settings.Default.MIN_CARD_NUM ||
                c < Properties.Settings.Default.MAX_CARD_NUM
            )
            {
                Customer r = (Customer)await new Customer().GetSingle( String.Format("(card={0})", c) );
                if (r != null)
                    return r.Id;
            }

            await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_CUSTOMER_CREATION_REFERRAL_FAILED, String.Format(Properties.Strings.TXT_MESSAGE_CUSTOMER_CREATION_CARD_FAILED), MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });

            return null;
        }

        /// <summary>Pick the lowest enabled card level id available from the API.</summary>
        private async Task<int?> GetCardLevelId()
        {
            int? cardLevelId = null;
            int minCardLevelPosition = 9999999;
            List<CardLevel> r =(await new CardLevel().Get(String.Format("(is_enabled=1)"))).Cast<CardLevel>().ToList();
            foreach(CardLevel cl in r)
            {
                if(cl.Position < minCardLevelPosition)
                {
                    cardLevelId = cl.Id;
                    minCardLevelPosition = (int)cl.Position;
                    return cl.Id;
                }
            }

            return cardLevelId;
        }

        /// <summary>Validate and parse postal code, returning numeric value or null.</summary>
        private int? GetPostalCode()
        {
            if (newCustomerViewModel.PostalCode == null)
                return null;

            if (newCustomerViewModel.PostalCode.Length > 9)
                return null;

            String s = newCustomerViewModel.PostalCode;
            if (!s.All(char.IsDigit))
                return null;

            return Int32.Parse(s);
        }

        /// <summary>Create a new customer after validating inputs and optionally open NewTransaction on success.</summary>
        private async void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            int? card = await GetCard();
            int? referralCustomerId = await GetReferralCustomerId();
            int? postalCode = GetPostalCode();
            int? cardLevelId = await GetCardLevelId();

            if (card==null)
                return;

            if (cardLevelId == null)
                return;

            newCustomerViewModel.CreateBtnIsEnabled = false;

            Customer c = null;

            try
            {
                c = new Customer()
                {
                    FirstName = newCustomerViewModel.FirstName,
                    LastName = newCustomerViewModel.LastName,
                    PhoneHome = newCustomerViewModel.LandlinePhone,
                    PhoneMobile = newCustomerViewModel.MobilePhone,
                    Address = newCustomerViewModel.Address,
                    City = newCustomerViewModel.City,
                    Country = newCustomerViewModel.Country,
                    Card = card,
                    Email1 = newCustomerViewModel.EmailAddress,
                    VehicleSign1 = newCustomerViewModel.CarSign,
                    RegistrationDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    RegistrationTime = DateTime.Now.ToString("HH:mm:ss"),
                    RegistrationStoreId = RuntimeSettings.Store.Id,
                    CardLevelId = cardLevelId,
                };

                if (postalCode != null)
                    c.PostalCode = postalCode;

                if (referralCustomerId != null)
                    c.ReferralCustomerId = referralCustomerId;
            }
            catch(NullReferenceException ex)
            {
                MessageBox.Show(String.Format("Null Reference: {0}", ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.WriteLine(ex.Message);
            }

            if (c == null)
                return;

            Customer cr = (Customer)await c.Post();

            newCustomerViewModel.CreateBtnIsEnabled = true;

            if (cr == null)
            {
                await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_CUSTOMER_CREATION_FAILED, String.Format(Properties.Strings.TXT_MESSAGE_CUSTOMER_CREATION_FAILED), MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });
            }
            else
            {
                newCustomerViewModel.CreateBtnIsEnabled = false;

                await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_CUSTOMER_CREATED, String.Format(Properties.Strings.TXT_MESSAGE_CUSTOMER_CREATED), MessageDialogStyle.Affirmative, new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented });

                Customer cc = (Customer) await new Customer().GetSingle((int)cr.Id);
                if (cc != null)
                {
                    new NewTransactionView(cc).Show();
                    Close();
                }
            }
        }
    }

    /// <summary>ViewModel for NewCustomerView holding input fields and state.</summary>
    public class NewCustomerViewModel : INotifyPropertyChanged
    {
        public String FirstName { get; set; }
        public String LastName { get; set; }
        public String MobilePhone { get; set; }
        public String LandlinePhone { get; set; }
        public String EmailAddress { get; set; }
        public String Address { get; set; }
        public String City { get; set; }
        public String PostalCode { get; set; }
        public String Country { get; set; }
        public String Card { get; set; }
        public String CarSign { get; set; }

        private bool _createBtnIsEnabled { get; set; }
        public bool CreateBtnIsEnabled { get { return _createBtnIsEnabled; } set { _createBtnIsEnabled = value; OnPropertyChanged("CreateBtnIsEnabled"); } }
        public String ReferralCard { get; set; }

        public NewCustomerViewModel()
        {
            CreateBtnIsEnabled = true;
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
