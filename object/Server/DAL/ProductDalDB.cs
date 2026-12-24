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
        public static DAL.BallonDesignerDetail Selectbdd(int id,int iid)
        {
            using(BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.BallonDesigner n = DB.BallonDesigners.FirstOrDefault(j => j.ProductID == iid);
                if (n != null) { 
                    DAL.BallonDesignerDetail b = DB.BallonDesignerDetails.FirstOrDefault(bn => (bn.BallonID == id)&&(bn.BallonDdesignerID==n.ID));
                    if (b != null)
                        return b;
                }         
                return null;
            }
        }
        //שליפת נתוני האב של העיצוב בלונים
        public static DAL.Product SelectProductbd(BallonDesigner bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Product p = DB.Products.First(b => b.ID == bd.ProductID);
                return p;
            }
        }
        //שליפת נתוני האב של  הבלונים
        public static DAL.Product SelectProductb(Ballon b)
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
        public static int AddBallonDesignerDB(DAL.BallonDesigner bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                bd.Product = DB.Products.Add(bd.Product);
                DB.SaveChanges();
                bd.ProductID = bd.Product.ID;
                bd = DB.BallonDesigners.Add(bd);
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
        public static List<BallonDesigner> GetAllBallon_designerDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.BallonDesigners.ToList();
            }
        }
        //שליפת נתוני הבלונים
        public static List<Ballon> GetAllBallonDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.Ballons.ToList();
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
        public static void NewBallonDB(Ballon b)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DB.Products.Add(b.Product);
                b.ProductID = b.Product.ID;
                DB.Ballons.Add(b);
                DB.SaveChanges();            
            }
        }
        //עדכון המלאי לאחר הזמנה
        public static int ordersDB(int productID,int amount)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.Ballons.FirstOrDefault(b => b.ProductID == productID) != null)
                {
                    if (DB.Ballons.Where(s => s.ProductID == productID).First().UnitsInStock > amount)
                        DB.Ballons.Where(s => s.ProductID == productID).First().UnitsInStock -= amount;
                    else
                        return 0;
                }
                else
                {
                    BallonDesigner bl = DB.BallonDesigners.Where(c => c.ProductID == productID).First();
                    List<BallonDesignerDetail> b = DB.BallonDesignerDetails.Where(d => d.BallonDdesignerID == bl.ID).ToList();
                    //עדכון המלאי 
                    for (int i = 0; i < b.ToList().Count(); i++)
                    {
                        int productid = b[i].BallonID;
                        if (DB.Ballons.Where(s => s.ID == productid).First().UnitsInStock > (b[i].Amount*amount))
                            DB.Ballons.Where(x => x.ID == productid).First().UnitsInStock -= (b[i].Amount * amount);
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
        public static int NewBallonDesignerDetailsDB(BallonDesignerDetail bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DB.BallonDesignerDetails.Add(bd);
                DB.SaveChanges();
                return DB.BallonDesigners.ToList().Count;
            }
        }
        //לעדכון עיצוב בלונים
        public static int UpdateBallonDesignerDetailsDB(BallonDesignerDetail bd)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (bd != null)
                {
                    if (DB.BallonDesignerDetails.FirstOrDefault(n => n.BallonID == bd.BallonID) != null)
                    {
                        DB.BallonDesignerDetails.First(n => n.BallonID == bd.BallonID).BallonID = bd.BallonID;
                        DB.BallonDesignerDetails.First(n => n.BallonID == bd.BallonID).Amount = bd.Amount;
                    }
                    DB.SaveChanges();
                return 1;
                }
                return 0;
            }
        }
        //הסרת מוצר
        public static int SubNewBallonDB(int ProductID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Ballon b = searchBaloonDB(ProductID);
                DAL.BallonDesigner bd = searchBaloondesignerDB(ProductID);
                Product p;
                //אם זה בלון
                if (b != null)
                {   p= DB.Products.Where(i => i.ID == ProductID).First();
                    //if - יש הזמנות של מוצרים כאלו
                    if (DB.OrdersDetails.FirstOrDefault(g => g.ProductID == ProductID) != null)
                        return -1;
                  
                    b = DB.Ballons.Where(n => n.ProductID == ProductID).FirstOrDefault();
                    if (DB.BallonDesignerDetails.FirstOrDefault(f => f.BallonID == b.ID) != null)
                        return -2;
                    b = DB.Ballons.Remove(b);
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
                 
                    bd = DB.BallonDesigners.Where(n => n.ProductID == ProductID).First();
                    bd = DB.BallonDesigners.Remove(bd);
                    foreach(DAL.BallonDesignerDetail item in DB.BallonDesignerDetails)
                    {
                        if (item.BallonDdesignerID == bd.ID)
                        {
                            DB.BallonDesignerDetails.Remove(item);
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
        public static DAL.Ballon searchBaloonDB(int ProductID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                foreach (DAL.Ballon item in DB.Ballons)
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
        public static DAL.BallonDesigner searchBaloondesignerDB(int ProductID)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                foreach (DAL.BallonDesigner item in DB.BallonDesigners.Include("BallonDesignerDetails").Include("Product"))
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
        public static void UpdateBallonDB(DAL.Ballon ballon)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Ballon b = DB.Ballons.First(i => i.ProductID == ballon.ProductID);
                if (b != null)
                {
                    DB.Products.First(n => n.ID == b.ProductID).Size = ballon.Product.Size;
                    DB.Products.First(n => n.ID == b.ProductID).Price = ballon.Product.Price;
                    DB.Products.First(n => n.ID == b.ProductID).ProductName = ballon.Product.ProductName;
                    DB.Ballons.First(n => n.ProductID == b.ProductID).Color = ballon.Color;
                    DB.Ballons.First(n => n.ProductID == b.ProductID).UnitsInStock = ballon.UnitsInStock;
                    DB.SaveChanges();
                }
            }
        }
        //עדכון פרטי עיצוב בלונים
        public static void UpdateBallonDesignerDB(DAL.BallonDesigner ballonDesigner)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.BallonDesigner bd = DB.BallonDesigners.FirstOrDefault(i => i.ProductID == ballonDesigner.ProductID);
                if (bd != null)
                {
                    DB.Products.First(n => n.ID == bd.ProductID).Size = ballonDesigner.Product.Size;
                    DB.Products.First(n => n.ID == bd.ProductID).Price = ballonDesigner.Product.Price;
                    DB.Products.First(n => n.ID == bd.ProductID).ProductName = ballonDesigner.Product.ProductName;
                    DB.BallonDesigners.First(n => n.ProductID == bd.ProductID).EventType = ballonDesigner.EventType;
                    DB.BallonDesigners.First(n => n.ProductID == bd.ProductID).Description = ballonDesigner.Description;
                    DB.SaveChanges();
                }
            }
        }
    }
}