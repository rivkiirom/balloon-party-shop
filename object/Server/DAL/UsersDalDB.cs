using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public static class UsersDalDB
    {
        //החזרת צבע של בלון מסוים
        public static string productIDDB(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.Ballons.FirstOrDefault(s => s.ProductID == id) == null)
                    return "";
                return DB.Ballons.FirstOrDefault(s => s.ProductID == id).Color;
                
            }
        }
        //החזרת שם מוצר של בלון מסוים
        public static string ProductNameDB(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.Ballons.FirstOrDefault(s => s.ProductID == id) == null)
                    return "";
                return DB.Products.First(s => s.ID == id).ProductName;

            }
        }
        //החזרת תיאור של עיצוב בלונים
        public static string BallonDesignerDDB(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.BallonDesigners.FirstOrDefault(s => s.ProductID == id) == null)
                    return "";
                return DB.BallonDesigners.First(s => s.ProductID == id).Description;

            }
        }
        //החזרת שם מוצר של העיצוב בלונים
        public static string ProductNameBallonDesignerDDB(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.BallonDesigners.FirstOrDefault(s => s.ProductID == id) == null)
                    return "";
                return DB.Products.First(s => s.ID == id).ProductName;

            }
        }
        //החזרת כל ההזמנות לפי id של לקוח  
        public static List<DAL.Order> Orders(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                List<DAL.Order> o = new List<Order>();

                foreach (DAL.Order item in DB.Orders)
                {
                    if (id == item.CustomerID)
                        o.Add(item);
                }
                return o;
            }
        }
        //החזרת כל ההזמנות לפי id של הזמנה   
        public static List<DAL.OrdersDetail> OrdersDetailDB(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                List<DAL.OrdersDetail> o = new List<OrdersDetail>();                            
                        foreach (DAL.OrdersDetail item2 in DB.OrdersDetails.Include("Product"))
                        {
                            if (id== item2.OrderID)
                                o.Add(item2);
                        }              
                return o;
            }
        }
        //שליפת נתוני האב של הלקוח
        public static DAL.Person SelectPersonC(Customer c)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Person p = DB.People.First(c1 => c1.Id == c.PersonID);
                return p;
            }
        }
        //שליפת נתוני האב של העובד
        public static DAL.Person SelectPersonW(Worker w)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Person p = DB.People.First(c1 => c1.Id == w.PersonId);
                return p;
            }
        }
        //הוספת לקוח חדש
        public static int AddUserDB(Customer ca)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                Person p= DB.People.FirstOrDefault(i => i.Id == ca.PersonID);
                if (p != null) 
                    return 2;
                if (GetPasswordOfUserDB(ca.PersonID, ca.Person.Password) == false)
                    return 3;
                DB.People.Add(ca.Person);
                ca.PersonID = ca.Person.Id;
                DAL.Customer cv = DB.Customers.Add(ca);
                DB.SaveChanges();
                if (cv == null)
                    return 0;
                 return DB.Customers.ToList().Count;
               
            }
        }
        //הוספת עובד חדש
        public static int AddWorkerDB(Worker w)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                Person p = DB.People.FirstOrDefault(i => i.Id == w.PersonId);
                if (p != null)
                    return 2;
                if (GetPasswordOfUserDB(w.PersonId, w.Person.Password) == false)
                    return 3;
                DB.People.Add(w.Person);
                w.PersonId = w.Person.Id;
                DAL.Worker h = DB.Workers.Add(w);
                DB.SaveChanges();
                if (h == null)
                    return 0;
                return DB.Workers.ToList().Count;
            }
        }
        //שליפת כל נתוני הלקוח
        public static List<Customer> GetAllCustomersDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.Customers.ToList();
            }
        }
        //שליפת כל נתוני העובד
        public static List<Worker> GetAllWorkersDB()
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.Workers.ToList();
            }
        }
        //בדיקת משתמש אם לקוח, עובד או מנהל
        public static string ExaminationDB(string password, string firstName, string lastName)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Worker w = DB.Workers.Where(i => i.Person.Password == password && i.Person.FirstName == firstName && i.Person.LastName == lastName).FirstOrDefault();
                if (w != null)
                    return w.PersonId + " 1";

                DAL.Customer c = DB.Customers.Where(i => i.Person.Password == password && i.Person.FirstName == firstName && i.Person.LastName == lastName).FirstOrDefault();
                if (c != null)
                    return c.Id + " 2";

                DAL.Person p = DB.People.Where(i => i.Password == password && i.FirstName == firstName && i.LastName == lastName).FirstOrDefault();
                if (p != null)
                    return p.Id + " 3";

                //                    foreach (DAL.Worker item in DB.Workers)
                //{
                //    if (item.Person.Password == password && item.Person.FirstName == firstName && item.Person.LastName == lastName)

                //}
                //foreach (DAL.Customer item in DB.Customers)
                //{
                //    if (item.Person.Password == password && item.Person.FirstName == firstName && item.Person.LastName == lastName)
                //        return item.Id + " 2";
                //} 
                //    foreach (DAL.Person item in DB.People)
                //{
                //    if (item.Password == password && item.FirstName == firstName && item.LastName == lastName)
                //        return item.Id + " 3";
                //}       
                return " 0";
            }
        }
        //קבלת משכורת ותפקיד העובד
        public static string SalaryOfWorkersDB(string id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                foreach (DAL.Worker item in DB.Workers)
                {
                    if (item.PersonId == id)
                        return item.SalaryOfHour + " " + item.Role;
                }
                return "";

            }
        }
        //הכנסת שעות העבודה של העובד וקבלת משכורת מעודכנת
        public static void GetEnterSalaryWorkerDB(string id, float hour)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                double salary;
                DB.Workers.First(i => i.PersonId == id).Hour = hour;
                Worker w = DB.Workers.First(i => i.PersonId == id);
                if (w.Role == "BalloonDesigner")
                {
                    DB.Workers.First(i => i.PersonId == id).Salary = 40;
                    DB.Workers.First(i => i.PersonId == id).Bonus = 20;
                }
                if (w.Role == "Cleaner")
                    DB.Workers.First(i => i.PersonId == id).Salary = 35;
                if (w.Role == "theirDelivery")
                {
                    DB.Workers.First(i => i.PersonId == id).Salary = 32;
                    DB.Workers.First(i => i.PersonId == id).Bonus = 20;
                }
                if (w.Role == "Familiar")
                    DB.Workers.First(i => i.PersonId == id).Salary = 30;
                w = DB.Workers.First(i => i.PersonId == id);
                salary = ((w.Hour * w.Salary) + w.Bonus) + w.SalaryOfHour;
                DB.Workers.First(i => i.PersonId == id).SalaryOfHour = salary;
                DB.SaveChanges();
            }
        }
        //הכנסת זיכוי ללקוח
        public static void GetPromotionalOfCustomerDB(string id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                int id1 = int.Parse(id);
                if (DB.Customers.Where(i => i.Id == id1).First().Credits == null)
                    DB.Customers.First(i => i.Id == id1).Credits = 0;
                DB.Customers.First(i => i.Id == id1).Credits += 25;
                DB.SaveChanges();
            }
        }
        //בדיקה אם הסיסמה כבר קיימת
        public static bool GetPasswordOfUserDB(string id, string password)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.People.FirstOrDefault(i => i.Password == password) == null)
                    if (DB.People.FirstOrDefault(h => h.Id == id) == null)
                        return true;
                return false;
            }
        }
        //בדיקה אם המייל כבר קיים
        public static bool GetGmailOfUserDB(string id, string gmail)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.People.FirstOrDefault(i => i.Gmail == gmail) == null)
                    if (DB.People.First(h => h.Id == id) == null)
                        return true;
                return false;
            }
        }
        //בדיקה אם הפאלפון קיים
        public static bool GetPhoneOfUserDB(string id, string phone)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                if (DB.People.FirstOrDefault(i => i.Phone == phone) == null)
                    if (DB.People.First(h => h.Id == id) == null)
                        return true;
                return false;
            }
        }
        //עדכון נתוני לקוח
        public static int UpdateCustomerDB(DAL.Customer customer, int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Customer cc = DB.Customers.First(i => i.Id == id);
                if (cc != null)
                {
                    if (!GetPasswordOfUserDB(customer.PersonID, customer.Person.Password))
                    {
                        DB.People.First(b => b.Id == cc.PersonID).Password = customer.Person.Password;
                    }
                    if (!GetGmailOfUserDB(customer.PersonID, customer.Person.Gmail))
                    {
                        DB.People.First(b => b.Id == cc.PersonID).Gmail = customer.Person.Gmail;
                    }
                    if (!GetPhoneOfUserDB(customer.PersonID, customer.Person.Phone))
                    {
                        DB.People.First(b => b.Id == cc.PersonID).Phone = customer.Person.Phone;
                    }
                    DB.People.First(b => b.Id == cc.PersonID).LastName = customer.Person.LastName;
                    DB.People.First(b => b.Id == cc.PersonID).FirstName = customer.Person.FirstName;
                    DB.People.First(b => b.Id == cc.PersonID).Address = customer.Person.Address;
                    DB.People.First(b => b.Id == cc.PersonID).City = customer.Person.City;
                    DB.SaveChanges();
                    return 1;
                }
                return 0;
            }
        }
        //עדכון נתוני עובד
        public static int UpdateWorkerDB(DAL.Worker worker)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Worker w = DB.Workers.First(i => i.PersonId == worker.PersonId);
                if (w != null)
                {
                    if (!GetPasswordOfUserDB(worker.PersonId, worker.Person.Password))
                    {
                        DB.People.First(b => b.Id == w.PersonId).Password = worker.Person.Password;
                    }
                    if (!GetGmailOfUserDB(worker.PersonId, worker.Person.Gmail))
                    {
                        DB.People.First(b => b.Id == w.PersonId).Gmail = worker.Person.Gmail;
                    }
                    if (!GetPhoneOfUserDB(worker.PersonId, worker.Person.Phone))
                    {
                        DB.People.First(b => b.Id == w.PersonId).Phone = worker.Person.Phone;
                    }
                    DB.People.First(b => b.Id == w.PersonId).LastName = worker.Person.LastName;
                    DB.People.First(b => b.Id == w.PersonId).FirstName = worker.Person.FirstName;
                    DB.People.First(b => b.Id == w.PersonId).Address = worker.Person.Address;
                    DB.People.First(b => b.Id == w.PersonId).City = worker.Person.City;
                    DB.Workers.First(b => b.PersonId == w.PersonId).Role = worker.Role;
                    DB.SaveChanges();
                    return 1;
                }
                return 0;
            }
        }
        //קבלת פרטי הלקוח לפי ID
        public static DAL.Customer CustomerIdDB(int id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                Customer c=DB.Customers.FirstOrDefault(h => h.Id == id);
                return c;
            }
        }
        //קבלת פרטי העובד לפי ID
        public static DAL.Worker WorkerIdDB(string id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                return DB.Workers.Where(h => h.PersonId == id).First();
            }
        }
        //הסרת עובד
        public static int DelateWorkerDB(string id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Worker worker = DB.Workers.FirstOrDefault(w => w.PersonId == id);
                DAL.Person p;

                if (worker != null)
                {
                    p = DB.People.First(i => i.Id == id);
                    DB.People.Remove(p);
                    worker = DB.Workers.Remove(worker);
                    DB.SaveChanges();
                    return 1;
                }
                return 0;
            }
        }
        //הסרת לקוח
        public static int DelateCustomerDB(string id)
        {
            using (BalloonDesignShopDBEntities DB = new BalloonDesignShopDBEntities())
            {
                DAL.Customer customer = DB.Customers.FirstOrDefault(w => w.PersonID == id);
                DAL.Person p;

                if (customer != null)
                {
                    p = DB.People.First(i => i.Id == id);
                    DB.People.Remove(p);
                    customer = DB.Customers.Remove(customer);
                    DB.SaveChanges();
                    return 1;
                }
                return 0;
            }
        }
    }
}


