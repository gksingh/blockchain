using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Controllers
{
    public static class AppSettings
    {

        public static string FromAddress
        {
            get
            {
                return Setting<string>("FromAddress");
            }
        }
        public static string ToAddress
        {
            get
            {
                return Setting<string>("ToAddress");
            }
        }
        public static string Hostname
        {
            get
            {
                return Setting<string>("Hostname");
            }
        }
        public static string Port
        {
            get
            {
                return Setting<string>("Port");
            }
        }
        public static string Username
        {
            get
            {
                return Setting<string>("Username");
            }
        }
        public static string Password
        {
            get
            {
                return Setting<string>("Password");
            }
        }
        public static string ChainName
        {
            get
            {
                return Setting<string>("ChainName");
            }
        }
        public static string BurnAddress
        {
            get
            {
                return Setting<string>("BurnAddress");
            }
        }
        public static string RootNodeAddress
        {
            get
            {
                return Setting<string>("RootNodeAddress");
            }
        }

        private static T Setting<T>(string name)
        {
            string value = ConfigurationManager.AppSettings[name];

            if (value == null)
            {
                throw new Exception(String.Format("Could not find setting '{0}',", name));
            }

            return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
        }
    }
}
