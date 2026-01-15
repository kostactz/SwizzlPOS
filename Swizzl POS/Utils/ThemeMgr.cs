using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Swizzl_POS.Utils
{
    /// <summary>
    /// Theme manager that resolves the MahApps resource URI and applies the selected theme.
    /// </summary>
    class ThemeMgr
    {

        /// <summary>Available theme names.</summary>
        public static String[] Themes { get; } = new string[] { "Red", "Green", "Blue", "Purple", "Orange", "Lime", "Emerald", "Teal", "Cyan", "Cobalt", "Indigo", "Violet", "Pink", "Magenta", "Crimson", "Amber", "Yellow", "Brown", "Olive", "Steel", "Mauve", "Taupe", "Sienna" };

        private static String CreateURI()
        {
            String theme = "Green";
            foreach(String t in Themes)
            {
                if (t == Settings.Theme)
                    theme = t;
            }

            String mode = "Light";
            if (Settings.DarkMode)
                mode = "Dark";

            return String.Format("pack://application:,,,/MahApps.Metro;component/Styles/Themes/{0}.{1}.xaml", mode, theme);
        }


        /// <summary>Apply the resolved theme resources to the current application.</summary>
        public static void Load()
        {
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri(CreateURI(), UriKind.Absolute) });

        }

    }
}
