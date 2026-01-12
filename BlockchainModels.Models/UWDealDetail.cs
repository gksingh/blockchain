namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UWDealDetail")]
    public partial class UWDealDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public bool IsBlockChainSaved { get; set; }

        [StringLength(100)]
        public string FileNo { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }

        public string TransactionHash { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanRequest { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanRequestSf { get; set; }

        public int? PurposeId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PurchasePrice { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ExistingDebt { get; set; }

        public int? LoanTypeId { get; set; }

        public int? IndexTypeId { get; set; }

        public long? Term { get; set; }

        public long? Amortization { get; set; }

        [Column(TypeName = "date")]
        public DateTime? IndexDate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? BaseRate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? QuotedSpread { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? TotalInterestRate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateReqToFund { get; set; }

        public int? PrepaymentPenaltyTypeId { get; set; }

        public int? RecourseId { get; set; }

        public int? LockBoxRequirementId { get; set; }

        public int? SplitLoanId { get; set; }

        [StringLength(50)]
        public string LienPosition { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NoOfPropertiesSecuringLoan { get; set; }

        public int? DebtYeildId { get; set; }

        [StringLength(50)]
        public string CrossColateralised { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MaximumLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MinDSCRWithActualLoanConstant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MinDSCRWithStressedConstant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MaximumStressedLTV { get; set; }

        [StringLength(50)]
        public string Originator { get; set; }

        [StringLength(50)]
        public string OriginatorOffice { get; set; }

        [StringLength(50)]
        public string Broker { get; set; }

        [StringLength(50)]
        public string BrokerageCompany { get; set; }

        public int? CityId { get; set; }

        public int? StateId { get; set; }

        public long? PhoneNumber { get; set; }

        public long? FaxNumber { get; set; }

        [StringLength(200)]
        public string DealName { get; set; }

        [StringLength(50)]
        public string LeadUnderwriter { get; set; }

        public int? TrusteeLoanNumber { get; set; }

        public int? ProspectusLoanId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanMinDSCR { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanStressedDSCR { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanMaxLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LoanStressedLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? StressedConstant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? StressedLTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? DebtServiceAtStressedConstant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? FinalLoanAmount { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ActualLoanConstant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? AnnualDebtService { get; set; }

        public string TransactionSummary { get; set; }

        public string StrenghtAndWeakness { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NCFAppraisal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NCFUnderwritten { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NCFRatingAgency { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NOIAppraisal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NOIUnderwritten { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NOIratingAgency { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? CapRateAppraisal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? CapRateUnderwritten { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? CapRateRatingAgency { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ValueAppraisal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ValueUnderwritten { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ValueRatingAgency { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ValpsfAppraisal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Valpsfunderwritten { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ValpsfRatingAgency { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? FinalConcludedValue { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LTV { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? DSCRAtActualConstant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? DSCRAtStressedConstant { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

    }
}
