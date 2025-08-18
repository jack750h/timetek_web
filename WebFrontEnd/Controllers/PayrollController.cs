using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class PayrollController : Controller
    {
        private PayrollService payrollService = new PayrollService();
        private LookupsService lookupsService = new LookupsService();
        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        #region TestMethods
        public ActionResult SelectPayWeek()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayWeeks = lookupsService.GetPayPeriods();

                return View();
            }
        }

        [HttpPost]
        public ActionResult SelectPayWeek(int payWeekNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayWeeks = lookupsService.GetPayPeriods();

                if(payrollService.DoesDataExist(payWeekNo) == 0)
                {
                    payrollService.GeneratePayrollReport(payWeekNo);
                }

                return RedirectToAction("PayrollReportDisplay", new { payWeekNo });
            }
        }

        public ActionResult PayrollReportDisplay(int payWeekNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                (ReportViewer reportViewer, int count) = GeneratePayrollReport(payWeekNo);
                ViewBag.Count = count;
                ViewBag.ReportViewer = reportViewer;

                return View();
            }
        }

        public ActionResult SelectDay()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult SelectDay(DateTime? date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (!date.HasValue)
                {
                    ViewBag.Msg = "Date is required.";
                    return View();
                }
                if (date.Value > DateTime.Now)
                {
                    ViewBag.Msg = "Date cannot be in the future.";
                    return View();
                }

                return RedirectToAction("DisplayPayrollReport", new { date = date.Value });
            }
        }

        public ActionResult DisplayPayrollReport(DateTime date)
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                (ReportViewer reportViewer, int count) = GeneratePayrollReport(date);
                ViewBag.Count = count;
                ViewBag.ReportViewer = reportViewer;

                return View();
            }
        }
        #endregion

        #region Public Methods
        //public ActionResult PayrollReportPickJob()
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Permission", "Login");
        //    }
        //    else
        //    {
        //        return View(new Job());
        //    }
        //}

        //[HttpPost]
        //public JsonResult GetFuncNames(string Prefix)
        //{
        //    //Note : you can bind same list from database  
        //    List<Job> ObjList = lookupsService.GetJobs();
        //    //Searching records from list using LINQ query  
        //    var Name = (from N in ObjList
        //                where N.Description.ToLower().Contains(Prefix.ToLower())
        //                select new { N.Description });
        //    return Json(Name, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult PayrollReportPickJob(Job func)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Permission", "Login");
        //    }
        //    else
        //    {
        //        int funcID;

        //        if (string.IsNullOrEmpty(func.Description) || string.IsNullOrWhiteSpace(func.Description))
        //        {
        //            ViewBag.Msg = "Job is required.";
        //            return View(func);
        //        }

        //        if (func.Description.Length > 4)
        //            funcID = Convert.ToInt32(func.Description.Substring(0, 3).Trim());
        //        else
        //        {
        //            if (!int.TryParse(func.Description, out funcID))
        //            {
        //                ViewBag.Msg = "That is not a valid Job.";
        //                return View(func);
        //            }
        //        }
        //        return RedirectToAction("PayrollReport", new { funcID });
        //    }
        //}

        //public ActionResult PayrollReport(int funcID)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Permission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.FuncID = funcID;

        //        List<PayPeriod> payPeriods = lookupsService.GetPayPeriods();
        //        ViewBag.PayPeriods = payPeriods;

        //        (ReportViewer reportViewer, int count) = GeneratePayrollReport(funcID, payPeriods[0].PayWeekNo, Convert.ToDateTime(payPeriods[0].StartDate.Trim()), Convert.ToDateTime(payPeriods[0].EndDate.Trim()));
        //        ViewBag.Count = count;
        //        ViewBag.ReportViewer = reportViewer;

        //        return View();
        //    }
        //}

        //[HttpPost]
        //public ActionResult PayrollReport(int funcID, int payWeekNo)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Permission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.FuncID = funcID;

        //        List<PayPeriod> payPeriods = lookupsService.GetPayPeriods();
        //        ViewBag.PayPeriods = payPeriods;

        //        PayPeriod payPeriod = payPeriods.Find(x => x.PayWeekNo == payWeekNo);

        //        (ReportViewer reportViewer, int count) = GeneratePayrollReport(funcID, payWeekNo, Convert.ToDateTime(payPeriod.StartDate.Trim()), Convert.ToDateTime(payPeriod.EndDate.Trim()));
        //        ViewBag.Count = count;
        //        ViewBag.ReportViewer = reportViewer;

        //        return View();
        //    }
        //}
        #endregion

        #region Private Methods
        //private (ReportViewer, int) GeneratePayrollReport(int funcID, int payWeekNo, DateTime startDate, DateTime endDate)
        //{
        //    ReportViewer reportViewer = new ReportViewer();
        //    reportViewer.ProcessingMode = ProcessingMode.Local;
        //    reportViewer.AsyncRendering = false;
        //    reportViewer.SizeToReportContent = true;
        //    reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\PayrollReport.rdlc";
        //    DataTable dt = payrollService.GetPayrollDetails(funcID, payWeekNo, startDate);
        //    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("PayrollReportInfo", dt));
        //    ReportParameter start = new ReportParameter("startDate", startDate.ToString("dddd, MMMM dd, yyyy"));
        //    reportViewer.LocalReport.SetParameters(start);
        //    ReportParameter end = new ReportParameter("endDate", endDate.ToString("dddd, MMMM dd, yyyy"));
        //    reportViewer.LocalReport.SetParameters(end);
        //    ReportParameter func = new ReportParameter("funcID", funcID.ToString());
        //    reportViewer.LocalReport.SetParameters(func);
        //    int count = dt.Rows.Count;
        //    return (reportViewer, count);
        //}

        private (ReportViewer, int) GeneratePayrollReport(int payWeekNo)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\PayrollReport2.rdlc";
            List<Payroll> info = payrollService.GetPayrollReport(payWeekNo);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("PayrollReportInfo", info));
            int count = info.Count();
            return (reportViewer, count);
        }

        private (ReportViewer, int) GeneratePayrollReport(DateTime date)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\PayrollReport2.rdlc";
            List<Payroll> info = payrollService.GetPayrollReportByDate(date);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("PayrollReportInfo", info));
            int count = info.Count();
            return (reportViewer, count);
        }
        #endregion
    }
}