using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    public class BlockchainLog
    {       
        public string fileNo { get; set; }
        public List<BorrowerInfo> lstBorrowerInfo { get; set; }
        public List<PropertyInformation> lstPropertyInformation { get; set; }
        public List<SupportedDocument> lstSupportedDocument { get; set; }
        public List<UWDealDetail> lstUWDealDetail { get; set; }
        public List<UWUnderwriting> lstUWUnderwriting { get; set; }
        public List<UnderwritingIncome> lstUnderwritingIncome { get; set; }
        public List<RentRoll> lstRentRoll { get; set; }
        public List<ExpenseReimbursementCalculation> lstExpenseReimbursementCalculation { get; set; }        
    }
}
