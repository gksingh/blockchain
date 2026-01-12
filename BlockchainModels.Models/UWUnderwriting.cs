namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UWUnderwriting")]
    public partial class UWUnderwriting
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public bool IsBlockChainSaved { get; set; }

        public string FileNo { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }

        public string TransactionHash { get; set; }

        [StringLength(255)]
        public string PropertyName { get; set; }

        [StringLength(500)]
        public string PropertyAddress { get; set; }

        [StringLength(255)]
        public string City { get; set; }

        public int? PropertyType { get; set; }

        public int? TenancyType { get; set; }

        public int? YearBuilt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NetRentableSqFt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? RecommendedLoan { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ActualDscronCFBDS { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ActualLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ReqMinDSCR { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ReqMaxLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanMinDSCR { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanMaxLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWgrossRent { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWOperatingExpenses { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWVacancy { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWReplacementReserve { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWTILC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWNOI { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UWNCF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UnderwrittenValue { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UnderwrittenValuepsf { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UnderwrittenCapRate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? CFBDSReqMinDSCR { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanBalMaturity { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanBalMaturitypsf { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LTVMaturity { get; set; }

        public int? LoanPurpose { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ExistingDebt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PurchasePrice { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ProposedClosingDate { get; set; }

        [StringLength(100)]
        public string BorrowerContact { get; set; }

        public string Phone { get; set; }
        public int? Term { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Amortization { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IndexType { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? QuotedSpread { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? TotalInterestRate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MaxInterestRate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MinDSCR { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
