namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ValuationMatrix")]
    public partial class ValuationMatrix
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string ValuationName { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? AppraisalValue { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UnderwrittenValue { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? RatingAgency { get; set; }
    }
}
