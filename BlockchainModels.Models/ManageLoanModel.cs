using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    public class ManageLoanModel
    {
        public BorrowerInfo borrowerInfo { get; set; }
        public List<SupportedDocument> lstSupportedDocuments { get; set; }
    }
}
