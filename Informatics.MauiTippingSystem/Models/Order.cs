using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Order")]
public class Order
{

    [Key]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("ResellerId")]
    public int ResellerId { get; set; }

    [Column("TipAmount")]
    public decimal? TipAmount { get; set; }

    [ForeignKey("CustomerId")]
    public virtual required Customer Customer { get; set; }

    [ForeignKey("ResellerId")]
    public virtual required Reseller Reseller { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; }

    public Order()
    {
        OrderProducts = new HashSet<OrderProduct>();
    }

}




