using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
   public class Order
   {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        public bool IsSent { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public System.DateTime Datetime { get; set; }
        public Order()
        {

        }

        public Order( int CustomerID,string City , string Address,DateTime Datetime)
        {
            this.Datetime = Datetime;
            this.CustomerID = CustomerID;
            this.Address = Address;
            this.City = City;
        }
        public Order( int Id ,int CustomerID ,bool IsSent ,string City , string Address)
        {
            this.ID = Id;
            this.CustomerID = CustomerID;
            this.IsSent = IsSent;
            this.Address = Address;
            this.City = City;
        }
 
        public static DAL.Order ConvertOrderToDAL(Order order)
        {
            
            return new DAL.Order()
            { 
            Datetime=order.Datetime,
            CustomerID = order.CustomerID,
            Address = order.Address,
            City = order.City,
            };
        }
        public static Order ConvertOrderToDTO(DAL.Order order)
        {
            return new Order()
            {
                Datetime=order.Datetime,
                CustomerID = order.CustomerID,
                ID= order.ID,
                Address = order.Address,
                City = order.City,
            };
        }
        
    }
}
