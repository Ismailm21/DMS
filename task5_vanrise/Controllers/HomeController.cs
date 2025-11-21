using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace task5_vanrise.Controllers
{

    public class HomeController : Controller
    {

        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            return View();
        }
        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult ClientView()
        {
            ViewBag.Title = "Clients Page";
            return View();
        }
        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult PhoneView()
        {
            ViewBag.Title = "Phone Page";
            return View();
        }
        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult ReservationView()
        {
            ViewBag.Title = "Reservation Page";
            return View();
        }
        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult ClientTypesView()
        {
            ViewBag.Title = "Clients Types Page";
            return View();
        }
        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult PhoneReportsView()
        {
            ViewBag.Title = "Phone Report Page";
            return View();
        }
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View("~/Views/Auth/Login.cshtml");
        }


    }


    
}
