using DTO;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using DAL;
namespace BLL
{
    //פונקציות שקשורות למשתמש
    public class UserBL
    {

        // החזרת כל ההזמנות לפי id של לקוח
        public static List<DTO.Order> Orders(int id)
        {
            List<DAL.Order> order = UsersDalDB.Orders(id);
            List<DTO.Order> c = new List<DTO.Order>();
            for (int i = 0; i < order.Count; i++)
            {
                c.Add(DTO.Order.ConvertOrderToDTO(order[i]));
            }
            return c;
        }
        //החזרת כל ההזמנות לפי id של לקוח 
        public static List<DTO.OrdersDetail> OrdersDetail(int id)
        {
            List<DAL.OrdersDetail> order = UsersDalDB.OrdersDetailDB(id);
            List<DTO.OrdersDetail> c = new List<DTO.OrdersDetail>();
            for (int i = 0; i < order.Count; i++)
            {
                c.Add(DTO.OrdersDetail.ConvertOrderToDTO(order[i]));
            }
            return c;
        }
        //פונקציה שבונה את סל הקניות
        public static List<DTO.Sal> Sal(int id)
        {
            Sal sal = null;
            List<DTO.Sal> s = new List<DTO.Sal>();
            List<DTO.Order>  y=UserBL.Orders(id);
            //עובר על כל ההזמנות
            for(int i = 0; i < y.Count(); i++)
            {
        List<DTO.OrdersDetail> t=OrdersDetail(y[i].ID);
                for(int j = 0; j < t.Count(); j++)
                {
                    string Color = UsersDalDB.productIDDB(t[j].ProductID);
                    string ProductName = UsersDalDB.ProductNameDB(t[j].ProductID);
                    string balloonDesigner = UsersDalDB.BalloonDesignerDDB(t[j].ProductID);
                    string balloonDesignerProductName = UsersDalDB.ProductNameBalloonDesignerDDB(t[j].ProductID);
                    if (balloonDesigner != "") { 
                         sal = new Sal(t[j].ProductID, balloonDesignerProductName, t[j].Amount,y[i].Address,y[i].City, balloonDesigner, y[i].Datetime);
                    }
                    if (Color != "")
                    {
                         sal = new Sal(ProductName, t[j].ProductID, t[j].Amount, y[i].Address, y[i].City, Color, y[i].Datetime);
                    }
                    s.Add(sal);
                }
            }
            return s;
        }   
        //קבלת פרטי הלקוח לפי ה ID
        public static DTO.Customer CustonerID(int id)
        {
            DAL.Customer cusomerDAL = UsersDalDB.CustomerIdDB(id);
            if (cusomerDAL != null) { 
            DAL.Person p = DAL.UsersDalDB.SelectPersonC(cusomerDAL);            
            DTO.Customer customer = DTO.Customer.ConvertUserToDTO(cusomerDAL, p);
            return customer;
            }
            return null;
        }
        //קבלת פרטי העובד לפי ID
        public static DTO.Worker WorkerID(string id)
        {
            DAL.Worker workerDAL = UsersDalDB.WorkerIdDB(id);
            DAL.Person p = DAL.UsersDalDB.SelectPersonW(workerDAL);
            DTO.Worker worker = DTO.Worker.ConvertUserToDTO(workerDAL, p);
            return worker;
        }
        //הוספת עובד חדש
        public static int AddNewWorker(DTO.Worker worker)
        {
            if (worker == null || string.IsNullOrEmpty(worker.Password))
                return 0;
            //שמירת הסיסמה כ-hash ולא כטקסט גלוי
            worker.Password = PasswordHasher.Hash(worker.Password);
            DAL.Worker wDAL = DTO.Worker.ConvertUserToDAL(worker);
            return UsersDalDB.AddWorkerDB(wDAL);
        }
        //הוספת לקוח חדש
        public static int AddUser(DTO.Customer user)
        {
            if (user == null || string.IsNullOrEmpty(user.Password))
                return 0;
            //שמירת הסיסמה כ-hash ולא כטקסט גלוי
            user.Password = PasswordHasher.Hash(user.Password);
            DAL.Customer uDAL = DTO.Customer.ConvertUserToDAL(user);
            return UsersDalDB.AddUserDB(uDAL);
        }
        //עדכון מי נכנס
        public static string EnterWorker(string password, string firstName, string lastName)
        {
            if (string.IsNullOrEmpty(password))
                return " 0";
            return UsersDalDB.ExaminationDB(hash => PasswordHasher.Verify(password, hash), firstName, lastName);
        }
        //קבלת כל הלקוחות
        public static List<DTO.Customer> GetUsers()
        {
            List<DAL.Customer> allCustomersDal = DAL.UsersDalDB.GetAllCustomersDB();
            List<DTO.Customer> c = new List<DTO.Customer>();
            for (int i = 0; i < allCustomersDal.Count; i++)
            {
                DAL.Person p = DAL.UsersDalDB.SelectPersonC(allCustomersDal[i]);
                c.Add(DTO.Customer.ConvertUserToDTO(allCustomersDal[i], p));
            }
            return c;
        }
        //קבלת כל העובדים
        public static List<DTO.Worker> GetAllWorker()
        {
            List<DAL.Worker> allWorkerDal = DAL.UsersDalDB.GetAllWorkersDB();
            List<DTO.Worker> c = new List<DTO.Worker>();
            for (int i = 0; i < allWorkerDal.Count; i++)
            {
                DAL.Person p = DAL.UsersDalDB.SelectPersonW(allWorkerDal[i]);
                c.Add(DTO.Worker.ConvertUserToDTO(allWorkerDal[i], p));
            }
            return c;
        }
        //פונקציה שמחזירה את משכורת העובד ותפקיד שלו
        public static string GetSalaryOfWorker(string id)
        {
            return UsersDalDB.SalaryOfWorkersDB(id);
        }
        //הכנסת שעות העובד וקבלת משכורת מעודכנת
        public static void GetEnterSalaryWorker(string id, float hour)
        {
            UsersDalDB.GetEnterSalaryWorkerDB(id,hour);
        }
        //הכנסת זיכוי ללקוח
        public static void GetPromotionalOfCustomer(string id)
        {
            UsersDalDB.GetPromotionalOfCustomerDB(id);
        }
        //עדכוןפרטי העובד
        public static int UpdateWorker(DTO.Worker worker)
        {
            if (worker == null)
                return 0;
            //סיסמה ריקה = לא משנים את הסיסמה הקיימת
            worker.Password = string.IsNullOrEmpty(worker.Password) ? null : PasswordHasher.Hash(worker.Password);
            DAL.Worker wDAL = DTO.Worker.ConvertUserToDAL(worker);
            return UsersDalDB.UpdateWorkerDB(wDAL);
        }
        //עדכון פרטי הלקוח
        public static int UpdateCustomer(DTO.Customer customer,int id)
        {
            if (customer == null)
                return 0;
            DTO.Customer customer1 = CustonerID(id);
            if (customer1 != null)
            {
                //סיסמה ריקה = לא משנים את הסיסמה הקיימת
                customer.Password = string.IsNullOrEmpty(customer.Password) ? null : PasswordHasher.Hash(customer.Password);
                customer.PersonID = customer1.PersonID;
                DAL.Customer cDAL = DTO.Customer.ConvertUserToDAL(customer);
                return UsersDalDB.UpdateCustomerDB(cDAL, id);
            }
            return 0;
        }
        //הסרת עובד
        public static int DeleteWorker(string id)
        {
           return UsersDalDB.DeleteWorkerDB(id);
        }
        //הסרת לקוח
        public static int DeleteCustomer(string id)
        {
           return UsersDalDB.DeleteCustomerDB(id);
        }
    }

    //הצפנת סיסמאות (PBKDF2): שומרים רק hash עם salt, אף פעם לא את הסיסמה עצמה
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        //מחזיר מחרוזת בפורמט: iterations.salt.hash
        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }
            return Iterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        //בודק אם הסיסמה מתאימה ל-hash השמור
        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
                return false;
            string[] parts = stored.Split('.');
            if (parts.Length != 3)
                return false;
            try
            {
                int iterations = int.Parse(parts[0]);
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] expected = Convert.FromBase64String(parts[2]);
                byte[] actual;
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    actual = pbkdf2.GetBytes(expected.Length);
                }
                //השוואה בזמן קבוע
                int diff = actual.Length ^ expected.Length;
                for (int i = 0; i < actual.Length && i < expected.Length; i++)
                    diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
