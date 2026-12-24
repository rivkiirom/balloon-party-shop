using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
   public class OrdersDetail
    {
        public int ID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Amount { get; set; }

        public OrdersDetail()
        {

        }
        public OrdersDetail( int productID, int amount)
        {
            ProductID = productID;
            Amount = amount;
        }
        public OrdersDetail(int orderID, int productID, int amount)
        {
            OrderID = orderID;
            ProductID = productID;
            Amount = amount;
        }

        public static DAL.OrdersDetail ConvertOrderToDAL(DTO.OrdersDetail ordersDetail)
        {
            return new DAL.OrdersDetail()
            {
                OrderID = ordersDetail.OrderID,
                ProductID = ordersDetail.ProductID,
                Amount = ordersDetail.Amount,
            };
        }
        public static  OrdersDetail ConvertOrderToDTO(DAL.OrdersDetail ordersDetail)
        {
            return new OrdersDetail()
            {
                OrderID=ordersDetail.OrderID,
                Amount=ordersDetail.Amount,
                ProductID=ordersDetail.ProductID,
            };
        }
  
    }
}
