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
        //הכנסת שעות העובד (השעות בגוף הבקשה, כי מספר עם נקודה בכתובת לא עובר ב-IIS)
        [HttpPost]
        [Route("EnterSalaryOfWorker/{id}")]
        public void EnterSalaryOfWorker(string id, [FromBody] HoursRequest r)
        {
            UserBL.GetEnterSalaryWorker(id, r == null ? 0 : r.Hour);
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
        [HttpDelete]
        [Route("DeleteWorker/{id}")]
        public int DeleteWorker(string id)
        {
            return UserBL.DeleteWorker(id);
        }
    }

    //גוף הבקשה לדיווח שעות
    public class HoursRequest
    {
        public float Hour { get; set; }
    }
}