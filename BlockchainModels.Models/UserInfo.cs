using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    [Table("User")]
    public class UserInfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [StringLength(50)]
        [Required]
        public string UserName { get; set; }

        [DefaultValue(0)]
        public int UserType { get; set; }

        [Required]
        public string Password { get; set; }

        //[NotMapped]
        //[Compare("Password")]
        //public string ConfirmPassword { get; set; }

        [Required]
        public int? EmployeeId { get; set; }

        [StringLength(50)]
        [Required]
        [EmailAddress]
        public string EmailId { get; set; }

        [Required]
        public int? Department { get; set; }

        [Required]
        public decimal OfficePhone { get; set; }

        [Required]
        public decimal Mobile { get; set; }

    }
}
