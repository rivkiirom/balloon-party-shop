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
        [HttpPost]
        [Route("AddNewBalloon")]
        public void AddNewBalloon([FromBody] BalloonRequest r)
        {
            ProductsBL.AddNewBalloon(new Balloon(r.Price, r.Size, r.ProductName, r.Color, r.UnitsInStock));
        }
        //הוספת מוצר עיצוב בלון חדש
        [HttpPost]
        [Route("AddNewBalloonDesigner")]
        public void AddNewBalloonDesigner([FromBody] BalloonDesignerRequest r)
        {
            int balloonDesignerId = ProductsBL.addBalloonDsesigner(new Balloon_designer(r.Price, r.Size, r.ProductName, r.Description, r.EventType));
            ProductsBL.AddNewBalloonDesigner(balloonDesignerId, r.BalloonID, r.Amount);
        }
        //בדיקה האם ההזמנה נשלחה
        [Route("GetIsSent/{productID}")]
        public bool GetIsSent(int productID)
        {
            return OrderBL.ISent(productID);
        } 
        //עדכון שנשלח
        [HttpPost]
        [Route("UpdateSent/{productID}")]
        public void UpdateSent(int productID)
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
        [HttpPost]
        [Route("AddOrder")]
        public int AddOrder([FromBody] OrderRequest r)
        {
            //עדכון מלאי
            if (r == null || ProductsBL.orders(r.ProductID, r.Amount) == 0)
                return 0;
            int oredrId = ProductsBL.addOrder(new Order(r.CustomerID, r.City, r.Address, r.DateTime));
            return ProductsBL.AddOrder(oredrId, r.ProductID, r.Amount);
        }
        //הסרת מוצר
        [Route("GettableBalloon")]
        public List<Balloon> GettableBalloon()
        {
            return ProductsBL.GetAllBalloon();
        }
        //הסרת מוצר
        [HttpDelete]
        [Route("RemoveBalloon/{id}")]
        public int RemoveBalloon(int id)
        {
           return ProductsBL.SubNewBalloon(id);
        }
        //עדכון מוצר בלון
        [HttpPost]
        [Route("UpdateBalloon")]
        public void UpdateBalloon([FromBody] BalloonRequest r)
        {
             ProductsBL.UpdateBalloon(new Balloon(r.Id, r.Price, r.Size, r.Color, r.UnitsInStock, r.ProductName));
        }
        // id קבלת פרטי הבלון לפי
        [Route("GetBalloon/{id}")]
        public DTO.Balloon GetBalloon(string id)
        {
            return ProductsBL.BalloonID(id);
        }
        //עדכון מוצר עיצוב בלונים
        [HttpPost]
        [Route("UpdateBalloonDesigner")]
        public void UpdateBalloonDesigner([FromBody] BalloonDesignerRequest r)
        {
            ProductsBL.UpdateBalloonDesigner(new Balloon_designer(r.Size, r.Price, r.ProductName, r.Id, r.Description, r.EventType), r.BalloonID, r.Amount);
        }      
        // id קבלת פרטי העיצוב בלונים לפי
        [Route("GetBalloonDesigner/{id}")]
        public DTO.Balloon_designer GetBalloonDesigner(string id)
        {
           DTO.Balloon_designer u= ProductsBL.BalloonDesignerID(id);
            return u;
        }
    }

    //גוף הבקשה להוספה/עדכון של בלון
    public class BalloonRequest
    {
        public int Id { get; set; }
        public double Price { get; set; }
        public double Size { get; set; }
        public string ProductName { get; set; }
        public string Color { get; set; }
        public int UnitsInStock { get; set; }
    }

    //גוף הבקשה להוספה/עדכון של עיצוב בלונים
    public class BalloonDesignerRequest
    {
        public int Id { get; set; }
        public string BalloonID { get; set; }
        public string Amount { get; set; }
        public double Price { get; set; }
        public double Size { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string EventType { get; set; }
    }

    //גוף הבקשה להזמנה
    public class OrderRequest
    {
        public int Amount { get; set; }
        public int ProductID { get; set; }
        public int CustomerID { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public DateTime DateTime { get; set; }
    }
}
