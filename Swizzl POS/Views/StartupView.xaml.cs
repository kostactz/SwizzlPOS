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
using Swizzl_POS.Resources;
using System.Diagnostics;
using Swizzl_POS.Utils;

namespace Swizzl_POS.Views
{
    /// <summary>
    /// Lightweight startup window used to trigger the application's startup logic.
    /// Typically runs initialization then closes immediately.
    /// </summary>
    public partial class StartupView : MetroWindow
    {

        /// <summary>
        /// Runs the `Startup.Run()` routine and closes the window; supports an installer flag.
        /// </summary>
        public StartupView()
        {
            
            InitializeComponent();

            string[] args = Environment.GetCommandLineArgs();
            if (args.Length == 1 && args[0] == "INSTALLER")
            {
                MessageBox.Show(args[0]);
                Process.Start(System.Reflection.Assembly.GetEntryAssembly().Location);
                return;
            }

            Startup.Run();

            this.Close();
        }


    }
}
