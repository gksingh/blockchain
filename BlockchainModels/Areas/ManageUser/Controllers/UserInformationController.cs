using BlockchainModels.Controllers;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;

namespace BlockchainModels.Areas.ManageUser.Controllers
{
    public class UserInformationController : BaseController
    {
        // GET: ManageUser/UserInformation
        [HttpGet]
        public ActionResult UserList()
        {
            return View();
        }

        public ActionResult getUserList([DataSourceRequest]DataSourceRequest request)
        {
            List<UserInfo> lstUserInfo = new List<UserInfo>();

            using (var dbContext = new DataContext())
            {
                lstUserInfo = dbContext.UserInfos.ToList();
            }
                return Json(lstUserInfo.ToDataSourceResult(request));
        }

        [HttpGet]
        public ActionResult UserInformations(int Id=0)
        {

            
            UserInfo objUserInfo = new UserInfo();
            if (Id > 0)
            {
                using (var dbContext = new DataContext())
                {
                    var model = dbContext.UserInfos.Where(x => x.Id == Id).FirstOrDefault();

                    objUserInfo.UserName = model.UserName;
                    objUserInfo.EmployeeId = model.EmployeeId;
                    objUserInfo.EmailId = model.EmailId;
                    objUserInfo.Department = model.Department;
                    objUserInfo.OfficePhone = model.OfficePhone;
                    objUserInfo.Mobile = model.Mobile;
                    objUserInfo.Password = Crypto.Hash(model.Password);
                    //dbContext.UserInfos.Add(objUserInfo);
                    //dbContext.SaveChanges();

                }
                if (TempData["msg"] != null)
                {
                    ViewBag.Message = TempData["msg"];
                }
                return View(objUserInfo);
            }
            else
            {
                if (TempData["msg"] != null)
                {
                    ViewBag.Message = TempData["msg"];
                }
                return View("UserInformations");
            }
           
        }

        public ActionResult UserInformationsDelete(int Id = 0)
        {
            UserInfo objUserInfo = new UserInfo();
          
            using (var dbContext = new DataContext())
            {
                try
                {                    
                    objUserInfo = dbContext.UserInfos.Where(x => x.Id == Id).FirstOrDefault();
                    dbContext.UserInfos.Remove(objUserInfo);
                    dbContext.SaveChanges();
                  
                }
                catch (Exception ex)
                {

                }

                return View("UserList");
            }
        }

        [HttpPost]
        public ActionResult UserInformations()
        {
            UserInfo model=new UserInfo();
            TryUpdateModel(model);

            if (ModelState.IsValid)
            {
                UserInfo objUserInfo = new UserInfo();
                using (var dbContext = new DataContext())
                {
                    try
                    {
                        if (model.Id != 0)
                        {
                            model.Password = Crypto.Hash(model.Password);
                            dbContext.Entry(model).State = System.Data.Entity.EntityState.Modified;                 
                        }
                        else
                        {
                            model.Password = Crypto.Hash(model.Password);
                            dbContext.UserInfos.Add(model);
                        }                        
                        dbContext.SaveChanges();
                        TempData["msg"] = "User Saved Successfully.";
                    }
                    catch (Exception ex)
                    {

                    }
                }
                
                return RedirectToAction("UserInformations");
            }
            return View(model);
        }
    }
}