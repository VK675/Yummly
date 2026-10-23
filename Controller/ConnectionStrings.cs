using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Yummly.Controller
{
     class ConnectionStrings
    {
        public static string ConnStr
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["Yummly.Properties.Settings.ConnStr"].ConnectionString;
            }
        }

        public static string MySql
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["Yummly.MySql"].ConnectionString;
            }
        }
    }
}
