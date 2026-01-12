using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    public class EntityLoanApplicationsOffers
    {
        public Int64 id { get; set; }
        public int? LoanApplicationId { get; set; }
        public string BorrowerName { get; set; }
        public string PropertyName { get; set; }
        public decimal? LoanAmountRequested { get; set; }
        public decimal? LoanAmountOffered { get; set; }
        public string LenderName { get; set; }
        public Int16? Status { get; set; }
        public Int16? Action { get; set; }
        public int CreatedBy { get; set; }
        // [DataType(DataType.EmailAddress)]
        //public string Contact { get; set; }
        

    }
}
