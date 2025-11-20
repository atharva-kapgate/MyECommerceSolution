using ECommerce.Orders.Context;
using ECommerce.Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Orders.Services
{
    public class OrderService : IOrderService
    {
        private readonly OrdersDbContext _context;

        public OrderService(OrdersDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrder(Order order)
        {
            // Ensure items are linked to the order
            foreach (var item in order.Items)
            {
                item.Order = order;
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> GetOrder(int id) =>
            await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);

        public async Task<IEnumerable<Order>> GetOrders() =>
            await _context.Orders.Include(o => o.Items).ToListAsync();

        public async Task UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
        }
    }
}
