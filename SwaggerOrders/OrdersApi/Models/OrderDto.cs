using System.ComponentModel.DataAnnotations;

namespace OrdersApi.Models;

/// <summary>
/// Contains the order details accepted by the API.
/// </summary>
public class OrderDto
{
    /// <summary>
    /// Gets or sets the customer's name.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ordered product name.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ordered quantity.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the price of one product.
    /// </summary>
    [Range(0.01, 999999999)]
    public decimal UnitPrice { get; set; }
}
