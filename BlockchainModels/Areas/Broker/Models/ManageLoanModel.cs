using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BlockchainModels.Models;

namespace BlockchainModels.Areas.Broker.Models
{
    public class ManageLoanModel
    {
        public int id { get; set; } = 10;
        public BorrowerInfo borrowerInfo { get; set; } 
        public List<SupportedDocument> lstSupportedDocuments { get; set; }
    }
}