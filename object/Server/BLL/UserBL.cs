using DTO;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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
                    string ballonDesigner = UsersDalDB.BallonDesignerDDB(t[j].ProductID);
                    string ballonDesignerProductName = UsersDalDB.ProductNameBallonDesignerDDB(t[j].ProductID);
                    if (ballonDesigner != "") { 
                         sal = new Sal(t[j].ProductID, ballonDesignerProductName, t[j].Amount,y[i].Address,y[i].City, ballonDesigner, y[i].Datetime);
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
            DAL.Worker wDAL = DTO.Worker.ConvertUserToDAL(worker);
           
            return UsersDalDB.AddWorkerDB(wDAL);
        }
        //הוספת לקוח חדש
        public static int AddUser(DTO.Customer user)
        {
        //התחברות לדאטה בייס שנמצא בדאל
        DAL.Customer uDAL = DTO.Customer.ConvertUserToDAL(user);    
            return UsersDalDB.AddUserDB(uDAL);
        }
        //עדכון מי נכנס
        public static string EnterWorker(string password, string firstName, string lastName)
        {
            return UsersDalDB.ExaminationDB( password,  firstName,  lastName);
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
            //DTO.Worker worker1 = WorkerID(id);
            //    worker.PersonId = worker1.PersonId;
            DAL.Worker wDAL = DTO.Worker.ConvertUserToDAL(worker);
          return UsersDalDB.UpdateWorkerDB(wDAL);
        }
        //עדכון פרטי הלקוח
        public static int UpdateCustomer(DTO.Customer customer,int id)
        {
            DTO.Customer customer1 = CustonerID(id);
            //
            if (customer1 != null)
            {
                customer.PersonID = customer1.PersonID;
                DAL.Customer cDAL = DTO.Customer.ConvertUserToDAL(customer);
                return UsersDalDB.UpdateCustomerDB(cDAL, id);
            }
            return 0;
        }
        //הסרת עובד
        public static int DelateWorker(string id)
        {
           return UsersDalDB.DelateWorkerDB(id);
        }
        //הסרת לקוח
        public static int DelateCustomer(string id)
        {
           return UsersDalDB.DelateCustomerDB(id);
        }
    }
}
