namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExpenseReimbursementCalculation")]
    public partial class ExpenseReimbursementCalculation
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
        public decimal? SF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Prorata { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? CAM { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? RET { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Insurance { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? AdminFee { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
    }

    public class FileTransaction
    {
        public string FileNo { get; set; }
        public string TransactionHash { get; set; }
    }
}
