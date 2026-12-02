using GameStore.Models;
namespace GameStore.Repositories
{
    public interface IOrderRepository
    {
        void SaveOrder(Order order);
        IEnumerable<Order> GetAllOrders();
    }
}
