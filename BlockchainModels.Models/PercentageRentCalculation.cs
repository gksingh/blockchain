namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PercentageRentCalculation")]
    public partial class PercentageRentCalculation
    {
        public int Id { get; set; }

        public bool? IsBlockchainSaved { get; set; }

        public string FileNo { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }

        public string TransactionHash { get; set; }

        [StringLength(50)]
        public string Tenant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PerRentApplicable { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ActualSale { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? BreakEven { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PerRent { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? ActualPerRent { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
