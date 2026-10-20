using UTB.Eshop.Application.Abstraction;
using UTB.Eshop.Domain.Entities;
using UTB.Eshop.Domain.Entities.Interfaces.Repository;

namespace UTB.Eshop.Application.Implementation
{
    public class OrderCartService : IOrderCartService
    {
        IOrderRepository _orderRepository;
        IProductRepository _productRepository;

        public OrderCartService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }


        public double AddOrderItem(List<OrderItem> orderItems, int productId)
        {
            //get product which should be added to cart/session
            Product? product = _productRepository.GetById(productId);

            double priceToAdd = 0;
            if (product != null)
            {
                //find the order item with the ProductID (if exists)
                OrderItem? orderItemInList = orderItems.FirstOrDefault(oi => oi.ProductID == product.Id);

                //if there is order item with ProductID, increase amount and price, otherwise, add new OrderItem
                if (orderItemInList != null)
                {
                    ++orderItemInList.Amount;
                    orderItemInList.Price += product.Price;
                }
                else
                {
                    //create order item with connected product and add it to the list
                    OrderItem orderItem = new OrderItem()
                    {
                        ProductID = product.Id,
                        Product = product,
                        Amount = 1,
                        Price = product.Price
                    };

                    orderItems.Add(orderItem);
                }

                //increase the total price and set it to the session
                priceToAdd += product.Price;
            }

            //return total price
            return priceToAdd;
        }


        public bool ApproveOrder(List<OrderItem> orderItems, int userId)
        {
            if (orderItems != null)
            {

                //recalculate total price (just to be sure; the total price is in the session too and the value should be same)
                double totalPriceCheck = 0;
                orderItems.ForEach(orderItem => totalPriceCheck += orderItem.Product.Price * orderItem.Amount);

                //reference to the product must be null; otherwise, it tries to add it to the database again
                orderItems.ForEach(orderItem => orderItem.Product = null);

                //create new order and connect it with the list of the order items
                Order order = new Order()
                {
                    OrderNumber = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                    TotalPrice = totalPriceCheck,
                    OrderItems = orderItems,
                    UserId = userId
                };



                //We can add just the order; connected order items will be added automatically to the database.
                _orderRepository.Add(order);


                //success
                return true;

            }


            //failure
            return false;
        }

    }
}

