using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProje.Models.Siniflar;

namespace TravelTripProje.Controllers
{
    public class iletisimController : Controller
    {
        // GET: iletisim
        Context c = new Context();

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }




        [HttpPost]
        public ActionResult Index(Iletisim p) { 
        
            c.Iletisims.Add(p);       // DbSet<Iletisim> Iletisims { get; set; } olmalı
            c.SaveChanges();
            ViewBag.Message = "Mesajınız başarıyla gönderildi!";
        
        return View();
        }
    }
}