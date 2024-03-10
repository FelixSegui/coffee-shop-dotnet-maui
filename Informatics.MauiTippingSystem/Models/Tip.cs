using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiTippingSystem.Models;

[Table("Tip")]
public class Tip
{

    [Key]
    [Column("TipID")]
    public int TipId { get; set; }

    [ForeignKey("CustomerId")]
    public int CustomerId { get; set; }

    [ForeignKey("FarmId")]
    public int FarmId { get; set; }

    [Column("TipAmount")]
    public decimal TipAmount { get; set; }

    public virtual Customer Customer { get; set; }
    public virtual Farm Farm { get; set; }
    
    public virtual ICollection<Order> Orders { get; set; }


}
