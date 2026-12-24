using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
   public class Ballon : Product
    {
        public int BallonId { get; set; }
        public int ProductID { get; set; }
        public string Color { get; set; }
        public int UnitsInStock { get; set; }
        public int Amount { get; set; }
        public Ballon()
        {

        }
        public Ballon(int ProductId, double Price, double Size, string Color, int UnitsInStock, string productName)
           : base(ProductId, Size, Price, 1, productName)
        {
            ProductID = ProductId;
            this.Color = Color;
            this.UnitsInStock = UnitsInStock;
        }
    
        public Ballon( double Price, double Size,string productName, string Color, int UnitsInStock)
           : base(Size, Price, 1,productName)
        {
            this.Color = Color;
            this.UnitsInStock = UnitsInStock;
        }
        public static DAL.Ballon ConvertBallonNewToDAL(Ballon ballon)
        {
            DAL.Product product = new DAL.Product()
            {
                ID = ballon.ProductID,
                Price =ballon.Price,
                Size=ballon.Size,
                ProductName=ballon.ProductName,
                ProductTypeID=ballon.ProductTypeID     
            };
            return new DAL.Ballon()
            {
                ProductID = ballon.ProductID,
                Color =ballon.Color,
                UnitsInStock=ballon.UnitsInStock,
                Product = product
            };
        }

        public static Ballon ConvertballonToDTO(DAL.Ballon ballon,DAL.Product product)
        {
            return new Ballon()
            {
                Size= product.Size,
                Price= product.Price,
                ProductID = ballon.ProductID,
                ProductName = product.ProductName,
                Color = ballon.Color,
                UnitsInStock = ballon.UnitsInStock,
                BallonId=ballon.ID
            };
        }
        public static Ballon ConvertballoninToDTO(DAL.Ballon ballon, DAL.Product product,DAL.BallonDesignerDetail ballonDesignerDetail)
        {
            return new Ballon()
            {
                Amount = ballonDesignerDetail.Amount,
                Size = product.Size,
                Price = product.Price,
                ProductID = ballon.ProductID,
                ProductName = product.ProductName,
                Color = ballon.Color,
                UnitsInStock = ballon.UnitsInStock,
                BallonId = ballon.ID
            };
        }

    }
}

