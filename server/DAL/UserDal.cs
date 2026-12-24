using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
   public class UserDal
    {
        public string Name { get; set; }
        public int MyAge { get; set; }
        public string Pass { get; set; }

        public UserDal(string name, int myAge, string pass)
        {
            Name = name;
            MyAge = myAge;
            Pass = pass;
        }

        public UserDal()
        {
        }
        //public static UserDal ConvertUserToDAL()
    }
}
