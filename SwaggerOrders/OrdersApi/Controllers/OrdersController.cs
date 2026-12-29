using Microsoft.AspNetCore.Mvc;
using OrdersApi.Models;

namespace OrdersApi.Controllers;

/// <summary>
/// Provides endpoints for managing orders.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private static readonly List<Order> Orders = [];
    private static int _nextId = 1;

    /// <summary>
    /// Gets all orders.
    /// </summary>
    /// <returns>The list of orders.</returns>
    /// <response code="200">Returns all orders.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Order>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Order>> GetAll()
    {
        return Ok(Orders);
    }

    /// <summary>
    /// Gets an order by its identifier.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <returns>The requested order.</returns>
    /// <response code="200">Returns the order.</response>
    /// <response code="404">The order was not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Order> GetById(int id)
    {
        var order = Orders.Find(order => order.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    /// <summary>
    /// Creates an order.
    /// </summary>
    /// <param name="orderDto">The order details.</param>
    /// <returns>The created order.</returns>
    /// <response code="201">Returns the created order.</response>
    /// <response code="400">The order details are invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Order> Create(OrderDto orderDto)
    {
        var order = new Order
        {
            Id = _nextId++,
            CustomerName = orderDto.CustomerName,
            ProductName = orderDto.ProductName,
            Quantity = orderDto.Quantity,
            UnitPrice = orderDto.UnitPrice
        };

        Orders.Add(order);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>
    /// Updates an existing order.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="orderDto">The updated order details.</param>
    /// <response code="204">The order was updated.</response>
    /// <response code="400">The order details are invalid.</response>
    /// <response code="404">The order was not found.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, OrderDto orderDto)
    {
        var order = Orders.Find(order => order.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        order.CustomerName = orderDto.CustomerName;
        order.ProductName = orderDto.ProductName;
        order.Quantity = orderDto.Quantity;
        order.UnitPrice = orderDto.UnitPrice;

        return NoContent();
    }

    /// <summary>
    /// Deletes an order.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <response code="204">The order was deleted.</response>
    /// <response code="404">The order was not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var order = Orders.Find(order => order.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        Orders.Remove(order);

        return NoContent();
    }
}
