using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace BlockchainModels.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            var pasword = Crypto.Hash(model.Password);
            Session["UserInformation"] = null;
            using (var dbContext = new DataContext())
            {
                var user = dbContext.UserInfos.Where(p =>p.UserName == model.UserName && p.Password == pasword).FirstOrDefault();
                //UserInfo user = null;
                if (user != null)
                {
                    var UserData = new UserInformation
                    {
                        UserId = user.Id,
                        UserName = user.UserName,
                        Email = user.EmailId,
                        UserType = user.UserType
                    };
                    //usertype 0 for broker else banker
                    Session["UserInformation"] = UserData;
                    if (user.UserType == 0)
                    {
                        return RedirectToAction("NewLoanApplications", "NewLoanApplication", new { area = "Broker" });
                    }
                    else
                    {
                        return RedirectToAction("ManageLoanApplications", "ManageLoanApplication", new { area = "Bank" });
                    }
                }
            }
            return View(model);

           
        }
        public ActionResult Logout()
        {
            Session["UserInformation"] = null;
            return Redirect(Url.Content("~/"));
        }


    }
   
    
}