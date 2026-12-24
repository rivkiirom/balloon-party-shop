using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class Product
    {
        public int ID { get; set; }
        public double Size { get; set; }
        public double Price { get; set; }
        public int ProductTypeID { get; set; }
        public string ProductName { get; set; }

        public Product()
         {

         }
        public Product(double size, double price, int productTypeID,string productName)
        {
            ProductName = productName;
            ProductTypeID = productTypeID;
            Size = size;
            Price = price;
        }
        public Product(int id,  double size, double price ,int productTypeID, string productName)
         {
             ID = id;
             ProductTypeID = productTypeID;
             Size = size;
             Price = price;
            ProductName = productName;
         }

        public static Product ConvertOrderDTO(DAL.Product product)
        {

            return new Product()
            {
                ID=product.ID,
                Price=product.Price,
                Size=product.Size,
                ProductName=product.ProductName,
                ProductTypeID=(int)product.ProductTypeID
            };
        }
    }
}
