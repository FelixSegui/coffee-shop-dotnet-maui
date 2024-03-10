using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Customer")]
public class Customer
{

    [Key]
    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [Column("CustomerName")]
    [MaxLength(100)]
    public string CustomerName { get; set; }

    [Column("CustomerEmail")]
    [MaxLength(100)]
    public string CustomerEmail { get; set; }

        public virtual ICollection<Order> Orders { get; set; }


}
