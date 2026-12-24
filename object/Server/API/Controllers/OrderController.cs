using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
namespace API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/Order")]
    public class OrderController : ApiController
    {
        //קבלת כל המוצרים
        [Route("GetAllProducts")]
        public List<Product> GetAllProducts()
        {
            //העברה לגורם המטפל
            List<Product> product = ProductsBL.GetAllProduct();
            //החזרת התשובה למשתשמש
            return product;
        }
        //קבלת רשימת כל עיצובי הבלונים 
        [Route("GetAllBalloon_designer")]
        public List<Ballon_designer> GetAllBalloon_designer()
        {
            //העברה לגורם המטפל
            List<Ballon_designer> balloon_designer = ProductsBL.GetAllBallon_designer();
            //החזרת התשובה למשתשמש
            return balloon_designer;
        }
        //קבלת רשימת כל הבלונים 
        [Route("GetAllBalloon")]
        public List<Ballon> GetAllBalloon()
        {
            //העברה לגורם המטפל
            List<Ballon> balloon = ProductsBL.GetAllBallon();
            //החזרת התשובה למשתשמש
            return balloon;
        }
        //קבלת רשימת כל הבלונים בשביל העיצוב 
        [Route("GetAllBalloond/{id}")]
        public List<Ballon> GetAllBalloond(int id)
        {
            //העברה לגורם המטפל
            List<Ballon> balloon = ProductsBL.GetAllBallond(id);
            //החזרת התשובה למשתשמש
            return balloon;
        }
        //הוספת מוצר בלון חדש
        [Route("GetAddNewBallon/{price}/{size}/{productName}/{Color}/{UnitsInStock}")]
        public void GetAddNewBallon(double price, double size, string productName, string Color, int UnitsInStock)
        {
            ProductsBL.AddNewBallon(new Ballon(price, size, productName, Color, UnitsInStock));
        }
        //הוספת מוצר עיצוב בלון חדש
        [Route("GetAddNewBallonDesigner/{ballonID}/{amount}/{size}/{price}/{productName}/{Description}/{EventType}")]
        public void GetAddNewBallonDesigner(string ballonID, string amount, double size, double price, string productName, string Description, string EventType)
        {
            int ballonDesignerId = ProductsBL.addBallonDsesigner(new Ballon_designer(price, size, productName, Description, EventType));
             ProductsBL.AddNewBallonDesigner(ballonDesignerId, ballonID, amount);
        }
        //בדיקה האם ההזמנה נשלחה
        [Route("GetIsSent/{productID}")]
        public bool GetIsSent(int productID)
        {
            return OrderBL.ISent(productID);
        } 
        //עדכון שנשלח
        [Route("GetUpdateSent/{productID}")]
        public void GetUpdateSent(int productID)
        {
            OrderBL.updateSend(productID);
        } 
        //קבלת רשימת כל ההזמנות 
        [Route("GetAllOrder")]
        public List<Order> GetAllOrder()
        {
            //העברה לגורם המטפל
            List<Order> order = ProductsBL.GetAllOrder();
            //החזרת התשובה למשתשמש
            return order;
        }
        //הזמנת מוצר
        [Route("GetOrder/{amount}/{productID}/{customerID}/{city}/{addres}/{dateTime}")]
        public int GetOrder(int amount, int productID, int customerID, string city, string addres, DateTime dateTime)
        {
            //עדכון מלאי
            if (ProductsBL.orders(productID, amount) == 0)
                return 0;
            int oredrId = ProductsBL.addOrder(new Order(customerID, city, addres, dateTime));
            return ProductsBL.AddOrder(oredrId, productID, amount);
        }
        //הסרת מוצר
        [Route("GettableBallon")]
        public List<Ballon> GettableBallon()
        {
            return ProductsBL.GetAllBallon();
        }
        //הסרת מוצר
        [Route("GetRemoveBallon/{id}")]
        public int GetRemoveBallon(int id)
        {
           return ProductsBL.SubNewBallon(id);
        }
        //עדכון מוצר בלון
        [Route("GetUpdateBallon/{id}/{price}/{size}/{productName}/{Color}/{UnitsInStock}")]
        public void GetUpdateBallon(int id,double price,double size,string productName,string Color,int UnitsInStock)
        {
             ProductsBL.UpdateBallon(new Ballon( id,  price,  size,    Color,  UnitsInStock, productName));
        }
        // id קבלת פרטי הבלון לפי
        [Route("GetBallon/{id}")]
        public DTO.Ballon GetBallon(string id)
        {
            return ProductsBL.BallonID(id);
        }
        //עדכון מוצר עיצוב בלונים
        [Route("GetUpdateBallonDesigner/{ballonID}/{amount}/{id}/{price}/{size}/{productName}/{EventType}/{Description}")]
        public void GetUpdateBallonDesigner(string ballonID, string amount, int id, double price, double size, string productName, string EventType, string Description)
        {
            ProductsBL.UpdateBallonDesigner(new Ballon_designer(size, price, productName, id , Description, EventType), ballonID,  amount);
        }      
        // id קבלת פרטי העיצוב בלונים לפי
        [Route("GetBallonDesigner/{id}")]
        public DTO.Ballon_designer GetBallonDesigner(string id)
        {
           DTO.Ballon_designer u= ProductsBL.BallonDesignerID(id);
            return u;
        }
    } 
}
