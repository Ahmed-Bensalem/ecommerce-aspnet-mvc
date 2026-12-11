using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models;

public enum OrderStatus
{
    [Display(Name = "En attente")] Pending,
    [Display(Name = "Payée")] Paid,
    [Display(Name = "Expédiée")] Shipped,
    [Display(Name = "Livrée")] Delivered,
    [Display(Name = "Annulée")] Cancelled
}

public enum PaymentMethod
{
    [Display(Name = "Paiement à la livraison")] CashOnDelivery,
    [Display(Name = "Carte bancaire")] Card
}

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }

    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }

    public string ShippingFullName { get; set; } = "";
    public string ShippingPhone { get; set; } = "";
    public string ShippingAddress { get; set; } = "";
    public string ShippingCity { get; set; } = "";
    public string ShippingPostalCode { get; set; } = "";

    // Null until the invoice email actually goes out.
    public DateTime? InvoiceSentAt { get; set; }

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public int Id { get; set; }

    // Copied at purchase time so old orders don't change if the product does.
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    // Nullable so deleting a product doesn't wipe order history.
    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}
