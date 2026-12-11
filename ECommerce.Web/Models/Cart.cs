namespace ECommerce.Web.Models;

public class Cart
{
    public int Id { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public decimal Total => Items.Sum(i => i.LineTotal);
    public int ItemCount => Items.Sum(i => i.Quantity);
}

public class CartItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }

    public int CartId { get; set; }
    public Cart? Cart { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public decimal LineTotal => (Product?.Price ?? 0) * Quantity;
}
