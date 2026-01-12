using BlockchainModels.BusinessLayer;
using BlockchainModels.Common;
using BlockchainModels.Controllers;
using BlockchainModels.Interface;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using BlockchainModels.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace BlockchainModels.Areas.UWInformation.Controllers
{
    public class DealsDetailController : BaseController
    {
        DataContext dbContext = new DataContext();
        BlockchainInsertBL objBlockChainInsert = new BlockchainInsertBL();
        UWDealDetailsBL uWDealDetailsBL = new UWDealDetailsBL();

        // GET: UWInformation/DealsDetail
        public ActionResult DealsDetails()
        {
            var url = Request.Url.ToString();
            var id = url.Split('/').Last();
            int n;
            bool isNumeric = int.TryParse(id, out n);
            if (id != null && isNumeric == true)
            {
                ViewBag.LoanId = id;
                UWDealDetail uWDealDetail = null;
                var userInformation = (UserInformation)Session["UserInformation"];

                uWDealDetail = dbContext.UWDealDetails.Where(p => p.FileNo == id && p.CreatedBy == userInformation.UserId).FirstOrDefault();
                if (TempData["result"] != null && TempData["result"].ToString() == "Record Saved Successfully!")
                {
                    ViewBag.result = "Record Saved Successfully!";
                   
                }
                return View(uWDealDetail);
            }  
          else if (TempData["result"] != null && TempData["result"].ToString() == "Record Saving Fails!")
            {
                ViewBag.result = "Record Saving Fails!";
                return View();
            }           
            else
            {
                return View();
            }  
        }
        public JsonResult GetPrepaymentPenaltyTypeList()
        {
            var lstPPTypeList = uWDealDetailsBL.GetPrepaymentPenaltyTypeList();
            return Json(lstPPTypeList.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPurposeList()
        {
            var lstPurpose = uWDealDetailsBL.GetPurposeList();
            return Json(lstPurpose.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRecourseList()
        {
            var lstRecourse = uWDealDetailsBL.GetRecourseList();
            return Json(lstRecourse.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLockBoxRequirementList()
        {
            var lstLockBoxRequirement = uWDealDetailsBL.GetLockBoxRequirementList();
            return Json(lstLockBoxRequirement.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSplitLoanList()
        {
            var lstSplitLoan = uWDealDetailsBL.GetSplitLoanList();
            return Json(lstSplitLoan.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLoanTypeList()
        {
            var lstLoanType = uWDealDetailsBL.GetLoanTypeList();
            return Json(lstLoanType.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetIndexTypeList()
        {
            var lstIndexType = uWDealDetailsBL.GetIndexTypeList();
            return Json(lstIndexType.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDebtYeildList()
        {
            var lstDebtYeild = uWDealDetailsBL.GetDebtYeildList();
            return Json(lstDebtYeild.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStateList()
        {
            var lstState = uWDealDetailsBL.GetStateList();
            return Json(lstState.Select(o => new { Id = o.Id, Name = o.Name }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCityList(int? StateId)
        {
            var lstCity = uWDealDetailsBL.GetCityList(StateId);
            return Json(lstCity.Select(o => new { Id = o.Id, Name = o.Name }), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult DealsDetails(UWDealDetail objUWDealDetail) //UWDealDetail objUWDealDetail
        {
            //UWDealDetail objUWDealDetail = new UWDealDetail();
            var userId = (UserInformation)Session["UserInformation"];
            string url = Request.Url.ToString();
            var fileNo = url.Split('/').Last();
            objUWDealDetail.FileNo = fileNo;
            TryUpdateModel(objUWDealDetail);
            try
            {
                if(objUWDealDetail.IsBlockChainSaved == true)
                {
                    uWDealDetailsBL.SaveUWDealDeatials(objUWDealDetail, userId.UserId);

                    MultiChainSettings multiChainSettings = new MultiChainSettings();
                    multiChainSettings.FromAddress = AppSettings.FromAddress;
                    multiChainSettings.ToAddress = AppSettings.ToAddress;
                    multiChainSettings.Hostname = AppSettings.Hostname;
                    multiChainSettings.Port = AppSettings.Port;
                    multiChainSettings.Username = AppSettings.Username;
                    multiChainSettings.Password = AppSettings.Password;
                    multiChainSettings.ChainName = AppSettings.ChainName;
                    multiChainSettings.BurnAddress = AppSettings.BurnAddress;
                    multiChainSettings.RootNodeAddress = AppSettings.RootNodeAddress;
                    objBlockChainInsert.PublishDealDetails(objUWDealDetail, multiChainSettings, objUWDealDetail.Id);
                }
                else
                {
                    uWDealDetailsBL.SaveUWDealDeatials(objUWDealDetail, userId.UserId);
                }
                ViewBag.result = "Record Saved Successfully!";
                TempData["result"] = "Record Saved Successfully!";
            }
            catch (Exception ex)
            {
                ViewBag.result = "Record Saving Fails!";
                TempData["result"] = "Record Saving Fails!";
            }
            return RedirectToAction("DealsDetails", new RouteValueDictionary(new { controller = "DealsDetail", action = "DealsDetails", Id = objUWDealDetail.FileNo }));
        }
    }
}


