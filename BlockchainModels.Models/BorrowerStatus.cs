using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    [Table("BorrowerStatus")]
    public class BorrowerStatus
    {
        [Key]
        public Int64 RowId { get; set; }
        public int Id { get; set; }

        public bool IsBlockChainSaved { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }

        public string TransactionHash { get; set; }

        [StringLength(50)]

        public string BorrowerName { get; set; }

        public string TinSecurityNo { get; set; }

        [StringLength(50)]
        public string BorrowerType { get; set; }

        [StringLength(500)]
        public string BorrowerEmail { get; set; }


        [StringLength(500)]
        public string BorrowersAddress { get; set; }

        public decimal? LoanAmountRequested { get; set; }

        [StringLength(500)]
        public string PropertyName { get; set; }

        [StringLength(500)]
        public string PropertyType { get; set; }

        [StringLength(500)]
        public string StreetAddress { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(50)]
        public string State { get; set; }

        public int? ZipCode { get; set; }

        public int? YearBuilt { get; set; }

        public int? LandArea { get; set; }

        public DateTime? CreatedAt { get; set; }
      
        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        [StringLength(100)]
        public string FileNo { get; set; }

        [StringLength(500)]
        public string FilePath { get; set; }

        public string Status { get; set; }

        public string UserName { get; set; }

        public string BankerEmail { get; set; }
        public decimal? FinalLoanAmount { get; set; }
        public int? UserID { get; set; }
        

    }
}
