using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
   public class Worker : Person
   {
        public int WorkerId { get; set; }
        public string PersonId { get; set; }
        public string Role { get; set; }
        public double Hour { get; set; }
        public double Bonus { get; set; }
        public double Salary { get; set; }
        public double SalaryOfHour { get; set; }
        public Worker()
        {
            
        }
        public Worker(string id, string firstName, string lastName, string phone, string address, string city, string password, string gmail, int Id, string personId, string role, double hour, double bonus, double salary, double salaryOfHour) 
            : base(id, firstName, lastName, phone, address, city, password, gmail)
        {
            PersonId = personId;
            Role = role;
            Hour = hour;
            Bonus = bonus;
            Salary = salary;
            SalaryOfHour = salaryOfHour;
        }
        public Worker(string id,string firstName, string lastName,  string phone,
           string address, string city, string password,string gmail,  string role) 
            : base( firstName, lastName, phone, address, city, password, gmail)
        {
            PersonId = id;
            Role = role;
        }
        public Worker( string firstName, string lastName, string phone,
          string address, string city, string password, string gmail, string role)
           : base(firstName, lastName, phone, address, city, password, gmail)
        {
         
            Role = role;
        }

        public Worker(int id)
        {
            this.WorkerId=id;
        }
        public static DAL.Worker ConvertUserToDAL(Worker worker)
        {
            var user = new DAL.Person()
            {
                Id = worker.PersonId,
                FirstName = worker.FirstName,
                LastName = worker.LastName,
                Phone = worker.Phone,
                Address = worker.Address,
                City = worker.City,
                Password = worker.Password,
                Gmail = worker.Gmail,
            };
            return new DAL.Worker()
            {
                PersonId=worker.PersonId,
                Role = worker.Role,
                Person = user,
            };
        }
        public static Worker ConvertUserToDTO(DAL.Worker worker,DAL.Person person)
        {
            return new Worker()
            {
                PersonId= person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Phone = person.Phone,
                Address = person.Address,
                City = person.City,
                Password = null, //לא מחזירים סיסמה ללקוח
                Gmail = person.Gmail,
                Role = worker.Role,
                Hour =worker.Hour,
                Bonus = worker.Bonus,
                Salary= worker.Salary,
                SalaryOfHour = worker.SalaryOfHour
            };
        }

    }
}
