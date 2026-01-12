using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainModels.Models
{
    [Table("PropertyInformation")]
    public class PropertyInformation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [StringLength(100)]
        public string FileNo { get; set; }

        [StringLength(255)]
        public string PropertyName { get; set; }

        public int? PropertyTypeId { get; set; }

        [StringLength(255)]
        public string PropertySubType { get; set; }

        public int? TenancyType { get; set; }

        public string StreetAddress { get; set; }

        public string CountryId { get; set; }

        public string StateId { get; set; }

        public string CityId { get; set; }

        [StringLength(20)]
        public string ZipCode { get; set; }

        public int? YearBuilt { get; set; }

        [StringLength(10)]
        public string YearLastRenovated { get; set; }

        [StringLength(20)]
        public string NetRentableArea { get; set; }

        public decimal? LandArea { get; set; }

        public int? NumberOfBuildings { get; set; }

        public int? NumberOfStories { get; set; }

        public int? NumberOfElevators { get; set; }

        public int? ActualTotalParkingSpaces { get; set; }

        [StringLength(200)]
        public string PropertyManagement { get; set; }

        public decimal? CurrentCashEquity { get; set; }

        public int? ConstructionTypeId { get; set; }

        public int? OwnershipInterestId { get; set; }

        public int? PurchasedDevelopedId { get; set; }

        [Column(TypeName = "date")]
        public DateTime? PurchaseDate { get; set; }

        public decimal? PurchasePrice { get; set; }

        [Column(TypeName = "date")]
        public DateTime? LandPurchaseDate { get; set; }

        public decimal? LandPurchasePrice { get; set; }

        [Column(TypeName = "date")]
        public DateTime? PropertyDevelopmentDate { get; set; }

        public decimal? PropertyDevelopmentCost { get; set; }

        public decimal? ConstructionRenovationCosts { get; set; }

        public int? RailServedId { get; set; }

        public int? NumberOfLoadingDockHigh { get; set; }

        public int? NumberOfLoadingDockGradeLevel { get; set; }

        [StringLength(20)]
        public string ClearHeight { get; set; }

        [StringLength(100)]
        public string MarketIdentification { get; set; }

        [StringLength(100)]
        public string SubmarketIdentification { get; set; }

        [StringLength(255)]
        public string Source { get; set; }

        [StringLength(255)]
        public string MSA { get; set; }

        public decimal? SubMarketVacancy { get; set; }

        public decimal? SubjectVacancy { get; set; }

        public decimal? UnderwrittenVacancy { get; set; }

        public decimal? AppraisalVacancy { get; set; }

        public decimal? SubmarketRentalRate { get; set; }

        public decimal? SubjectRentalRate { get; set; }

        public decimal? UnderwrittenRentalRate { get; set; }

        public decimal? AppraisalRentalRate { get; set; }

        public string MarketDescription { get; set; }

        public string BrokerCommentary { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string TransactionHash { get; set; }
        public string BlockHash { get; set; }
        public int? BlockId { get; set; }
        public bool? IsBlockChainSaved { get; set; }

        public string Status { get; set; }

    }
}
