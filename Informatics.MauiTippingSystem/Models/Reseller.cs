using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Reseller")]
public class Reseller
{

        [Key]
        [Column("ResellerID")]
        public int ResellerId { get; set; }

        [Column("ResellerName")]
        [MaxLength(100)]
        public required string ResellerName { get; set; }

        [Column("ResellerAddress")]
        [MaxLength(200)]
        public required string ResellerAddress { get; set; }

        public virtual ICollection<Order>? Orders { get; set; }

}
