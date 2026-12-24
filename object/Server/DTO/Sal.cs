using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DTO
{
  public  class Sal
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Amount { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Color { get; set; }
        public string Description { get; set; }
        public DateTime Datetime { get; set; }

        public Sal()
        {

        }

        public Sal(int productID, string productName, int amount, string address, string city,  string description, DateTime datetime)
        {
            ProductID = productID;
            ProductName = productName;
            Amount = amount;
            Address = address;
            City = city;
            
            Description = description;
            Datetime = datetime;
        }
        public Sal( string productName,int productID, int amount, string address, string city, string color, DateTime datetime)
        {
            ProductID = productID;
            ProductName = productName;
            Amount = amount;
            Address = address;
            City = city;
            this.Color = color;
            Datetime = datetime;
        }
    }
}
