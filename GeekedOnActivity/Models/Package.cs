using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace GeekedOnActivity.Models
{
    public class Package
    {
        [Key]
        public int Package_Id { get; set; }
        public string Package_Name { get; set; }
        
    }

    
}
  