using FlexPOS.Core.Constants;
using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.Orders.Models;
using FlexPOS.Services.Products;
using FlexPOS.Services.Products.Models;
using FlexPOS.Services.Rules;
using FlexPOS.Shared.Helpers;
using System.Linq;

namespace FlexPOS.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IRepo<Order> _orderRepos;
        private readonly IRuleService _ruleService;
        private readonly IProductService _productService;

        public OrderService(IRepo<Order> orderRepos, IRuleService ruleService, IProductService productService)
        {
            _orderRepos = orderRepos ?? throw new ArgumentNullException(nameof(orderRepos));
            _ruleService = ruleService ?? throw new ArgumentNullException(nameof(ruleService));
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        }


        public void AddItem(Guid orderId, OrderItem item)
        {
            var order = GetById(orderId);
            item.OrderId = orderId;
            //order.OrderItems.Add(item);
            _orderRepos.Update(order);
        }

        public void ApplyPromotion(Guid orderId, ApplyPromotion applyPromotion)
        {
            var order = GetById(orderId);   
            order.ApplyPromotion(applyPromotion.PromotionCodeId, AmountHelpers.CalculateDiscountAmount(order.TotalAmount, applyPromotion.DiscountRate));
            _orderRepos.Update(order);
        }

        public Order Calculate(Guid orderId)
        {
            var order = GetById(orderId);
            order.CalculateTotals();
            _orderRepos.Update(order);
            return order;
        }

        public Order CreateOrder(CreateOrder createOrder)
        {
            var order = new Order(createOrder.TenantId, createOrder.ServerId, createOrder.POSId, createOrder.orderType, paymentMethod: createOrder.paymentMethod);
            _orderRepos.Add(order);
            return order;
        }

        public IEnumerable<Order> Filter(Func<Order, bool> predicate)
        {
            return _orderRepos.Filter(predicate);
        }

        public IEnumerable<Order> GetAll()
        {
            return _orderRepos.GetAll();
        }

        public Order GetById(Guid orderId)
        {
           return _orderRepos.GetFirstOrDefault(x => x.Id == orderId) ??
                throw new ArgumentException("Order not found", nameof(orderId));
        }

        public void Pay(Guid orderId)
        {
            var order = GetById(orderId);
            order.Status = "completed";
            _orderRepos.Update(order);
            HandlePay(order);
        }

        public void RemoveItem(Guid orderId, OrderItem item)
        {
            var order = GetById(orderId);
            //order.OrderItems.Remove(item);
            _orderRepos.Update(order);
        }

        private void HandlePay(Order order)
        {
            //if (_ruleService.IsEnabled(order.TenantId, RuleCodes.STOCKENABLED))
            //{
            //    var groups = order.OrderItems.Select(x => new { PID = x.ProductId, Q = x.Quantity });

            //    var products = _productService.Filter(x => groups.Select(x => x.PID).Contains(x.Id)).ToList();

            //    foreach (var product in products)
            //    {
            //        _productService.Update(new UpdateProduct { StockQuantity = product.StockQuantity - groups.First(x => x.PID == product.Id).Q });
            //    }
            //}
        }
    }
}
