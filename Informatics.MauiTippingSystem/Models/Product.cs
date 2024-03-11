using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Product")]
public class Product
{

[Key]
[Column("ProductID")]
public int ProductId { get; set; }

[Column("ProductName")]
[MaxLength(100)]
public required string ProductName { get; set; }

[Column("ProductPrice")]
public Decimal ProductPrice { get; set; }

[Column("ProductInfo")]
[MaxLength(500)]
public string ProductInfo { get; set; }
    public virtual ICollection<ProductFarm> FarmProducts { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; }

}
