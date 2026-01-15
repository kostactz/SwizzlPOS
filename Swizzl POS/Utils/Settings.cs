using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swizzl_POS.Utils
{
    /// <summary>
    /// Application persistent settings loader/saver wrapper.
    /// Provides a convenient static surface for app settings.
    /// </summary>
    public static class Settings
    {

        /// <summary>Base API URL.</summary>
        public static String ApiUrl { get; set; }
        public static String OnlineConfigUrl { get; set; }
        public static bool OnlineConfigEnabled { get; set; }
        public static bool DarkMode { get; set; }
        public static DateTime LastUpdate { get; set; }
        public static bool AutoUpdate { get; set; }
        public static bool AutoCheckUpdate { get; set; }
        public static String ApiKey { get; set; }
        public static String ApiEndpoint { get; set; }
        public static String Theme { get; set; }
        public static String Locale { get; set; }
        public static bool IsSetup { get; set; }
        public static DateTime LastOnlineConfig { get; set; }
        public static int DefaultStore { get; set; }
        public static String ThermalPrinterURI { get; set; }
        public static bool PrintAfterTransaction { get; set; }



        /// <summary>Load settings from the persistent configuration store.</summary>
        public static void Load()
        {
            ApiUrl = Properties.Settings.Default.API_URL ;
            OnlineConfigUrl = Properties.Settings.Default.ONLINE_CONFIG_URL;
            OnlineConfigEnabled = Properties.Settings.Default.ONLINE_CONFIG_ENABLED;
            DarkMode = Properties.Settings.Default.DARK_MODE;
            LastUpdate = Properties.Settings.Default.LAST_UPDATE;
            AutoUpdate = Properties.Settings.Default.AUTO_UPDATE;
            AutoCheckUpdate = Properties.Settings.Default.AUTO_CHECK_UPDATE;
            ApiKey = Properties.Settings.Default.API_KEY;
            ApiEndpoint = Properties.Settings.Default.API_ENDPOINT;
            Theme = Properties.Settings.Default.THEME;
            Locale = Properties.Settings.Default.LOCALE;
            IsSetup = Properties.Settings.Default.IS_SETUP;
            LastOnlineConfig = Properties.Settings.Default.LAST_ONLINE_CONFIG;
            DefaultStore = Properties.Settings.Default.DEFAULT_STORE;
            ThermalPrinterURI = Properties.Settings.Default.THERMAL_PRINTER_URI;
            PrintAfterTransaction = Properties.Settings.Default.PRINT_AFTER_TRANSACTION;

            if (!Locales.CheckSetting())
                Locale = Locales.List[0].Code;

            Console.WriteLine("Locale: {0}", Locale);

            Settings.Save();
            
        }

        /// <summary>Persist current settings back to the configuration store.</summary>
        public static void Save()
        {
            Properties.Settings.Default.API_URL = ApiUrl ;
            Properties.Settings.Default.ONLINE_CONFIG_URL = OnlineConfigUrl;
            Properties.Settings.Default.ONLINE_CONFIG_ENABLED = OnlineConfigEnabled;
            Properties.Settings.Default.DARK_MODE = DarkMode;
            Properties.Settings.Default.LAST_UPDATE = LastUpdate;
            Properties.Settings.Default.AUTO_UPDATE = AutoUpdate;
            Properties.Settings.Default.AUTO_CHECK_UPDATE = AutoCheckUpdate;
            Properties.Settings.Default.API_KEY = ApiKey;
            Properties.Settings.Default.API_ENDPOINT = ApiEndpoint;
            Properties.Settings.Default.THEME = Theme;
            Properties.Settings.Default.LOCALE= Locale;
            Properties.Settings.Default.IS_SETUP = IsSetup;
            Properties.Settings.Default.LAST_ONLINE_CONFIG = LastOnlineConfig;
            Properties.Settings.Default.DEFAULT_STORE = DefaultStore;
            Properties.Settings.Default.THERMAL_PRINTER_URI = ThermalPrinterURI;
            Properties.Settings.Default.PRINT_AFTER_TRANSACTION = PrintAfterTransaction;
            Properties.Settings.Default.Save();
        }


        /// <summary>Reset persisted settings to defaults.</summary>
        public static void Reset()
        {
            Properties.Settings.Default.Reset();
        }

    }
}
