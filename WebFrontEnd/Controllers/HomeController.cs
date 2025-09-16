using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.ActiveSection = "DashBoard";
            return View();
        }
    }
}