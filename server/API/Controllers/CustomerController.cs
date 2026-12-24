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
        [HttpPost]
        [Route("AddNewUser")]
        public int AddNewUser([FromBody] DTO.Customer customer)
        {
            return UserBL.AddUser(customer);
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
        [HttpPost]
        [Route("Promotional/{id}")]
        public void Promotional(string id)
        {
            UserBL.GetPromotionalOfCustomer(id);
        }
        //עדכון נתוני הלקוח
        [HttpPost]
        [Route("UpdateCustomer/{id}")]
        public int UpdateCustomer(int id, [FromBody] DTO.Customer customer)
        {
            return UserBL.UpdateCustomer(customer, id);
        }
        // id קבלת פרטי הלקוח לפי
        [Route("GetCustomer/{id}")]
        public DTO.Customer GetCustomer(int id)
        {
            return UserBL.CustonerID(id);
        }
        //הסרת לקוח
        [HttpDelete]
        [Route("DeleteCustomer/{id}")]
        public int DeleteCustomer(string id)
        {
          return UserBL.DeleteCustomer(id);
        }
        //הזמנות של לקוח
        [Route("GetOrdersDetailc/{id}")]
        public List<DTO.Sal> GetOrdersDetailc(int id)
        {
            return UserBL.Sal(id);
        }
      
    }
}