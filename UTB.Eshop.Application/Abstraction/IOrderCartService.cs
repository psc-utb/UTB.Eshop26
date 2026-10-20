using UTB.Eshop.Domain.Entities;

namespace UTB.Eshop.Application.Abstraction
{
    public interface IOrderCartService
    {
        double AddOrderItem(List<OrderItem> orderItems, int productId);
        bool ApproveOrder(List<OrderItem> orderItems, int userId);
    }
}

