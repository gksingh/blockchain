using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    public class DetailedOfferModel
    {
        public string LoanId { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public decimal? LoanAmountOffered { get; set; }
        public decimal? LoanRequest { get; set; }
        public decimal? LoanRequestSf { get; set; }
        public int PurposeId { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? ExistingDebt { get; set; }
        public int? LoanTypeId { get; set; }
        public int? IndexTypeId { get; set; }
        public Int64? Term { get; set; }
        public Int64? Amortization { get; set; }
        public DateTime? IndexDate { get; set; }
        public decimal? BaseRate { get; set; }
        public decimal? QuotedSpread { get; set; }
        public decimal? TotalInterestRate { get; set; }
        public DateTime? DateReqToFund { get; set; }
        public int? PrepaymentPenaltyTypeId { get; set; }
        public int? RecourseId { get; set; }
        public int? LockBoxRequirementId { get; set; }
        public int? SplitLoanId { get; set; }
        public string LienPosition { get; set; }
        public decimal? NoOfPropertiesSecuringLoan { get; set; }
        public int? DebtYeildId { get; set; }
        public string CrossColateralised { get; set; }
        public decimal? MaximumLTV { get; set; }
        public decimal? MinDSCRWithActualLoanConstant { get; set; }
        public decimal? MinDSCRWithStressedConstant { get; set; }
        public decimal? MaximumStressedLTV { get; set; }

        public string PropertyName { get; set; }
        public int? PropertyTypeId { get; set; }
        public string PropertySubType { get; set; }
        public int? TenancyType { get; set; }
        public string StreetAddress { get; set; }
        public string CountryId { get; set; }
        public string PropStateId { get; set; }
        public string PropCityId { get; set; }
        public string ZipCode { get; set; }
        public int? YearBuilt { get; set; }
        public string YearLastRenovated { get; set; }
        public string NetRentableArea { get; set; }
        public decimal? LandArea { get; set; }
        public int? NumberOfBuildings { get; set; }
        public int? NumberOfStories { get; set; }
        public int? NumberOfElevators { get; set; }
        public int? ActualTotalParkingSpaces { get; set; }
        public string PropertyManagement { get; set; }
        public decimal? CurrentCashEquity { get; set; }
        public int? ConstructionTypeId { get; set; }
        public int? OwnershipInterestId { get; set; }
        public int? PurchasedDevelopedId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? PropertyPurchasePrice { get; set; }
        public DateTime? LandPurchaseDate { get; set; }
        public decimal? LandPurchasePrice { get; set; }
        public DateTime? PropertyDevelopmentDate { get; set; }
        public decimal? PropertyDevelopmentCost { get; set; }
        public decimal? ConstructionRenovationCosts { get; set; }
        public int? RailServedId { get; set; }
        public int? NumberOfLoadingDockHigh { get; set; }
        public int? NumberOfLoadingDockGradeLevel { get; set; }
        public string ClearHeight { get; set; }
    }
}
