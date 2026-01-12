namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RentRoll")]
    public partial class RentRoll
    {
        public int Id { get; set; }

        public bool? IsBlockchainSaved { get; set; }

        public string FileNo { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }

        public string TransactionHash { get; set; }

        [StringLength(50)]
        public string TenantName { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Unit { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MLA { get; set; }

        [StringLength(50)]
        public string TenantStatus { get; set; }

        [Column(TypeName = "date")]
        public DateTime TenantStartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? LeaseMaturity { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? OrigTermYears { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? TermBalYears { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NetRentableSF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? GrossAnnualeRent { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? BaseRentpsf { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PerOfTotalSqFt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PerOfTotalIncome { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? AnnualExpenseRecovery { get; set; }

        [StringLength(50)]
        public string RenewalOptions { get; set; }

        [StringLength(50)]
        public string CreditRating { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
