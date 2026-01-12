using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Common
{
    public class MultiChainSettings
    {
        public string FromAddress { get; set; }
        public string ToAddress { get; set; }
        public string Hostname { get; set; }
        public string Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ChainName { get; set; }
        public string BurnAddress { get; set; }
        public string RootNodeAddress { get; set; }

    }
}
