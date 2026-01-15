using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swizzl_POS.Utils
{
    /// <summary>
    /// Static container of supported locales and helpers.
    /// </summary>
    public static class Locales
    {

        /// <summary>List of supported locales for the application.</summary>
        public static  ObservableCollection<Locale> List { get; private set; } = new ObservableCollection<Locale> { new Locale("English", "en-US"), new Locale("Ελληνικά", "el-GR")/*, new Locale("Shqiptar", "sq-AL")*/ };

        /// <summary>Check whether current Settings.Locale is present in the supported list.</summary>
        public static bool CheckSetting()
        {
            foreach(Locale l in List)
            {
                if (l.Code == Settings.Locale)
                    return true;
            }
            return false;
        }

    }
}
