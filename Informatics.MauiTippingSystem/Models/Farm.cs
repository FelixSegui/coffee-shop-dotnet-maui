using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Farm")]
public class Farm
{
    [Key]
    [Column("FarmId")]
    public int FarmId { get; set; }

    [Column("FarmName")]
    [MaxLength(100)]
    public required string FarmName { get; set; }

    [Column("FarmAddress")]
    [MaxLength(100)]
    public required string FarmAddress { get; set; }

    [Column("TotalTip")]
    public decimal? TotalTip { get; set; }

    public virtual ICollection<Product> Products { get; set; }

}

