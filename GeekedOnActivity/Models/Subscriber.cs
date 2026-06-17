using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
namespace GeekedOnActivity.Models
{
    public class Subscriber
    {
        [Key]
        public int Subscriber_Id { get; set; }
        public string Subscriber_Name { get; set; }
        public string Subscriber_Email { get; set; }
        public int Months_Subscribed { get; set; }
        public int SbscriptionFee { get; set; }

        public virtual Package Package { get; set; }
        public int Package_Id { get; set; }


        public double CalculateFee()
        {
            GeekedContext db = new GeekedContext();
            var packageName = (from p in db.Packages
                               where p.Package_Id == Package_Id
                               select p.Package_Name).FirstOrDefault();
            if (packageName == "Standard")
            {
                return Months_Subscribed * 80;
            }
            else if (packageName == "Premium")
            {
                return Months_Subscribed * 150;
            }

            else
            {
                return 0;

            }



        }
    }
}