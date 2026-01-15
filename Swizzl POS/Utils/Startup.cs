using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Swizzl_POS.Views;
using Swizzl_POS.Utils;
using Swizzl_POS.Utils.API;
using Swizzl_POS.Models;
using System.Collections;
using MahApps.Metro;
using System.Windows;
using System.IO;

namespace Swizzl_POS.Utils
{
    /// <summary>
    /// Application startup helper that loads configuration, theme and shows initial views.
    /// </summary>
    public static class Startup
    {

        /// <summary>Perform application initialization and show initial UI.</summary>
        public static void Run()
        {

            Settings.Load();

            if (Settings.OnlineConfigEnabled)
                OnlineConfiguration.Fetch();
                
            ThemeMgr.Load();
                
            if (Settings.Locale == "" || !Locales.CheckSetting())
            {
                Settings.Locale = Locales.List[0].Code;
                Settings.Save();
            }

            if(Settings.Theme == "")
            {
                Settings.Theme = ThemeMgr.Themes[0];
                Settings.Save();
            }

            if (!Settings.IsSetup)
            {
                SetupView setupView = new SetupView();
                setupView.Show();
                Settings.Load();
            }
            else{
                LoginView loginView = new LoginView();
                loginView.Show();
            }

            ManageTempDirectory();
                     
        }


        /// <summary>Ensure temporary directory exists and perform light cleanup.</summary>
        private static void ManageTempDirectory()
        {
            string tmpDir = Path.GetTempPath() + Properties.Resources.TEMP_DIR;
            // Create Directory
            try
            {
                if (!Directory.Exists(tmpDir))
                    Directory.CreateDirectory(tmpDir);
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            // Clean Up Zeta Files
            foreach (string f in Directory.GetFiles(tmpDir, Properties.Resources.TEMP_ZETA_FILE_PREFIX + "*"))
            {
                try
                {
                    File.Delete(f);
                }catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
