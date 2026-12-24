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
        public static int addBallonDsesigner(DTO.Ballon_designer bd)
        {
            DAL.BallonDesigner bdDAL = DTO.Ballon_designer.ConvertBallonDesignerToDAL(bd);
            return ProductDalDB.AddBallonDesignerDB(bdDAL);
        }
        //הוספת מוצר עיצוב בלון חדש הוספת פרטי הבלונים שהשתמשנו   
        public static void AddNewBallonDesigner(int ballonDesignerid, string ballonId, string amount)
        {
            string[] allBallonsId = ballonId.Split(',');
            string[] allAmount = amount.Split(',');
            int am;
            int id;
            DAL.BallonDesignerDetail bnDAL;
            for (int i = 0; i < allAmount.Length-1; i++)
            {
                am = int.Parse(allAmount[i]);
                id = int.Parse(allBallonsId[i]);
                bnDAL = DTO.BallonDesignerDetail.ConvertBallonDesignerToDAL(new DTO.BallonDesignerDetail(id, am, ballonDesignerid));
                ProductDalDB.NewBallonDesignerDetailsDB(bnDAL);
            }
        }
        //קבלת כל עיצובי הבלונים
        public static List<DTO.Ballon_designer> GetAllBallon_designer()
        {
            List<DAL.BallonDesigner> allBallon_designersDal = DAL.ProductDalDB.GetAllBallon_designerDB();
            List<DTO.Ballon_designer> allBallon_designers = new List<DTO.Ballon_designer>();
            for (int i = 0; i < allBallon_designersDal.Count; i++)
            {
                DAL.Product p = DAL.ProductDalDB.SelectProductbd(allBallon_designersDal[i]);
                allBallon_designers.Add(DTO.Ballon_designer.ConvertballonDesignerToDTO(allBallon_designersDal[i], p));
            }
            return allBallon_designers;
        } 
        //קבלת כל הבלונים
        public static List<DTO.Ballon> GetAllBallon()
        {
                List<DAL.Ballon> allBallonsDal = DAL.ProductDalDB.GetAllBallonDB();
                List<DTO.Ballon> allBallons = new List<DTO.Ballon>();
                for (int i = 0; i < allBallonsDal.Count; i++)
                {
                    DAL.Product p = DAL.ProductDalDB.SelectProductb(allBallonsDal[i]);
                 if(p!=null)
                    allBallons.Add(DTO.Ballon.ConvertballonToDTO(allBallonsDal[i], p));
                }
                return allBallons;
        }
        //קבלת כל הבלונים בשביל עיצוב בלונים
        public static List<DTO.Ballon> GetAllBallond(int id)
        {
            List<DAL.Ballon> allBallonsDal = DAL.ProductDalDB.GetAllBallonDB();
            List<DTO.Ballon> allBallons = new List<DTO.Ballon>();
            for (int i = 0; i < allBallonsDal.Count; i++)
            {
                DAL.BallonDesignerDetail bd = DAL.ProductDalDB.Selectbdd(allBallonsDal[i].ID,id);
                if (bd != null)
                {
                    DAL.Product p = DAL.ProductDalDB.SelectProductb(allBallonsDal[i]);
                    if (p != null)
                        allBallons.Add(DTO.Ballon.ConvertballoninToDTO(allBallonsDal[i], p, bd));
                }
            }
            return allBallons;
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
        public static void AddNewBallon(DTO.Ballon ballon)
        {
            DAL.Ballon bDAL = DTO.Ballon.ConvertBallonNewToDAL(ballon);
             ProductDalDB.NewBallonDB(bDAL);
        }
        //הסרת מוצר אפשרות רק למנהל
        public static int SubNewBallon(int pas)
        {
           return ProductDalDB.SubNewBallonDB(pas);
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
        public static DTO.Ballon BallonID(string id)
        { 
            DAL.Ballon ballonDAL = ProductDalDB.searchBaloonDB(int.Parse(id));
            DAL.Product p = DAL.ProductDalDB.SelectProductb(ballonDAL);
            return DTO.Ballon.ConvertballonToDTO(ballonDAL,p);
        }
        //עדכון מוצר בלון
        public static void UpdateBallon(DTO.Ballon ballon)
        {
            DAL.Ballon ballonDAL = DTO.Ballon.ConvertBallonNewToDAL(ballon);
            ProductDalDB.UpdateBallonDB(ballonDAL);
        }
        //קבלת פרטי עיצוב הבלון לפי ID 
        public static DTO.Ballon_designer BallonDesignerID(string id)
        {
            DAL.BallonDesigner bDAL = ProductDalDB.searchBaloondesignerDB(int.Parse(id));
            //DAL.Product p = DAL.ProductDalDB.SelectProductbd(bDAL);
            DTO.Ballon_designer n=DTO.Ballon_designer.ConvertballonDesignerToDTO(bDAL);
            return n;
        }
        //עדכון מוצר עיצוב בלונים
        public static void UpdateBallonDesigner(DTO.Ballon_designer ballon_Designer, string ballonId, string amount)
        {
            if (ballonId != "0") {           
            string[] allBallonsId = ballonId.Split(',');
            string[] allAmount = amount.Split(',');
            int am;
            int id;
            DAL.BallonDesignerDetail bnDAL;
            for (int i = 0; i < allAmount.Length - 1; i++)
            {
                am = int.Parse(allAmount[i]);
                id = int.Parse(allBallonsId[i]);
                bnDAL = DTO.BallonDesignerDetail.ConvertBallonDesignerToDAL(new DTO.BallonDesignerDetail(id, am, ballon_Designer.Id));
                ProductDalDB.UpdateBallonDesignerDetailsDB(bnDAL);
            } 
            }          
            DAL.BallonDesigner bdDAL = DTO.Ballon_designer.ConvertBallonDesignerToDAL(ballon_Designer);
            ProductDalDB.UpdateBallonDesignerDB(bdDAL);
        }
    }
}
