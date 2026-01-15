using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swizzl_POS.Utils
{
    /// <summary>
    /// Small value object representing a localization (display title and code).
    /// </summary>
    public class Locale
    {
        /// <summary>Human friendly name for the locale.</summary>
        public String Title { get;   set; }
        /// <summary>Locale code e.g. "en-US".</summary>
        public String Code { get;   set; }

        public Locale(String title, String code)
        {
            Title = title;
            Code = code;
        }
    }
}
