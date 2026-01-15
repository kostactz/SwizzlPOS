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
    /// Presents an input dialog with a single text field and returns the entered value.
    /// </summary>
    public class TextBoxDialog
    {

        private String _header;
        private String _message;
        private String _affirmativeButtonText;
        private String _negativeButtonText;
        private MetroWindow _window;
        private String _response;


        /// <summary>Construct an input dialog with header, message and button labels.</summary>
        public TextBoxDialog(String header, String message, String affirmativeButtonText, String negativeButtonText, MetroWindow window)
        {
            this._header = header;
            this._message = message;
            this._affirmativeButtonText = affirmativeButtonText;
            this._negativeButtonText = negativeButtonText;
            this._window = window;
        }


        /// <summary>Show the input dialog asynchronously and capture the typed response.</summary>
        public async Task Show()
        {

            _response = null;

            var settings = new MetroDialogSettings
            {
                DialogTitleFontSize = 1,
                ColorScheme = MetroDialogColorScheme.Accented,
                OwnerCanCloseWithDialog = false,
                AffirmativeButtonText = _affirmativeButtonText,
                NegativeButtonText = _negativeButtonText
            };

            _response = await _window.ShowInputAsync(_header, _message, settings );
        }

        /// <summary>Return the entered text (or null if cancelled).</summary>
        public String GetResponse()
        {
            return this._response;
        }
    }
}
