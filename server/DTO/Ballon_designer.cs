using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class Ballon_designer : Product
    {
        public int Id { get; set; }
        public int ProductID { get; set; }
        public string Description { get; set; }
        public string EventType { get; set; }
        public Ballon_designer()
        {
            
        }
        public Ballon_designer(double size, double price,string productName, int ProductID, string Description, string EventType)
           : base(ProductID, size, price,2,productName)
        {
            this.ProductID = ProductID;
            this.Description = Description;
            this.EventType = EventType;
        }

        public Ballon_designer(double Price, double Size,string productName, string Description, string EventType)
        :base(Size, Price, 2, productName)
        {
            this.Description = Description;
            this.EventType = EventType;

        }
  
        public static DTO.Ballon_designer ConvertballonDesignerToDTO(DAL.BallonDesigner ballonDesigner,DAL.Product product)
        {
           
            return new Ballon_designer()
            {
   
                Size = product.Size,
                Price = product.Price,
                ProductName = product.ProductName,
                ProductID = ballonDesigner.ProductID,
                Description = ballonDesigner.Description,
                EventType = ballonDesigner.EventType,
                Id = ballonDesigner.ID
            };
        }
        public static DTO.Ballon_designer ConvertballonDesignerToDTO(DAL.BallonDesigner ballonDesigner)
        {

            return new Ballon_designer()
            {

                Size = ballonDesigner.Product.Size,
                Price = ballonDesigner.Product.Price,
                ProductName = ballonDesigner.Product.ProductName,
                ProductID = ballonDesigner.ProductID,
                Description = ballonDesigner.Description,
                EventType = ballonDesigner.EventType,
                Id = ballonDesigner.ID
            };
        }
        public static DAL.BallonDesigner ConvertBallonDesignerToDAL(Ballon_designer ballonDesigner)
        {
            var product = new DAL.Product()
            {
                Price = ballonDesigner.Price,
                Size = ballonDesigner.Size,
                ProductName=ballonDesigner.ProductName,
                ProductTypeID = ballonDesigner.ProductTypeID
            };
            return new DAL.BallonDesigner()
            {
                ProductID = ballonDesigner.ProductID,
                Description = ballonDesigner.Description,
                EventType = ballonDesigner.EventType,
                Product = product,
            };
        }        
    }
}