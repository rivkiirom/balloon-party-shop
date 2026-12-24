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
        public List<Balloon_designer> GetAllBalloon_designer()
        {
            //העברה לגורם המטפל
            List<Balloon_designer> balloon_designer = ProductsBL.GetAllBalloon_designer();
            //החזרת התשובה למשתשמש
            return balloon_designer;
        }
        //קבלת רשימת כל הבלונים 
        [Route("GetAllBalloon")]
        public List<Balloon> GetAllBalloon()
        {
            //העברה לגורם המטפל
            List<Balloon> balloon = ProductsBL.GetAllBalloon();
            //החזרת התשובה למשתשמש
            return balloon;
        }
        //קבלת רשימת כל הבלונים בשביל העיצוב 
        [Route("GetAllBalloond/{id}")]
        public List<Balloon> GetAllBalloond(int id)
        {
            //העברה לגורם המטפל
            List<Balloon> balloon = ProductsBL.GetAllBalloond(id);
            //החזרת התשובה למשתשמש
            return balloon;
        }
        //הוספת מוצר בלון חדש
        [Route("GetAddNewBalloon/{price}/{size}/{productName}/{Color}/{UnitsInStock}")]
        public void GetAddNewBalloon(double price, double size, string productName, string Color, int UnitsInStock)
        {
            ProductsBL.AddNewBalloon(new Balloon(price, size, productName, Color, UnitsInStock));
        }
        //הוספת מוצר עיצוב בלון חדש
        [Route("GetAddNewBalloonDesigner/{balloonID}/{amount}/{size}/{price}/{productName}/{Description}/{EventType}")]
        public void GetAddNewBalloonDesigner(string balloonID, string amount, double size, double price, string productName, string Description, string EventType)
        {
            int balloonDesignerId = ProductsBL.addBalloonDsesigner(new Balloon_designer(price, size, productName, Description, EventType));
             ProductsBL.AddNewBalloonDesigner(balloonDesignerId, balloonID, amount);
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
        [Route("GettableBalloon")]
        public List<Balloon> GettableBalloon()
        {
            return ProductsBL.GetAllBalloon();
        }
        //הסרת מוצר
        [Route("GetRemoveBalloon/{id}")]
        public int GetRemoveBalloon(int id)
        {
           return ProductsBL.SubNewBalloon(id);
        }
        //עדכון מוצר בלון
        [Route("GetUpdateBalloon/{id}/{price}/{size}/{productName}/{Color}/{UnitsInStock}")]
        public void GetUpdateBalloon(int id,double price,double size,string productName,string Color,int UnitsInStock)
        {
             ProductsBL.UpdateBalloon(new Balloon( id,  price,  size,    Color,  UnitsInStock, productName));
        }
        // id קבלת פרטי הבלון לפי
        [Route("GetBalloon/{id}")]
        public DTO.Balloon GetBalloon(string id)
        {
            return ProductsBL.BalloonID(id);
        }
        //עדכון מוצר עיצוב בלונים
        [Route("GetUpdateBalloonDesigner/{balloonID}/{amount}/{id}/{price}/{size}/{productName}/{EventType}/{Description}")]
        public void GetUpdateBalloonDesigner(string balloonID, string amount, int id, double price, double size, string productName, string EventType, string Description)
        {
            ProductsBL.UpdateBalloonDesigner(new Balloon_designer(size, price, productName, id , Description, EventType), balloonID,  amount);
        }      
        // id קבלת פרטי העיצוב בלונים לפי
        [Route("GetBalloonDesigner/{id}")]
        public DTO.Balloon_designer GetBalloonDesigner(string id)
        {
           DTO.Balloon_designer u= ProductsBL.BalloonDesignerID(id);
            return u;
        }
    } 
}
