using ECommerce.Orders.Models;
using ECommerce.Orders.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Orders.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Route("orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            var created = await _orderService.CreateOrder(order);
            return Ok(created);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _orderService.GetOrder(id);
            return order == null ? NotFound() : Ok(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _orderService.GetOrders();
            return Ok(orders);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            await _orderService.UpdateOrderStatus(id, status);
            return NoContent();
        }
    }
}
