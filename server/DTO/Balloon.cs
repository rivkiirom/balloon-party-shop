using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
   public class Balloon : Product
    {
        public int BalloonId { get; set; }
        public int ProductID { get; set; }
        public string Color { get; set; }
        public int UnitsInStock { get; set; }
        public int Amount { get; set; }
        public Balloon()
        {

        }
        public Balloon(int ProductId, double Price, double Size, string Color, int UnitsInStock, string productName)
           : base(ProductId, Size, Price, 1, productName)
        {
            ProductID = ProductId;
            this.Color = Color;
            this.UnitsInStock = UnitsInStock;
        }
    
        public Balloon( double Price, double Size,string productName, string Color, int UnitsInStock)
           : base(Size, Price, 1,productName)
        {
            this.Color = Color;
            this.UnitsInStock = UnitsInStock;
        }
        public static DAL.Balloon ConvertBalloonNewToDAL(Balloon balloon)
        {
            DAL.Product product = new DAL.Product()
            {
                ID = balloon.ProductID,
                Price =balloon.Price,
                Size=balloon.Size,
                ProductName=balloon.ProductName,
                ProductTypeID=balloon.ProductTypeID     
            };
            return new DAL.Balloon()
            {
                ProductID = balloon.ProductID,
                Color =balloon.Color,
                UnitsInStock=balloon.UnitsInStock,
                Product = product
            };
        }

        public static Balloon ConvertballoonToDTO(DAL.Balloon balloon,DAL.Product product)
        {
            return new Balloon()
            {
                Size= product.Size,
                Price= product.Price,
                ProductID = balloon.ProductID,
                ProductName = product.ProductName,
                Color = balloon.Color,
                UnitsInStock = balloon.UnitsInStock,
                BalloonId=balloon.ID
            };
        }
        public static Balloon ConvertballooninToDTO(DAL.Balloon balloon, DAL.Product product,DAL.BalloonDesignerDetail balloonDesignerDetail)
        {
            return new Balloon()
            {
                Amount = balloonDesignerDetail.Amount,
                Size = product.Size,
                Price = product.Price,
                ProductID = balloon.ProductID,
                ProductName = product.ProductName,
                Color = balloon.Color,
                UnitsInStock = balloon.UnitsInStock,
                BalloonId = balloon.ID
            };
        }

    }
}

