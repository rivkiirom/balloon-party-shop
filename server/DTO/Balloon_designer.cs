using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class Balloon_designer : Product
    {
        public int Id { get; set; }
        public int ProductID { get; set; }
        public string Description { get; set; }
        public string EventType { get; set; }
        public Balloon_designer()
        {
            
        }
        public Balloon_designer(double size, double price,string productName, int ProductID, string Description, string EventType)
           : base(ProductID, size, price,2,productName)
        {
            this.ProductID = ProductID;
            this.Description = Description;
            this.EventType = EventType;
        }

        public Balloon_designer(double Price, double Size,string productName, string Description, string EventType)
        :base(Size, Price, 2, productName)
        {
            this.Description = Description;
            this.EventType = EventType;

        }
  
        public static DTO.Balloon_designer ConvertballoonDesignerToDTO(DAL.BalloonDesigner balloonDesigner,DAL.Product product)
        {
           
            return new Balloon_designer()
            {
   
                Size = product.Size,
                Price = product.Price,
                ProductName = product.ProductName,
                ProductID = balloonDesigner.ProductID,
                Description = balloonDesigner.Description,
                EventType = balloonDesigner.EventType,
                Id = balloonDesigner.ID
            };
        }
        public static DTO.Balloon_designer ConvertballoonDesignerToDTO(DAL.BalloonDesigner balloonDesigner)
        {

            return new Balloon_designer()
            {

                Size = balloonDesigner.Product.Size,
                Price = balloonDesigner.Product.Price,
                ProductName = balloonDesigner.Product.ProductName,
                ProductID = balloonDesigner.ProductID,
                Description = balloonDesigner.Description,
                EventType = balloonDesigner.EventType,
                Id = balloonDesigner.ID
            };
        }
        public static DAL.BalloonDesigner ConvertBalloonDesignerToDAL(Balloon_designer balloonDesigner)
        {
            var product = new DAL.Product()
            {
                Price = balloonDesigner.Price,
                Size = balloonDesigner.Size,
                ProductName=balloonDesigner.ProductName,
                ProductTypeID = balloonDesigner.ProductTypeID
            };
            return new DAL.BalloonDesigner()
            {
                ProductID = balloonDesigner.ProductID,
                Description = balloonDesigner.Description,
                EventType = balloonDesigner.EventType,
                Product = product,
            };
        }        
    }
}