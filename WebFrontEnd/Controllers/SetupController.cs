using Model;
using Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AdminAuthorize]
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();
        private List<RoundRule> roundRules = new List<RoundRule>
        {
            new RoundRule { ID = 1, Name = "No_Round" },
            new RoundRule { ID = 2, Name = "Ignore" },
            new RoundRule { ID = 3, Name = "Replace w/ Out" },
            new RoundRule { ID = 4, Name = "Rnd_Up_15Min" },
            new RoundRule { ID = 5, Name = "Rnd_Up_30Min" },
            new RoundRule { ID = 6, Name = "Rnd_Up_Hr" },
            new RoundRule { ID = 7, Name = "Rnd_To_15Min" },
            new RoundRule { ID = 8, Name = "Rnd_To_30Min" },
            new RoundRule { ID = 9, Name = "Rnd_To_Hr" },
            new RoundRule { ID = 10, Name = "Rnd_Back_15Min" },
            new RoundRule { ID = 11, Name = "Rnd_Back_30Min" },
            new RoundRule { ID = 12, Name = "Rnd_Back_Hr" },
            new RoundRule { ID = 13, Name = "OT_Prior" }
        };

        private List<string> yesNo = new List<string>
        {
            "Y",
            "N"
        };

        public List<string> genders = new List<string>
        {
            "Male",
            "Female",
            "Other",
            "Masculin",
            "Feminin",
            "Autre"
        };

        public ActionResult Index()
        {
            ViewBag.ActiveSection = "Setup";
            return View();
        }

        #region Job
        public ActionResult ViewJobs()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetJobs());
        }

        [HttpPost]
        public JsonResult SaveJob(Job model)
        {
            ViewBag.ActiveSection = "Setup";
            if (service.EditJob(model))
            {
                return Json(new { success = true, message = "Job saved successfully." });
            }

            return Json(new { success = false, message = "Failed to save job." });
        }

        public ActionResult EditJob(int? id)
        {
            ViewBag.ActiveSection = "Setup";
            if (id == null)
                return RedirectToAction("ViewJobs");

            var job = service.GetJob(id.Value);

            if (job == null)
                return RedirectToAction("ViewJobs");

            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();

            return View(job);
        }

        [HttpPost]
        public ActionResult EditJob(Job info)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();

            if (ModelState.IsValid)
            {
                if (!service.EditJob(info))
                {
                    ViewBag.Msg = "There was a problem editing that job, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewJobs");
            }

            return View(info);
        }

        public ActionResult AddJob()
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();
            //ViewBag.DefaultJobID = service.GetNextAvailableJobID();
            return View(new Job
            {
                JobID = service.GetNextAvailableJobID(),
                Enabled = true
            });
        }

        [HttpPost]
        public ActionResult AddJob(Job info)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();

            if (ModelState.IsValid)
            {
                if (lookups.FindMatchingJobID(info.JobID) == true)
                {
                    ViewBag.Msg = "This job number already exists. Please choose another one.";
                    return View(info);
                }

                if (service.AddJob(info) == -1)
                {
                    ViewBag.Msg = "There was a problem adding that job, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewJobs");
            }

            return View(info);
        }
        #endregion

        #region Department
        public ActionResult ViewDepartments()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetDepartments());
        }

        [HttpPost]
        public JsonResult SaveDepartment(Department model)
        {
            ViewBag.ActiveSection = "Setup";
            if (service.EditDepartment(model))
            {
                return Json(new { success = true, message = "Department saved successfully." });
            }

            return Json(new { success = false, message = "Failed to save department." });
        }

        public ActionResult EditDepartment(int? id)
        {
            ViewBag.ActiveSection = "Setup";
            if (id == null)
                return RedirectToAction("ViewDepartments");

            var department = service.GetDepartment(id.Value);

            if (department == null)
                return RedirectToAction("ViewDepartments");

            return View(department);
        }

        [HttpPost]
        public ActionResult EditDepartment(Department info)
        {
            ViewBag.ActiveSection = "Setup";
            if (ModelState.IsValid)
            {
                if (!service.EditDepartment(info))
                {
                    ViewBag.Msg = "There was a problem editing that department, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewDepartments");
            }

            return View(info);
        }

        public ActionResult AddDepartment()
        {
            ViewBag.ActiveSection = "Setup";
            return View(new Department
            {
                Enabled = true
            });
        }

        [HttpPost]
        public ActionResult AddDepartment(Department info)
        {
            ViewBag.ActiveSection = "Setup";
            if (ModelState.IsValid)
            {
                var newDepartmentID = service.AddDepartment(info);

                if (newDepartmentID == -1)
                {
                    ViewBag.Msg = "There was a problem adding that department, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewDepartments");
            }

            return View(info);
        }
        #endregion

        #region Pay Rate
        public ActionResult ViewPayRates()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetPayRates());
        }

        public ActionResult EditPayRate(string id)
        {
            ViewBag.ActiveSection = "Setup";
            if (id == null)
                return RedirectToAction("ViewPayRates");

            var payRate = service.GetPayRate(id);

            if (payRate == null)
                return RedirectToAction("ViewPayRates");

            ViewBag.OldPayCode = payRate.PayCode;

            return View(payRate);
        }

        [HttpPost]
        public ActionResult EditPayRate(PayRate info, string oldPayCode)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.OldPayCode = oldPayCode;

            if (ModelState.IsValid)
            {
                CommandStatus status = service.EditPayRate(info, oldPayCode);

                if (status != CommandStatus.Success)
                {
                    ViewBag.Msg = $"{status.GetMessage("Pay Code")}";
                    return View(info);
                }

                return RedirectToAction("ViewPayRates");
            }

            return View(info);
        }

        public ActionResult AddPayRate()
        {
            ViewBag.ActiveSection = "Setup";
            return View(new PayRate
            {
                Enabled = true
            });
        }

        [HttpPost]
        public ActionResult AddPayRate(PayRate info)
        {
            ViewBag.ActiveSection = "Setup";
            if (ModelState.IsValid)
            {
                CommandStatus status = service.AddPayRate(info);

                if (status != CommandStatus.Success)
                {
                    ViewBag.Msg = $"{status.GetMessage("Pay Code")}";
                    return View(info);
                }

                return RedirectToAction("ViewPayRates");
            }

            return View(info);
        }

        [HttpPost]
        public JsonResult SavePayRate(PayRate rate, string OldPayCode)
        {
            ViewBag.ActiveSection = "Setup";
            CommandStatus status = service.EditPayRate(rate, OldPayCode);

            if (status == CommandStatus.Success)
            {
                return Json(new { success = true, message = "Pay Rate saved successfully." });
            }

            return Json(new { success = false, message = status.GetMessage("Pay Rate") });
        }
        #endregion

        #region Employee
        public ActionResult ViewEmployees()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetEmployees());
        }

        public ActionResult EditEmployee(int? id)
        {
            ViewBag.ActiveSection = "Setup";
            if (id == null)
                return RedirectToAction("ViewEmployees");

            var emp = service.GetEmployee(id.Value);

            if (emp == null)
                return RedirectToAction("ViewEmployees");

            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();
            ViewBag.PayRates = service.GetPayRates();
            ViewBag.Supervisors = lookups.GetSupervisors();
            ViewBag.Categories = lookups.GetCategories();
            ViewBag.Shifts = lookups.GetShifts();
            ViewBag.Jobs = lookups.GetJobs();
            ViewBag.Genders = genders;

            return View(emp);
        }

        [HttpPost]
        public ActionResult EditEmployee(Employee info)
        {
            ViewBag.ActiveSection = "Setup";
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            string extension = null;

            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();
            ViewBag.PayRates = service.GetPayRates();
            ViewBag.Supervisors = lookups.GetSupervisors();
            ViewBag.Categories = lookups.GetCategories();
            ViewBag.Shifts = lookups.GetShifts();
            ViewBag.Jobs = lookups.GetJobs();

            ViewBag.Genders = genders;

            if (info.LogoUpload != null && info.LogoUpload.ContentLength > 0)
            {
                extension = Path.GetExtension(info.LogoUpload.FileName);

                if (!allowedExtensions.Contains(extension.ToLower()))
                {
                    ModelState.AddModelError("LogoUpload", "Only image files (.jpg, .jpeg, .png, .gif, .webp) are allowed.");
                    return View(info);
                }
            }

            if (ModelState.IsValid)
            {
                string path = null;

                if (info.LogoUpload != null && info.LogoUpload.ContentLength > 0)
                {
                    var uploadDir = Server.MapPath("~/Content/Uploads");

                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    if (info.LogoURL != null) // existing image ?? i think ??
                    {
                        var oldPath = Path.Combine(uploadDir, info.LogoURL);

                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    var fileName = Path.GetFileName($"{info.LastName}{info.FirstName}_{Guid.NewGuid()}{extension}");
                    path = Path.Combine(uploadDir, fileName);
                    info.LogoUpload.SaveAs(path);

                    info.LogoURL = fileName;
                }

                if (!service.EditEmployee(info))
                {
                    if (path != null && System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }

                    ViewBag.Msg = "There was a problem editing that employee, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewEmployees");
            }

            return View(info);
        }

        public ActionResult AddEmployee()
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();
            ViewBag.PayRates = service.GetPayRates();
            ViewBag.Supervisors = lookups.GetSupervisors();
            ViewBag.Categories = lookups.GetCategories();
            ViewBag.Shifts = lookups.GetShifts();
            ViewBag.Jobs = lookups.GetJobs();

            ViewBag.Genders = genders;

            return View(new Employee
            {
                Enabled = true
            });
        }

        [HttpPost]
        public ActionResult AddEmployee(Employee info)
        {
            ViewBag.ActiveSection = "Setup";
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            string extension = null;

            ViewBag.Departments = service.GetDepartments();
            ViewBag.Locations = lookups.GetLocations();
            ViewBag.PayRates = service.GetPayRates();
            ViewBag.Supervisors = lookups.GetSupervisors();
            ViewBag.Categories = lookups.GetCategories();
            ViewBag.Shifts = lookups.GetShifts();
            ViewBag.Jobs = lookups.GetJobs();

            ViewBag.Genders = genders;

            if (info.LogoUpload != null && info.LogoUpload.ContentLength > 0)
            {
                extension = Path.GetExtension(info.LogoUpload.FileName);

                if (!allowedExtensions.Contains(extension.ToLower()))
                {
                    ModelState.AddModelError("LogoUpload", "Only image files (.jpg, .jpeg, .png, .gif, .webp) are allowed.");
                    return View(info);
                }
            }
            
            if (ModelState.IsValid)
            {
                string path = null;

                if (info.LogoUpload != null && info.LogoUpload.ContentLength > 0)
                {
                    var uploadDir = Server.MapPath("~/Content/Uploads");

                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    var fileName = Path.GetFileName($"{info.LastName}{info.FirstName}_{Guid.NewGuid()}{extension}");
                    path = Path.Combine(uploadDir, fileName);
                    info.LogoUpload.SaveAs(path);

                    info.LogoURL = fileName;
                }

                var newEmployeeID = service.AddEmployee(info);

                if (newEmployeeID == -1)
                {
                    if (path != null && System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }

                    ViewBag.Msg = "There was a problem adding that employee, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                info.EmployeeID = newEmployeeID;

                return RedirectToAction("EmployeeCardRegistration", new { employeeID = info.EmployeeID });
            }

            return View(info);
        }

        public ActionResult EmployeeCardRegistration(int? employeeID)
        {
            ViewBag.ActiveSection = "Setup";
            if (employeeID == null)
                return RedirectToAction("ViewEmployees");

            var emp = service.GetEmployee(employeeID.Value);

            if (emp == null)
                return RedirectToAction("ViewEmployees");

            ViewBag.EmployeeFullName = $"{emp.LastName}, {emp.FirstName}";

            return View(new Card
            {
                EmployeeID = emp.EmployeeID
            });
        }

        [HttpPost]
        public ActionResult EmployeeCardRegistration(Card card)
        {
            ViewBag.ActiveSection = "Setup";
            if (ModelState.IsValid)
            {
                CommandStatus status = service.AddCard(card);

                if (status != CommandStatus.Success)
                {
                    var emp = service.GetEmployee(card.EmployeeID.Value);

                    if (emp == null)
                        return RedirectToAction("ViewEmployees");

                    ViewBag.EmployeeFullName = $"{emp.LastName}, {emp.FirstName}";

                    ViewBag.Msg = $"{status.GetMessage("Card Number")}";
                    return View(card);
                }

                return RedirectToAction("ViewEmployees");
            }

            return View(card);
        }

        [HttpPost]
        public JsonResult ToggleEmployee(Employee emp)
        {
            ViewBag.ActiveSection = "Setup";
            if (service.ToggleEmployee(emp))
            {
                return Json(new { success = true, message = $"Employee was {(emp.Enabled ? "enabled" : "disabled")} successfully." });
            }

            return Json(new { success = false, message = $"Failed to {(emp.Enabled ? "enable" : "disable")} employee." });
        }

        #endregion

        #region Cards
        public ActionResult ViewCards()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetCards());
        }

        public ActionResult AddCard()
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Employees = service.GetEmployees().Where(e => e.Enabled && e.CardNumber == null);

            return View(new Card());
        }

        [HttpPost]
        public ActionResult AddCard(Card info)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Employees = service.GetEmployees().Where(e => e.Enabled && e.CardNumber == null);

            if (ModelState.IsValid)
            {
                CommandStatus status = service.AddCard(info);

                if (status != CommandStatus.Success)
                {
                    ViewBag.Msg = $"{status.GetMessage("Card")}";
                    return View(info);
                }

                return RedirectToAction("ViewCards");
            }

            return View(info);
        }

        [HttpPost]
        public JsonResult SaveCard(Card card)
        {
            ViewBag.ActiveSection = "Setup";
            CommandStatus status = service.EditCard(card);

            if (status == CommandStatus.Success)
            {
                return Json(new { success = true, message = "Card saved successfully." });
            }

            return Json(new { success = false, message = status.GetMessage("Card") });
        }

        public ActionResult DeleteCard(int? cardNo, int? emplNo)
        {
            ViewBag.ActiveSection = "Setup";
            if (cardNo == null || emplNo == null)
                return RedirectToAction("ViewCards");

            service.DeleteCard(cardNo.Value, emplNo.Value);

            return RedirectToAction("ViewCards");
        }

        #endregion

        #region Locations
        public ActionResult ViewLocations()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetLocations());
        }

        public ActionResult AddLocation()
        {
            ViewBag.ActiveSection = "Setup";
            return View(new Location());
        }

        [HttpPost]
        public ActionResult AddLocation(Location info)
        {
            ViewBag.ActiveSection = "Setup";
            if (ModelState.IsValid)
            {
                if (!service.AddLocation(info))
                {
                    ViewBag.Msg = "There was a problem saving that location, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewLocations");
            }

            return View(info);
        }

        public ActionResult EditLocation(int? id)
        {
            ViewBag.ActiveSection = "Setup";
            if (id == null)
                return RedirectToAction("ViewLocations");

            var location = service.GetLocation(id.Value);

            if (location == null)
                return RedirectToAction("ViewLocations");

            return View(location);
        }

        [HttpPost]
        public ActionResult EditLocation(Location info)
        {
            ViewBag.ActiveSection = "Setup";
            if (ModelState.IsValid)
            {
                if (!service.EditLocation(info))
                {
                    ViewBag.Msg = "There was a problem editing that location, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewLocations");
            }

            return View(info);
        }

        [HttpPost]
        public JsonResult SaveLocation(Location model)
        {
            ViewBag.ActiveSection = "Setup";
            if (service.EditLocation(model))
            {
                return Json(new { success = true, message = "Location saved successfully." });
            }

            return Json(new { success = false, message = "Failed to save location." });
        }

        #endregion

        #region Shifts
        public ActionResult ViewShifts()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetShifts());
        }

        public ActionResult AddShift()
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.RoundRules = roundRules;
            ViewBag.YesNo = yesNo;
            Shift info = new Shift();

            return View(info);
        }

        [HttpPost]
        public ActionResult AddShift(Shift info)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.RoundRules = roundRules;
            ViewBag.YesNo = yesNo;

            if (!service.AddShift(info))
            {
                ViewBag.Msg = "There was a problem saving that shift, please check your conneciton and try again or contact your system administrator.";
                return View(info);
            }

            return RedirectToAction("ViewShifts");
        }

        public ActionResult EditShift(int? shiftNo)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.RoundRules = roundRules;
            ViewBag.YesNo = yesNo;

            if (shiftNo == null)
                return RedirectToAction("ViewShifts");

            var shift = service.GetShift(shiftNo.Value);

            if (shift == null)
                return RedirectToAction("ViewShifts");

            return View(shift);
        }

        [HttpPost]
        public ActionResult EditShift(Shift info)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.RoundRules = roundRules;
            ViewBag.YesNo = yesNo;

            if (!service.EditShift(info))
            {
                ViewBag.Msg = "There was a problem saving that shift, please check your conneciton and try again or contact your system administrator.";
                return View(info);
            }

            return RedirectToAction("ViewShifts");
        }

        [HttpPost]
        public JsonResult SaveShift(Shift model)
        {
            ViewBag.ActiveSection = "Setup";
            Shift shift = service.GetShift(model.ShiftNo);
            shift.Name = model.Name;

            if (service.EditShift(shift))
            {
                return Json(new { success = true, message = "Shift saved successfully." });
            }

            return Json(new { success = false, message = "Failed to save shift." });
        }

        #endregion

        #region Supervisors
        public ActionResult ViewSupervisors()
        {
            ViewBag.ActiveSection = "Setup";
            return View(service.GetSupervisors());
        }

        public ActionResult DemoteSupervisor(int id)
        {
            ViewBag.ActiveSection = "Setup";
            service.DemoteSupervisor(id);

            return RedirectToAction("ViewSupervisors");
        }

        public ActionResult AddSupervisor()
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Emps = service.GetEmployees().Where(e => (e.Category != null && e.Category.Trim().ToUpper() != "SUPER")).OrderBy(e => e.FullName).ToList();

            return View(new Supervisor());
        }

        [HttpPost]
        public ActionResult AddSupervisor(Supervisor sup)
        {
            ViewBag.ActiveSection = "Setup";
            ViewBag.Emps = service.GetEmployees().Where(e => (e.Category != null && e.Category.Trim().ToUpper() != "SUPER")).OrderBy(e => e.FullName).ToList();

            if (ModelState.IsValid)
            {
                if (!service.CreateSupervisor(sup.EmplNo))
                {
                    ViewBag.Msg = "There was a problem adding that supervisor, please check your connection and try again or contact your systems administrator.";
                    return View(sup);
                }

                return RedirectToAction("ViewSupervisors");
            }

            return View(sup);
        }
        #endregion
    }
}