using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("ProductFarm")]
public class ProductFarm
{

    [Key]
    [Column("ProductIdFarmId")]
    public int ProductIdFarmId { get; set; }

    [ForeignKey("ProductId")]
    public int ProductId { get; set; }

    [ForeignKey("FarmId")]
    public int FarmId { get; set; }

    public virtual Product Product { get; set; }
    public virtual Farm Farm { get; set; }

}
