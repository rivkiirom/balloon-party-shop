using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    class ProductsType
    {
        public int ID { get;  }
        public string ProductType { get; set; }

        public ProductsType( string productType)
        {
            ProductType = productType;
        }
        public ProductsType(int iD, string productType)
        {
            ID = iD;
            ProductType = productType;
        }
    }
}
