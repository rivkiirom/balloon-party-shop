using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public static class ProductDalDB
    {
        //החזרת כמות הבלונים בעיצוב בלונים 
        public static DAL.BalloonDesignerDetail Selectbdd(int id,int iid)
        {
            using(BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.BalloonDesigner n = DB.BalloonDesigners.FirstOrDefault(j => j.ProductID == iid);
                if (n != null) { 
                    DAL.BalloonDesignerDetail b = DB.BalloonDesignerDetails.FirstOrDefault(bn => (bn.BalloonID == id)&&(bn.BalloonDdesignerID==n.ID));
                    if (b != null)
                        return b;
                }         
                return null;
            }
        }
        //שליפת נתוני האב של העיצוב בלונים
        public static DAL.Product SelectProductbd(BalloonDesigner bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Product p = DB.Products.First(b => b.ID == bd.ProductID);
                return p;
            }
        }
        //שליפת נתוני האב של  הבלונים
        public static DAL.Product SelectProductb(Balloon b)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Product p = DB.Products.FirstOrDefault(bb => bb.ID == b.ProductID);
                return p;
            }
        }
        //הוספת הזמנה
        public static int AddOrderDB(DAL.Order order)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {

                order = DB.Orders.Add(order);
                DB.SaveChanges();
                return order.ID;
            }

        }
        //הוספת מוצר עיצוב בלונים חדש
        public static int AddBalloonDesignerDB(DAL.BalloonDesigner bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                bd.Product = DB.Products.Add(bd.Product);
                DB.SaveChanges();
                bd.ProductID = bd.Product.ID;
                bd = DB.BalloonDesigners.Add(bd);
                DB.SaveChanges();
                return bd.ID;
            }

        }
        //בדיקה אם ההזמנה נשלחה
        public static void GetUpdateSendDB(int ID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DB.Orders.Where(sd => sd.ID == ID).First().IsSent = true;
                DB.SaveChanges();
            }
        }
        //שליפת נתוני העיצוב בלונים
        public static List<BalloonDesigner> GetAllBalloon_designerDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.BalloonDesigners.ToList();
            }
        }
        //שליפת נתוני הבלונים
        public static List<Balloon> GetAllBalloonDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.Balloons.ToList();
            }
        }
        //עדכון שההזמנה נשלחה
        public static bool ISentDB(int productID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                bool b;
                foreach (DAL.Order item in DB.Orders)
                {
                    if (item.ID == productID)
                    {
                        b = item.IsSent;
                        if (b)
                            return true;
                    }
                }
                return false;
            }
        }
        //הוספת מוצר בלון חדש
        public static void NewBalloonDB(Balloon b)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DB.Products.Add(b.Product);
                b.ProductID = b.Product.ID;
                DB.Balloons.Add(b);
                DB.SaveChanges();            
            }
        }
        //עדכון המלאי לאחר הזמנה
        public static int ordersDB(int productID,int amount)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.Balloons.FirstOrDefault(b => b.ProductID == productID) != null)
                {
                    if (DB.Balloons.Where(s => s.ProductID == productID).First().UnitsInStock > amount)
                        DB.Balloons.Where(s => s.ProductID == productID).First().UnitsInStock -= amount;
                    else
                        return 0;
                }
                else
                {
                    BalloonDesigner bl = DB.BalloonDesigners.Where(c => c.ProductID == productID).First();
                    List<BalloonDesignerDetail> b = DB.BalloonDesignerDetails.Where(d => d.BalloonDdesignerID == bl.ID).ToList();
                    //עדכון המלאי 
                    for (int i = 0; i < b.ToList().Count(); i++)
                    {
                        int productid = b[i].BalloonID;
                        if (DB.Balloons.Where(s => s.ID == productid).First().UnitsInStock > (b[i].Amount*amount))
                            DB.Balloons.Where(x => x.ID == productid).First().UnitsInStock -= (b[i].Amount * amount);
                        else
                            return 0;
                    }
                    DB.SaveChanges();
                }
                return 1;
            }
        }
        //עדכון טבלת פרטי ההזמנה
        public static int ordersDetailsDB(OrdersDetail ordersDetail)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DB.OrdersDetails.Add(ordersDetail);                
                DB.SaveChanges();
                return DB.OrdersDetails.ToList().Count;
            }
        }
        //עדכון טבלת רשימת הבלונים של העיצוב
        public static int NewBalloonDesignerDetailsDB(BalloonDesignerDetail bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DB.BalloonDesignerDetails.Add(bd);
                DB.SaveChanges();
                return DB.BalloonDesigners.ToList().Count;
            }
        }
        //לעדכון עיצוב בלונים
        public static int UpdateBalloonDesignerDetailsDB(BalloonDesignerDetail bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (bd != null)
                {
                    if (DB.BalloonDesignerDetails.FirstOrDefault(n => n.BalloonID == bd.BalloonID) != null)
                    {
                        DB.BalloonDesignerDetails.First(n => n.BalloonID == bd.BalloonID).BalloonID = bd.BalloonID;
                        DB.BalloonDesignerDetails.First(n => n.BalloonID == bd.BalloonID).Amount = bd.Amount;
                    }
                    DB.SaveChanges();
                return 1;
                }
                return 0;
            }
        }
        //הסרת מוצר
        public static int SubNewBalloonDB(int ProductID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Balloon b = searchBaloonDB(ProductID);
                DAL.BalloonDesigner bd = searchBaloondesignerDB(ProductID);
                Product p;
                //אם זה בלון
                if (b != null)
                {   p= DB.Products.Where(i => i.ID == ProductID).First();
                    //if - יש הזמנות של מוצרים כאלו
                    if (DB.OrdersDetails.FirstOrDefault(g => g.ProductID == ProductID) != null)
                        return -1;
                  
                    b = DB.Balloons.Where(n => n.ProductID == ProductID).FirstOrDefault();
                    if (DB.BalloonDesignerDetails.FirstOrDefault(f => f.BalloonID == b.ID) != null)
                        return -2;
                    b = DB.Balloons.Remove(b);
                    DB.SaveChanges();  
                    DB.Products.Remove(p);
                    DB.SaveChanges();
                       
                    if (b != null)
                        return 1;
                }
                //אם זה עיצוב בלונים
                else
                    if(bd != null) { 
                    p = DB.Products.Where(i => i.ID == ProductID).First();
                    if (DB.OrdersDetails.FirstOrDefault(g => g.ProductID == ProductID) != null)
                        return -1;
                 
                    bd = DB.BalloonDesigners.Where(n => n.ProductID == ProductID).First();
                    bd = DB.BalloonDesigners.Remove(bd);
                    foreach(DAL.BalloonDesignerDetail item in DB.BalloonDesignerDetails)
                    {
                        if (item.BalloonDdesignerID == bd.ID)
                        {
                            DB.BalloonDesignerDetails.Remove(item);
                        }
                    }                 
                    DB.SaveChanges();
                       DB.Products.Remove(p);
                    DB.SaveChanges();
                    if (bd != null)
                        return 1;
                }
                return 0;
            }
        }
        //חיפוש בלון
        public static DAL.Balloon searchBaloonDB(int ProductID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                foreach (DAL.Balloon item in DB.Balloons)
                {
                    if (item.ProductID == ProductID)
                    {
                        return item;
                    }
                }
                return null;
            }
        }
        //חיפוש עיצוב בלונים
        public static DAL.BalloonDesigner searchBaloondesignerDB(int ProductID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                foreach (DAL.BalloonDesigner item in DB.BalloonDesigners.Include("BalloonDesignerDetails").Include("Product"))
                {
                    if (item.ProductID == ProductID)
                    {
                        return item;
                    }
                }
                return null;
            }
        }
        //שליפת נתוני ההזמנות
        public static List<Order> GetAllOrderDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                List<DAL.Order> o = new List<DAL.Order>();
                
                foreach (Order item in DB.Orders)
                {
                    if (item.IsSent == false)
                        o.Add(item);
                    else
                       ProductDalDB.removeDB(item);
                } 
                return o.ToList();
            }
        }
        //שליפת כל נתוני המוצר
        public static List<Product> GetAllProductDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.Products.ToList();
            }
        }
        //מחיקת לקוח שכבר נשלח אלין ההזמנה
        public static void removeDB(DAL.Order O)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Order o = searchOrderDB(O.ID);
                OrdersDetail od;
                if (o != null)
                {
                    od = DB.OrdersDetails.Where(j => j.OrderID == o.ID).First();
                    DB.OrdersDetails.Remove(od);
                    o = DB.Orders.Where(b => b.ID == O.ID).First();
                    DB.Orders.Remove(o);
                    DB.SaveChanges();
                }
            }
        }
        //חיפוש הלקוח שצריך להסיר
        public static DAL.Order searchOrderDB(int ID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                foreach (DAL.Order item in DB.Orders)
                {
                    if (item.ID == ID)
                    {
                        return item;
                    }
                }
                return null;
            }
        }
        //עדכון פרטי  בלונים
        public static void UpdateBalloonDB(DAL.Balloon balloon)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Balloon b = DB.Balloons.First(i => i.ProductID == balloon.ProductID);
                if (b != null)
                {
                    DB.Products.First(n => n.ID == b.ProductID).Size = balloon.Product.Size;
                    DB.Products.First(n => n.ID == b.ProductID).Price = balloon.Product.Price;
                    DB.Products.First(n => n.ID == b.ProductID).ProductName = balloon.Product.ProductName;
                    DB.Balloons.First(n => n.ProductID == b.ProductID).Color = balloon.Color;
                    DB.Balloons.First(n => n.ProductID == b.ProductID).UnitsInStock = balloon.UnitsInStock;
                    DB.SaveChanges();
                }
            }
        }
        //עדכון פרטי עיצוב בלונים
        public static void UpdateBalloonDesignerDB(DAL.BalloonDesigner balloonDesigner)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.BalloonDesigner bd = DB.BalloonDesigners.FirstOrDefault(i => i.ProductID == balloonDesigner.ProductID);
                if (bd != null)
                {
                    DB.Products.First(n => n.ID == bd.ProductID).Size = balloonDesigner.Product.Size;
                    DB.Products.First(n => n.ID == bd.ProductID).Price = balloonDesigner.Product.Price;
                    DB.Products.First(n => n.ID == bd.ProductID).ProductName = balloonDesigner.Product.ProductName;
                    DB.BalloonDesigners.First(n => n.ProductID == bd.ProductID).EventType = balloonDesigner.EventType;
                    DB.BalloonDesigners.First(n => n.ProductID == bd.ProductID).Description = balloonDesigner.Description;
                    DB.SaveChanges();
                }
            }
        }
    }
}