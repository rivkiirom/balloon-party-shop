using DTO;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using System.Xml.Serialization;


namespace BLL
{
    public class OrderBL
    {
        //עדכון שנשלח
        public static void updateSend(int ID)
        {
            ProductDalDB.GetUpdateSendDB(ID);
        }
        //האם נשלח
        public static bool ISent(int productID)
        {
            return ProductDalDB.ISentDB(productID);
        }
    }
}
