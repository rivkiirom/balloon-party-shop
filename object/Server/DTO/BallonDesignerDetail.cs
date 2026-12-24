using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
   public class BallonDesignerDetail
   {
        public int Id { get; set; }
        public int BallonDdesignerID { get; set; }
        public int BallonID { get; set; }
        public int Amount { get; set; }

        public BallonDesignerDetail( int ballonID, int amount,int ballonDdesignerID)
        {
            BallonID = ballonID;
            Amount = amount;
            BallonDdesignerID = ballonDdesignerID;
        }
        public static DAL.BallonDesignerDetail ConvertBallonDesignerToDAL(BallonDesignerDetail bdt)
        {
            return new DAL.BallonDesignerDetail()
            { Amount=bdt.Amount,
            BallonID=bdt.BallonID,
            BallonDdesignerID=bdt.BallonDdesignerID
            };

        }
     
    }
}
