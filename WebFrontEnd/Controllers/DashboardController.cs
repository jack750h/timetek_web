using Model;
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
    public class DashboardController : Controller
    {
        private DashboardService dashboardService = new DashboardService();
        private LookupsService lookups = new LookupsService();
        public ActionResult Index()
        {
            ViewBag.EmployeeList = lookups.GetEmployees();

            return View();
        }

        public JsonResult GetWeekHours(DateTime date, int employeeID)
        {
            List<Hours> hours = dashboardService.GetWeekHours(employeeID, date);

            return Json(new { success = true, data = hours }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLastScan()
        {
            DateTime? lastScan = dashboardService.GetLastScan();

            return Json(new { success = true, data = lastScan }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkedDay(DateTime date)
        {
            List<int> emplNos = dashboardService.GetWorkedDay(date);

            return Json(new { success = true, data = emplNos }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkedWeek(DateTime date)
        {
            List<int> emplNos = dashboardService.GetWorkedWeek(date);

            return Json(new { success = true, data = emplNos }, JsonRequestBehavior.AllowGet);
        }

        public PartialViewResult HoursCardList(List<Hours> hoursList)
        {
            return PartialView("_HoursCardList", hoursList);
        }

    }
}