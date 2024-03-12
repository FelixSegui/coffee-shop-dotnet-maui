using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Models;

public class OrderProduct
{
    public int OrderId { get; set; }
    public virtual required Order Order { get; set; }

    public int ProductId { get; set; }
    public virtual required Product Product { get; set; }

}



