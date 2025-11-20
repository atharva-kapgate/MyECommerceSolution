using ECommerce.Orders.Models;

namespace ECommerce.Orders.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrder(Order order);
        Task<Order?> GetOrder(int id);
        Task<IEnumerable<Order>> GetOrders();
        Task UpdateOrderStatus(int id, string status);
    }
}
