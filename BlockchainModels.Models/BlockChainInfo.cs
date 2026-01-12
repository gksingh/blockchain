using BlockchainModels.MultiChain.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
   public class BlockChainInfo
    {
        public string fileNo { get; set; }
        public string heading { get; set; }
        public string blockHash { get; set; }
        public string txid { get; set; }
        public BlockResponse blockResponse { get; set; }
    }
}
