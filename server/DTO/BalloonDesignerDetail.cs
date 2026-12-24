using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
   public class BalloonDesignerDetail
   {
        public int Id { get; set; }
        public int BalloonDdesignerID { get; set; }
        public int BalloonID { get; set; }
        public int Amount { get; set; }

        public BalloonDesignerDetail( int balloonID, int amount,int balloonDdesignerID)
        {
            BalloonID = balloonID;
            Amount = amount;
            BalloonDdesignerID = balloonDdesignerID;
        }
        public static DAL.BalloonDesignerDetail ConvertBalloonDesignerToDAL(BalloonDesignerDetail bdt)
        {
            return new DAL.BalloonDesignerDetail()
            { Amount=bdt.Amount,
            BalloonID=bdt.BalloonID,
            BalloonDdesignerID=bdt.BalloonDdesignerID
            };

        }
     
    }
}
