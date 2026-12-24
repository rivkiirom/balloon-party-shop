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
        [Route("GetAddNewWorker/{id}/{firstName}/{lastName}/{phone}/{address}/{city}/{password}/{gmail}/{role}")]
        public int GetAddNewWorker( string id,string firstName, string lastName,  string phone,
           string address, string city, string password,string gmail,  string role)
        {
            return UserBL.AddNewWorker(new Worker(id, firstName, lastName, phone, address, city, password, gmail, role));
        }
        //בדיקה האם המשתמש קיים אם הוא מנהל או עובד  
        [Route("GetWorker/{password}/{firstName}/{lastName}")]
        public string GetWorker(string password, string firstName, string lastName)
        {
            return UserBL.EnterWorker(password, firstName, lastName);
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
        [Route("GetUpdateWorker/{id}/{firstName}/{lastName}/{phone}/{address}/{city}/{password}/{gmail}/{role}")]
        public int GetUpdateWorker(string id, string firstName, string lastName, string phone,
           string address, string city, string password, string gmail, string role)
        {
           return  UserBL.UpdateWorker(new Worker(id, firstName, lastName, phone, address, city, password, gmail, role));
        }
        // id קבלת פרטי העובד לפי
        [Route("GetWorker/{id}")]
        public DTO.Worker GetWorker(string id)
        {
            return UserBL.WorkerID(id);
        }
        //הסרת עובד
        [Route("GetDelateWorker/{id}")]
        public int GetDelateWorker(string id)
        {
            return UserBL.DelateWorker(id);
        }
    }
}