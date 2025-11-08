using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProje.Models.Siniflar;

namespace TravelTripProje.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        Context c = new Context();
        public ActionResult Index()
        {
            var Degerler = c.Blogs
        .OrderByDescending(x => x.ID) // En son eklenen 5 blog
        .Take(5)
        .ToList();
            return View(Degerler);
        }


        public ActionResult About()
        {
            return View();
        }

        public PartialViewResult Partial1()
        {
            var Deger = c.Blogs.Take(10).ToList();
            return PartialView(Deger);


        }


        public PartialViewResult Partial2() {

            var Deger1 = c.Blogs.Take(4).ToList();
            return PartialView(Deger1);

        }



        public PartialViewResult Partial3()
        {

            var Deger2 = c.Blogs.Take(4).OrderByDescending(x=>x.ID).ToList();
            return PartialView(Deger2);
        }


        }
    }