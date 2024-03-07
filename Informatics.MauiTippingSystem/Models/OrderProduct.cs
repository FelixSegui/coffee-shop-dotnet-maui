using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("OrderProduct")]
public class OrderProduct
{

    [Key]
    [Column("OrderIdProductId")]
    public int OrderIdProductId { get; set; }

    [ForeignKey("OrderId")]
    public int OrderId { get; set; }

    [ForeignKey("ProductId")]
    public int ProductId { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    public virtual Order Order { get; set; }
    public virtual Product Product { get; set; }

}
