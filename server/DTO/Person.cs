using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
   public class Person
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gmail { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Password { get; set; }


        public Person()
        {

        }
        public Person(string password, string firstName, string lastName)
        {
            Password = password;
            FirstName = firstName;
            LastName = lastName;
        }
        public Person(string firstName, string lastName, string phone, string address, string city, string password,string gmail)
        {
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Address = address;
            City = city;
            Password = password;
            Gmail = gmail;
        }
        public Person(string id, string firstName, string lastName, string phone, string address, string city, string password, string gmail)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Address = address;
            City = city;
            Password = password;
            Gmail = gmail;
        }
        public static DAL.Person ConvertWorkerToDAL(Person worker)
        {
            return new DAL.Person()
            {
                FirstName = worker.FirstName,
                LastName = worker.LastName,
                Password = worker.Password
            };
        }
        public static Person ConvertWorkerToDTO(DAL.Person worker)
        {
            return new Person()
            {
                FirstName = worker.FirstName,
                LastName = worker.LastName,
                Password = null //לא מחזירים סיסמה ללקוח
            };
        }
  

        public override string ToString()
        {

            return this.Id + ": " + this.LastName + " " + this.FirstName;
        }
    }
}

