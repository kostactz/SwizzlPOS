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


namespace Swizzl_POS.Views
{
    /// <summary>
    /// Window displayed during application update checks and manual update operations.
    /// </summary>
    public partial class UpdateView : MetroWindow
    {

        private UpdateViewModel updateViewModel;

        /// <summary>
        /// Initializes the update UI under the current locale.
        /// </summary>
        public UpdateView()
        {
            updateViewModel = new UpdateViewModel();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Settings.Locale);
            InitializeComponent();
        }


        /// <summary>
        /// Closes the update window.
        /// </summary>
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }



        /// <summary>
        /// Shows a localized message informing the user that update failed.
        /// </summary>
        private async void ShowUpdateFailed()
        {
            await this.ShowMessageAsync(Properties.Strings.TXT_HEADER_UPDATE_FAILED, Properties.Strings.TXT_MESSAGE_UPDATE_FAILED_UKNOWN, MessageDialogStyle.Affirmative , new MetroDialogSettings { ColorScheme = MetroDialogColorScheme.Accented } );
        }

    }


    public class UpdateViewModel
    {

    }
}
