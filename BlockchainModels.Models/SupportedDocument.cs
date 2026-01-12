namespace BlockchainModels.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    [Table("SupportedDocuments")]
    public partial class SupportedDocument
    {
        public int Id { get; set; }

        public bool IsBlockChainSaved { get; set; }

        public int BorrowerId { get; set; }

        public string FileNo { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }
        
        public string TransactionHash { get; set; }

        public string DocumentFile { get; set; }

        [StringLength(200)]
        public string DocumentName { get; set; }

        public int? UploadedBy { get; set; }

        public DateTime? UploadedDate { get; set; }

        public string Comments { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }
        [NotMapped]
        public string CreatedAtString { get; set; }
    }
}
