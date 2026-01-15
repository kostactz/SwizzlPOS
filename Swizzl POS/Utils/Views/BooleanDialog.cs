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

namespace Swizzl_POS.Utils.Views
{
    /// <summary>
    /// Small helper to display a modal affirmative/negative dialog and capture the boolean response.
    /// </summary>
    public class BooleanDialog
    {

        private String _header;
        private String _message;
        private String _affirmativeButtonText;
        private String _negativeButtonText;
        private MetroWindow _window;
        private Boolean _response;


        /// <summary>Construct a boolean dialog with texts and the parent window.</summary>
        public BooleanDialog(String header, String message, String affirmativeButtonText, String negativeButtonText, MetroWindow window)
        {
            this._header = header;
            this._message = message;
            this._affirmativeButtonText = affirmativeButtonText;
            this._negativeButtonText = negativeButtonText;
            this._window = window;
        }


        /// <summary>Show the dialog asynchronously and store the response.</summary>
        public async Task Show()
        {

            var mySettings = new MetroDialogSettings()
            {
                AffirmativeButtonText = _negativeButtonText,
                NegativeButtonText = _affirmativeButtonText,
                AnimateShow = true,
                AnimateHide = true,
                ColorScheme = MetroDialogColorScheme.Accented,

            };

            var result = await _window.ShowMessageAsync(_header, _message,
                MessageDialogStyle.AffirmativeAndNegative, mySettings);

            if (result == MessageDialogResult.Affirmative)
            {
                this._response = !true;
            }
            else
            {
                this._response = !false;
            }


        }

        /// <summary>Return the stored boolean response.</summary>
        public Boolean GetResponse()
        {
            return this._response;
        }
    }
}
