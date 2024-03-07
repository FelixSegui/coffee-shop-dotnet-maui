using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Farm")]
public class Farm
{

 [Key]
    [Column("FarmID")]
    public int FarmId { get; set; }

    [Column("FarmName")]
    [MaxLength(100)]
    public string FarmName { get; set; }

    [Column("FarmAddress")]
    [MaxLength(100)]
    public string FarmAddress { get; set; }

    public virtual ICollection<ProductFarm> FarmProducts { get; set; }

}

