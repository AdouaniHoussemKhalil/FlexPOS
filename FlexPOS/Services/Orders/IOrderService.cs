using FlexPOS.Core.Entites;
using FlexPOS.Core.Enums;
using FlexPOS.Services.Orders.Models;

namespace FlexPOS.Services.Orders
{
    public interface IOrderService
    {
        Order CreateOrder(CreateOrder createOrder);
        void AddItem(Guid orderId, OrderItem item);
        void RemoveItem(Guid orderId, OrderItem item);
        void ApplyPromotion(Guid orderId, ApplyPromotion applyPromotion);
        Order Calculate(Guid orderId);
        void Pay(Guid orderId);
        Order GetById(Guid orderId);
        IEnumerable<Order> GetAll();
        IEnumerable<Order> Filter(Func<Order, bool> predicate);
    }

}
