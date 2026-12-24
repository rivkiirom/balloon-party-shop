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
    [EnableCors("*","*","*")]
    [RoutePrefix("api/Customer")]
    public class CustomerController : ApiController
    {
        //להכנסת פרטי לקוח
        [Route("GetAddNewUser/{identity}/{firstName}/{lastName}/{phone}/{address}/{city}/{password}/{gmail}/{birthDate}")]
        public int GetAddNewUser(string identity, string firstName, string lastName, 
           string address, string city, string password,string gmail, string phone, DateTime birthDate)
        {
            return UserBL.AddUser(new DTO.Customer( firstName, lastName, identity,gmail, phone, address, city, password, birthDate));
        }
        // רשימת כל לקוחות 
        [Route("GetAllUsers")]
        public List<Customer> GetAllUsers()
        {
            //העברה לגורם המטפל
            List<Customer> users = UserBL.GetUsers();
            //החזרת התשובה למשתשמש
            return users;
        }
        //הכנסת זיכוי ללקוח
        [Route("GetPromotional/{id}")]
        public void GetPromotional(string id)
        {
            UserBL.GetPromotionalOfCustomer(id);
        }
        //עדכון נתוני הלקוח
        [Route("GetUpdateCustomer/{id}/{firstName}/{lastName}/{phone}/{address}/{city}/{password}/{gmail}/{birthDate}")]
        public int GetUpdateCustomer(int id, string firstName, string lastName, string phone,
           string address, string city, string password, string gmail, DateTime birthDate)
        {
             return UserBL.UpdateCustomer(new DTO.Customer(firstName, lastName, phone, address, city, password, gmail, birthDate),id);     
        }
        // id קבלת פרטי הלקוח לפי
        [Route("GetCustomer/{id}")]
        public DTO.Customer GetCustomer(int id)
        {
            return UserBL.CustonerID(id);
        }
        //הסרת לקוח
        [Route("GetDelateCustomer/{id}")]
        public int GetDelateCustomer(string id)
        {
          return UserBL.DelateCustomer(id);
        }
        //הזמנות של לקוח
        [Route("GetOrdersDetailc/{id}")]
        public List<DTO.Sal> GetOrdersDetailc(int id)
        {
            return UserBL.Sal(id);
        }
      
    }
}