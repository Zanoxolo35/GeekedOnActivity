using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.Entity;

namespace GeekedOnActivity.Models
{
    public class GeekedContext:DbContext
    {
        public GeekedContext() : base("GeekFlix")
        {
        }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<Package> Packages { get; set; }
    }
}