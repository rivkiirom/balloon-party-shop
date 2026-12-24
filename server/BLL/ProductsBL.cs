using DTO;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using System.Xml.Serialization;

namespace BLL
{
    public class ProductsBL
    {

        //עדכון המלאי לאחר הזמנה
        public static int orders(int productID,int amount) {
            return ProductDalDB.ordersDB(productID, amount);
        }
        //הוספת הזמנה
        public static int addOrder(DTO.Order order)
        {
            DAL.Order orderDAL = DTO.Order.ConvertOrderToDAL(order);
            return ProductDalDB.AddOrderDB(orderDAL);
        }
        //הוספת הזמנה הוספת פרטי הזמנה
        public static int AddOrder(int orderid, int productid, int amount)
        {
            DAL.OrdersDetail odDAL = DTO.OrdersDetail.ConvertOrderToDAL(new DTO.OrdersDetail(orderid, productid, amount));
            return ProductDalDB.ordersDetailsDB(odDAL);
        }
        //הוספת מוצר עיצוב בלונים
        public static int addBalloonDsesigner(DTO.Balloon_designer bd)
        {
            DAL.BalloonDesigner bdDAL = DTO.Balloon_designer.ConvertBalloonDesignerToDAL(bd);
            return ProductDalDB.AddBalloonDesignerDB(bdDAL);
        }
        //הוספת מוצר עיצוב בלון חדש הוספת פרטי הבלונים שהשתמשנו   
        public static void AddNewBalloonDesigner(int balloonDesignerid, string balloonId, string amount)
        {
            string[] allBalloonsId = balloonId.Split(',');
            string[] allAmount = amount.Split(',');
            int am;
            int id;
            DAL.BalloonDesignerDetail bnDAL;
            for (int i = 0; i < allAmount.Length-1; i++)
            {
                am = int.Parse(allAmount[i]);
                id = int.Parse(allBalloonsId[i]);
                bnDAL = DTO.BalloonDesignerDetail.ConvertBalloonDesignerToDAL(new DTO.BalloonDesignerDetail(id, am, balloonDesignerid));
                ProductDalDB.NewBalloonDesignerDetailsDB(bnDAL);
            }
        }
        //קבלת כל עיצובי הבלונים
        public static List<DTO.Balloon_designer> GetAllBalloon_designer()
        {
            List<DAL.BalloonDesigner> allBalloon_designersDal = DAL.ProductDalDB.GetAllBalloon_designerDB();
            List<DTO.Balloon_designer> allBalloon_designers = new List<DTO.Balloon_designer>();
            for (int i = 0; i < allBalloon_designersDal.Count; i++)
            {
                DAL.Product p = DAL.ProductDalDB.SelectProductbd(allBalloon_designersDal[i]);
                allBalloon_designers.Add(DTO.Balloon_designer.ConvertballoonDesignerToDTO(allBalloon_designersDal[i], p));
            }
            return allBalloon_designers;
        } 
        //קבלת כל הבלונים
        public static List<DTO.Balloon> GetAllBalloon()
        {
                List<DAL.Balloon> allBalloonsDal = DAL.ProductDalDB.GetAllBalloonDB();
                List<DTO.Balloon> allBalloons = new List<DTO.Balloon>();
                for (int i = 0; i < allBalloonsDal.Count; i++)
                {
                    DAL.Product p = DAL.ProductDalDB.SelectProductb(allBalloonsDal[i]);
                 if(p!=null)
                    allBalloons.Add(DTO.Balloon.ConvertballoonToDTO(allBalloonsDal[i], p));
                }
                return allBalloons;
        }
        //קבלת כל הבלונים בשביל עיצוב בלונים
        public static List<DTO.Balloon> GetAllBalloond(int id)
        {
            List<DAL.Balloon> allBalloonsDal = DAL.ProductDalDB.GetAllBalloonDB();
            List<DTO.Balloon> allBalloons = new List<DTO.Balloon>();
            for (int i = 0; i < allBalloonsDal.Count; i++)
            {
                DAL.BalloonDesignerDetail bd = DAL.ProductDalDB.Selectbdd(allBalloonsDal[i].ID,id);
                if (bd != null)
                {
                    DAL.Product p = DAL.ProductDalDB.SelectProductb(allBalloonsDal[i]);
                    if (p != null)
                        allBalloons.Add(DTO.Balloon.ConvertballooninToDTO(allBalloonsDal[i], p, bd));
                }
            }
            return allBalloons;
        }
        //קבלת כל הזמנות
        public static List<DTO.Order> GetAllOrder()
        {
            List<DAL.Order> allOrderDal = DAL.ProductDalDB.GetAllOrderDB();
            List<DTO.Order> allOrders = new List<DTO.Order>();
            for (int i = 0; i < allOrderDal.Count; i++)
            {
                allOrders.Add(DTO.Order.ConvertOrderToDTO(allOrderDal[i]));
            }
            return allOrders;
        }
        //הוספת מוצר בלון חדש אפשרות רק למנהל
        public static void AddNewBalloon(DTO.Balloon balloon)
        {
            DAL.Balloon bDAL = DTO.Balloon.ConvertBalloonNewToDAL(balloon);
             ProductDalDB.NewBalloonDB(bDAL);
        }
        //הסרת מוצר אפשרות רק למנהל
        public static int SubNewBalloon(int pas)
        {
           return ProductDalDB.SubNewBalloonDB(pas);
        }
        //קבלת כל המוצרים
        public static List<DTO.Product> GetAllProduct()
        {
            List<DAL.Product> allProductDal = DAL.ProductDalDB.GetAllProductDB();
            List<DTO.Product> allProduct = new List<DTO.Product>();
            foreach(DAL.Product item in allProductDal)
            {
                allProduct.Add(DTO.Product.ConvertOrderDTO(item));
            }
            return allProduct;
        }
        //קבלת פרטי הבלון לפי ID
        public static DTO.Balloon BalloonID(string id)
        { 
            DAL.Balloon balloonDAL = ProductDalDB.searchBaloonDB(int.Parse(id));
            DAL.Product p = DAL.ProductDalDB.SelectProductb(balloonDAL);
            return DTO.Balloon.ConvertballoonToDTO(balloonDAL,p);
        }
        //עדכון מוצר בלון
        public static void UpdateBalloon(DTO.Balloon balloon)
        {
            DAL.Balloon balloonDAL = DTO.Balloon.ConvertBalloonNewToDAL(balloon);
            ProductDalDB.UpdateBalloonDB(balloonDAL);
        }
        //קבלת פרטי עיצוב הבלון לפי ID 
        public static DTO.Balloon_designer BalloonDesignerID(string id)
        {
            DAL.BalloonDesigner bDAL = ProductDalDB.searchBaloondesignerDB(int.Parse(id));
            DTO.Balloon_designer n=DTO.Balloon_designer.ConvertballoonDesignerToDTO(bDAL);
            return n;
        }
        //עדכון מוצר עיצוב בלונים
        public static void UpdateBalloonDesigner(DTO.Balloon_designer balloon_Designer, string balloonId, string amount)
        {
            if (balloonId != "0") {           
            string[] allBalloonsId = balloonId.Split(',');
            string[] allAmount = amount.Split(',');
            int am;
            int id;
            DAL.BalloonDesignerDetail bnDAL;
            for (int i = 0; i < allAmount.Length - 1; i++)
            {
                am = int.Parse(allAmount[i]);
                id = int.Parse(allBalloonsId[i]);
                bnDAL = DTO.BalloonDesignerDetail.ConvertBalloonDesignerToDAL(new DTO.BalloonDesignerDetail(id, am, balloon_Designer.Id));
                ProductDalDB.UpdateBalloonDesignerDetailsDB(bnDAL);
            } 
            }          
            DAL.BalloonDesigner bdDAL = DTO.Balloon_designer.ConvertBalloonDesignerToDAL(balloon_Designer);
            ProductDalDB.UpdateBalloonDesignerDB(bdDAL);
        }
    }
}
