using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;


namespace TravelTripProje.Models.Siniflar
{
    public class Context: DbContext
    {
        public Context() : base("name=Context")
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Adres> Adress { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Hakkimizda> Hakkimizdas{ get; set; }
        public DbSet<Iletisim> Iletisims{ get; set; }
        public DbSet<Yorumlar> Yorumlars { get; set; }

     

    }


}