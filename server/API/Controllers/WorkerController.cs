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
    [RoutePrefix("api/worker")]
    public class WorkerController : ApiController
    {
        //להכנסת פרטי עובד
        [HttpPost]
        [Route("AddNewWorker")]
        public int AddNewWorker([FromBody] DTO.Worker worker)
        {
            return UserBL.AddNewWorker(worker);
        }
        //בדיקה האם המשתמש קיים אם הוא מנהל או עובד
        [HttpPost]
        [Route("Login")]
        public string Login([FromBody] DTO.Person login)
        {
            if (login == null)
                return " 0";
            return UserBL.EnterWorker(login.Password, login.FirstName, login.LastName);
        }
        //רשימת כל העובדים 
        [Route("GetAllWorker")]
        public List<Worker> GetAllWorker()
        {
            //העברה לגורם המטפל
            List<Worker> workers = UserBL.GetAllWorker();
            //החזרת התשובה למשתשמש
            return workers;
        }   
        //החזרת המשכורת ותפקיד העובד
        [Route("GetSalaryWorker/{id}")]
        public string GetSalaryWorker(string id)
        {
            //העברה לגורם המטפל
            string salary = UserBL.GetSalaryOfWorker(id);
            //החזרת התשובה למשתשמש
            return salary;
        }
        //החזרת משכורת העובד
        [Route("GetEnterSalaryOfWorker/{id}/{hour}")]
        public void GetEnterSalaryOfWorker(string id, float hour)
        {
            UserBL.GetEnterSalaryWorker(id, hour);
        }
        //עדכון פרטי העובד
        [HttpPost]
        [Route("UpdateWorker")]
        public int UpdateWorker([FromBody] DTO.Worker worker)
        {
            return UserBL.UpdateWorker(worker);
        }
        // id קבלת פרטי העובד לפי
        [Route("GetWorker/{id}")]
        public DTO.Worker GetWorker(string id)
        {
            return UserBL.WorkerID(id);
        }
        //הסרת עובד
        [Route("GetDeleteWorker/{id}")]
        public int GetDeleteWorker(string id)
        {
            return UserBL.DeleteWorker(id);
        }
    }
}