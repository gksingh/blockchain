using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System.Data.Entity;
using BlockchainModels.Controllers;
using BlockchainModels.Repository;
using BlockchainModels.BusinessLayer;
using System.Web.Routing;
using BlockchainModels.Common;

namespace BlockchainModels.Areas.UWInformation.Controllers
{
    public class UnderwritingController : BaseController
    {
        DataContext dbContext = new DataContext();
        public UWInformationRepository uWInformationRepository = new UWInformationRepository();
        UWDealDetailsBL uWDealDetailsBL = new UWDealDetailsBL();

        UnderwritingBL underwritingBL = new UnderwritingBL();

        BlockchainInsertBL objBlockChainInsert = new BlockchainInsertBL();

        // GET: UWInformation/Underwriting
        public ActionResult Underwritings()
        {
            var url = Request.Url.ToString();
            var id = url.Split('/').Last();
            int n;
            bool isNumeric = int.TryParse(id, out n);
            if (id != null && isNumeric == true)
            {
                ViewBag.LoanId = id;
                UWUnderwriting uWUnderwriting = null;
                uWUnderwriting = dbContext.UWUnderwritings.Where(u => u.FileNo == id).FirstOrDefault();
                if (TempData["result"] != null && TempData["result"].ToString() == "Record Saved Successfully!")
                {
                    ViewBag.result = "Record Saved Successfully!";

                }
                return View(uWUnderwriting);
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
        public JsonResult GetPropertyTypeList()
        {
            var lstPropertyType = uWDealDetailsBL.GetPropertyTypeList();
            return Json(lstPropertyType.Select(o=> new {Id= o.Id,OptionName=o.OptionName}),JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTenancyTypeList()
        {
            var lstTenancyType = uWDealDetailsBL.GetTenancyTypeList();
            return Json(lstTenancyType.Select(o=> new {Id=o.Id,OptionName=o.OptionName }),JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLoanPurposeList()
        {
            var lstLoanPurpose = uWDealDetailsBL.GetLoanPurposeList();
            return Json(lstLoanPurpose.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetUnderwritingOption()
        {
            var lstYearName = underwritingBL.GetUnderwritingOption();
            return Json(lstYearName.Select(o => new { Id = o.Id, OptionName = o.OptionName }), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Underwritings(UWUnderwriting uWUnderwriting)
        {
            var userId = (UserInformation)Session["UserInformation"];
            string url = Request.Url.ToString();
            var fileNo = url.Split('/').Last();
            uWUnderwriting.FileNo = fileNo;
            TryUpdateModel(uWUnderwriting);
            try
            {
                if (uWUnderwriting.IsBlockChainSaved == true)
                    {
                        uWDealDetailsBL.SaveUnderwritings(uWUnderwriting, userId.UserId);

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
                        objBlockChainInsert.PublishUWUnderwriting(uWUnderwriting, multiChainSettings, uWUnderwriting.Id);
                }
                else
                {
                    uWDealDetailsBL.SaveUnderwritings(uWUnderwriting, userId.UserId);
                }
                ViewBag.result = "Record Saved Successfully!";
                TempData["result"] = "Record Saved Successfully!";
            }
            catch(Exception ex)
            {
                ViewBag.result = "Record Saving Fails!";
                TempData["result"] = "Record Saving Fails!";
            }
            return RedirectToAction("Underwritings", new RouteValueDictionary(new { controller = "Underwriting", action = "Underwritings", Id = uWUnderwriting.FileNo }));
        }
 

        public ActionResult UWIncome(int? id)
        {

            string fieNo = id.ToString();

            ViewBag.LoanId = fieNo;
           // UnderwritingBL underwritingBL = new UnderwritingBL();
            List<UnderwritingIncome> model = new List<UnderwritingIncome>();
            //ViewBag.UnderwritingOptions = underwritingBL.GetUnderwritingOption();            
            model = underwritingBL.GetUnderwritingIncome(fieNo);
            //ViewBag.selectedIndex0 = 2;
            //if (model!=null && model.Count > 0)
            //{
            //    ViewBag.selectedIndex0 = model[0].YearName;
            //}
            


            if (model != null)
            {
                if (model.Count() < 11)
                {
                    int cnt =11- model.Count();                    
                    for (int i=0;i< cnt; i++)
                    {
                        model.Add(new UnderwritingIncome());
                    }
                    
                }
            }
            else
            {
                for(int i=0; i<11; i++)
                {
                    model.Add(new UnderwritingIncome());
                }
            }
            

            return View(model);
        }
        //[HttpPost]
        //public ActionResult UWIncome(UnderwritingIncome model)
        //{
        //    return View();
        //}
        [HttpPost]
        public ActionResult UWIncome(List<UnderwritingIncome> model)
        {
            //UnderwritingIncome underwritingIncome =  new UnderwritingIncome();
            //TryUpdateModel(underwritingIncome);
            var userID = (UserInformation)Session["UserInformation"];
            var url = Request.Url.ToString();
            var fileNo = url.Split('/').Last();
            List<UnderwritingIncome> lstUnderwritingIncome = new List<UnderwritingIncome>();
            int i = 1;
            using (var dbContext = new DataContext())
            {
                foreach (var lstobj in model)
                {
                    UnderwritingIncome obj = new UnderwritingIncome();
                    obj.YearName = lstobj.YearName;
                    //if (i > 1)
                    //{
                    //obj.YearName = model[0].YearName;
                    //obj.YearName = lstobj.YearName;
                    //}
                    //obj.IsSquareFt = i++;
                    obj.Id = lstobj.Id;
                    obj.GrossPotentialRent = lstobj.GrossPotentialRent;
                    obj.PercentageRent = lstobj.PercentageRent;
                    obj.CamRecoveries = lstobj.CamRecoveries;
                    obj.RealStateTaxes = lstobj.RealStateTaxes;
                    obj.Insurance = lstobj.Insurance;
                    obj.LumpSumRecoveries = lstobj.LumpSumRecoveries;
                    obj.UtilityIncome = lstobj.UtilityIncome;
                    obj.Other = lstobj.Other;
                    obj.TotalRecoveries = lstobj.TotalRecoveries;
                    obj.TotalGrossPotentialIncome = lstobj.TotalGrossPotentialIncome;
                    obj.LessEconomicVacancy = lstobj.LessEconomicVacancy;

                    obj.LessOther = lstobj.LessOther;
                    obj.TotalEconomicVacancy = lstobj.TotalEconomicVacancy;

                    obj.EffectiveGrossIncome = lstobj.EffectiveGrossIncome;
                    obj.ManagementFess = lstobj.ManagementFess;
                    obj.ExpRealStateTaxes = lstobj.ExpRealStateTaxes;
                    obj.ExpInsurance = lstobj.ExpInsurance;
                    obj.ExpUtilities = lstobj.ExpUtilities;
                    obj.ExpPayroll = lstobj.ExpPayroll;
                    obj.RepairAndMaintenance = lstobj.RepairAndMaintenance;
                    obj.ContractServices = lstobj.ContractServices;
                    obj.GeneralAndAdministrative = lstobj.GeneralAndAdministrative;
                    obj.ProfessionalFees = lstobj.ProfessionalFees;
                    obj.Advertising = lstobj.Advertising;
                    obj.GroundRent = lstobj.GroundRent;
                    obj.ExpOther = lstobj.ExpOther;
                    obj.TotalOperatingExpenses = lstobj.TotalOperatingExpenses;
                    obj.NoiBeforeRepReserves = lstobj.NoiBeforeRepReserves;
                    obj.ReplacementReserve = lstobj.ReplacementReserve;
                    obj.NoiAfterRepReserves = lstobj.NoiAfterRepReserves;
                    obj.TenantImprovements = lstobj.TenantImprovements;
                    obj.LeasingCommisions = lstobj.LeasingCommisions;
                    obj.TotalLeasingCosts = lstobj.TotalLeasingCosts;
                    obj.CashflowBeforeDebtServices = lstobj.CashflowBeforeDebtServices;
                    obj.DebtService = lstobj.DebtService;
                    obj.NetCashflow = lstobj.NetCashflow;
                    obj.DSCRatioNOI = lstobj.DSCRatioNOI;
                    obj.DSCRationNetCashflow = lstobj.DSCRationNetCashflow;
                    obj.CreatedAt = DateTime.Now;
                    obj.CreatedBy = userID.UserId;
                    obj.UpdatedAt = DateTime.Now;
                    obj.FileNo = fileNo;
                    lstUnderwritingIncome.Add(obj);

                }
                UnderwritingBL underwritingBL = new UnderwritingBL();
                underwritingBL.SaveAndUpdateUnderwritingIncome(lstUnderwritingIncome);

            }
            return RedirectToAction("UWIncome");
        }
    }
}