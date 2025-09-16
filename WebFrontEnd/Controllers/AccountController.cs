using Microsoft.Owin.Security;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService service = new AccountService();
        private readonly LookupsService lookups = new LookupsService();

        public ActionResult Index()
        {
            ViewBag.ActiveSection = "DashBoard";
            return RedirectToAction("Login");
        }

        public ActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            ViewBag.HideNavbar = true;
            return View();
        }

        public ActionResult Logout()
        {
            Request.GetOwinContext().Authentication.SignOut("ApplicationCookie");

            return RedirectToAction("Login");
        }

        [HttpPost]
        public ActionResult Login(string userID, string password)
        {
            try
            {
                ViewBag.ActiveSection = "DashBoard";
                if (userID == string.Empty || password == string.Empty)
                {
                    ViewBag.Msg = "Fields cannot be empty.";
                    return View();
                }
                Login log = service.ValidateUser(userID, password);

                if (log == null)
                {
                    ViewBag.Msg = "Username or password is incorrect, please try again.";
                    return View();
                }
                else
                {
                    TempData["Login"] = log;
                    service.UpdateLoginTime(log.ID);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, log.ID.ToString()),
                        new Claim(ClaimTypes.Name, log.Username),
                        new Claim(ClaimTypes.Role, ((UserRole)log.Access).ToString()),
                        new Claim("LastLoggedIn", log.LastLoggedIn.ToString())
                    };

                    var identity = new ClaimsIdentity(claims, "ApplicationCookie");
                    var ctx = Request.GetOwinContext();
                    var authManager = ctx.Authentication;

                    authManager.SignOut("ApplicationCookie");
                    authManager.SignIn(new AuthenticationProperties
                    {
                        IsPersistent = false
                    }, identity);

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = "Unable to log in. Please try again later or submit a support ticket <a class='sitecolor' href='https://advateksupport.azurewebsites.net' target='_blank'>here</a>.";
                return View();
            }
        }

        public ActionResult NoPermission()
        {
            return View();
        }

        [AdminAuthorize]
        public ActionResult ViewAccounts()
        {
            return View(service.GetAccounts());
        }

        [AdminAuthorize]
        public ActionResult AddAccount()
        {
            ViewBag.Locations = lookups.GetLocations();

            ViewBag.Roles = Enum.GetValues(typeof(UserRole))
                .Cast<UserRole>()
                .Select(role => new SelectListItem
                {
                    Value = ((int)role).ToString(),
                    Text = role.GetDisplayName()
                })
                .ToList();

            return View(new Account());
        }

        [HttpPost]
        public ActionResult AddAccount(Account account, string ConfirmPassword)
        {
            if (account.Password != ConfirmPassword)
            {
                ModelState.AddModelError("Password", "Passwords do not match.");
            }

            ViewBag.Locations = lookups.GetLocations();

            ViewBag.Roles = Enum.GetValues(typeof(UserRole))
                .Cast<UserRole>()
                .Select(role => new SelectListItem
                {
                    Value = ((int)role).ToString(),
                    Text = role.GetDisplayName()
                })
                .ToList();

            if (ModelState.IsValid)
            {
                var status = service.AddAccount(account);

                if (status == CommandStatus.Success)
                {
                    return RedirectToAction("ViewAccounts");
                }

                ViewBag.Msg = status.GetMessage("Username");
            }

            return View(account);
        }

        [AdminAuthorize]
        public ActionResult EditAccount(int? id)
        {
            var account = service.GetAccount(id);

            if (account == null)
                return RedirectToAction("ViewAccounts");

            ViewBag.Locations = lookups.GetLocations();

            ViewBag.Roles = Enum.GetValues(typeof(UserRole))
                .Cast<UserRole>()
                .Select(role => new SelectListItem
                {
                    Value = ((int)role).ToString(),
                    Text = role.GetDisplayName()
                })
                .ToList();

            return View(account);
        }

        [HttpPost]
        public ActionResult EditAccount(Account account, string ConfirmPassword)
        {
            if (account.Password != null && account.Password != ConfirmPassword)
            {
                ModelState.AddModelError("Password", "Passwords do not match.");
            }

            ViewBag.Locations = lookups.GetLocations();

            ViewBag.Roles = Enum.GetValues(typeof(UserRole))
                .Cast<UserRole>()
                .Select(role => new SelectListItem
                {
                    Value = ((int)role).ToString(),
                    Text = role.GetDisplayName()
                })
                .ToList();

            if (ModelState.IsValid)
            {
                var status = service.EditAccount(account);

                if (status == CommandStatus.Success)
                {
                    return RedirectToAction("ViewAccounts");
                }

                ViewBag.Msg = status.GetMessage("Username");
            }

            return View(account);
        }
    }
}