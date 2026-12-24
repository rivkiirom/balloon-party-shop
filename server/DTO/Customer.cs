using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class Customer : Person
    {
        public int CustomerId { get; set; }
        public string PersonID { get; set; }
        public string ClubNumber { get; set; }
        public int Credits { get; set; } 
        public System.DateTime birthDate { get; set; }
        public DateTime BirthDate
        {
            get { return birthDate; }
            set
            {
                if (value.Year < DateTime.Now.Year)
                    birthDate = value;
            }
        }
        public Customer(string firstName)
        {
            BirthDate = new DateTime(2020, 1, 1);
        }
        public Customer()
        {
        }
        public Customer(string firstName, string lastName, string id, string gmail, string phone,
            string address, string city, string password, string PersonID, int credits, string clubNumber, DateTime birthDate)
            : base(id, firstName, lastName, phone, address, city, password, gmail)
        {
            this.PersonID = PersonID;
            Credits = credits;
            ClubNumber = clubNumber;
            this.BirthDate = birthDate;
        }

        public Customer(string firstName, string lastName, string PersonID, string gmail, string phone,
            string address, string city, string password, DateTime birthDate)
            : base(PersonID, firstName, lastName,phone, address, city, password,gmail)
        {
            this.PersonID = PersonID;
            this.BirthDate = birthDate;
        }

        public Customer(string firstName, string lastName, string phone,
           string address, string city, string password, string gmail, DateTime birthDate)
            : base(firstName, lastName, phone, address, city, password, gmail)
        {
     
            this.BirthDate = birthDate;
        }
   
      

        public static DAL.Customer ConvertUserToDAL(Customer customer)
        {
            var user = new DAL.Person() {
                Id = customer.PersonID,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Phone = customer.Phone,
                Address = customer.Address,
                City = customer.City,
                Password = customer.Password,
                Gmail = customer.Gmail,
            };
            return new DAL.Customer()
            {
                PersonID= customer.PersonID,
                BirthDate = customer.BirthDate,
                Person=user,
            };
        }
  
        public static DTO.Customer ConvertUserToDTO(DAL.Customer customer ,DAL.Person person)
        {
            
            return new DTO.Customer()
            {
            PersonID=person.Id,          
            FirstName = person.FirstName,
            LastName = person.LastName,
            Phone = person.Phone,
            Address = person.Address,
            City = person.City,
            Password = null, //לא מחזירים סיסמה ללקוח
            birthDate=customer.BirthDate,
            BirthDate = customer.BirthDate,
            ClubNumber=customer.ClubNumber,           
            Gmail = person.Gmail,
            Credits = customer.Credits == null ? 0 : (int)customer.Credits
        };
            
        }
    }
}