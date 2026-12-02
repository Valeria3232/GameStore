using GameStore.Data;
using GameStore.Models;
namespace GameStore.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context) { _context = context; }
        public void SaveOrder(Order order) { _context.Orders.Add(order); _context.SaveChanges(); }
        public IEnumerable<Order> GetAllOrders() => _context.Orders.ToList();
    }
}