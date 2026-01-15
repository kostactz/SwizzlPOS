using Swizzl_POS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Swizzl_POS.Utils
{
    /// <summary>
    /// Holds runtime-scoped settings such as the current session token,
    /// selected store, manager and device.
    /// </summary>
    public static class RuntimeSettings
    {

        /// <summary>Current API session token for authenticated requests.</summary>
        public static String APISessionToken { get; set; }

        /// <summary>Currently selected store context.</summary>
        public static Store Store { get; set; }

        /// <summary>Currently logged manager user.</summary>
        public static Manager Manager { get; set; }

        /// <summary>Local device configuration.</summary>
        public static Device Device { get; set; }

        /// <summary>Username cached for token reloads.</summary>
        public static String Username { get; set; }

        /// <summary>Password cached for token reloads.</summary>
        public static String Password { get; set; }


        /// <summary>Clear runtime authentication and context.</summary>
        public static void Logout()
        {
            APISessionToken = null;
            Store = null;
            Manager = null;
            Device = null;
        }

        /// <summary>
        /// Attempt to silently reload the API session token using cached credentials.
        /// </summary>
        public async static void ReloadToken()
        {

            Console.WriteLine("Reload Login");

            APISessionToken = null;

            var l = await new Login() { Username = Username, Password = Password }.PostNoReload();

            if (l != null)
            {
                APISessionToken = ((Login)l).SessionToken;
                Console.WriteLine("ReloadedToken: {0}", APISessionToken);
            }
        }



    }
}
