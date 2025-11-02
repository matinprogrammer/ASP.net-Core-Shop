using Shop.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Shop.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Slider()
        {
            return PartialView();
        }

        [ShopAuthorize(Roles = "admin")]
        [Route("Aboutus")]
        public ActionResult AboutUs()
        {
            return View();
        }
    }
}