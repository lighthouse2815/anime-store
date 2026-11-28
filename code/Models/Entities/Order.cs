using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Models;

[Index(nameof(Status), nameof(CreatedAt))]
[Index(nameof(CustomerId), nameof(CreatedAt))]
public class Order
{
    public Guid Id { get; set; }
    public Guid? CustomerId { get; set; }

    [Required, StringLength(150)] 
    public string CustomerName { get; set; } = "";
    [Required, StringLength(30)] 
    public string CustomerPhone { get; set; } = "";
    [StringLength(2000)] 
    public string DeliveryAddress { get; set; } = "";

    [StringLength(1000)] 
    public string Note { get; set; } = "";

    public FulfillmentMethod Fulfillment { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public Guid? DrinkId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Drink? Drink { get; set; }

    [Required, StringLength(250)] 
    public string DrinkName { get; set; } = "";

    [Precision(12, 0)]
    public decimal UnitPrice { get; set; }
    
    public int Quantity { get; set; }
}

public enum OrderStatus { New, Preparing, Completed, Cancelled }

public enum FulfillmentMethod { Pickup, Delivery }
