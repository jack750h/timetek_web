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
        private readonly LookupsService lookups = new LookupsService();

        public ActionResult Index()
        {
            ViewBag.ActiveSection = "DashBoard";

            ViewBag.ClocksOfflineCount = lookups.GetClocksOfflineCount();
            ViewBag.ScalesOfflineCount = lookups.GetScalesOfflineCount();
            ViewBag.Empl_IN_Count = lookups.GetEmpl_IN_Count();
            ViewBag.ScanQueueCount = lookups.GetScanQueueCount();

            return View();
        }
    }
}