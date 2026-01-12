using BlockchainModels.BusinessLayer;
using BlockchainModels.Common;
using BlockchainModels.Controllers;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlockchainModels.Areas.UWInformation.Controllers
{
    public class RentRollController : BaseController
    {
        BlockchainInsertBL objBlockChainInsert = new BlockchainInsertBL();
        RentRollsBL rentRollsBL = new RentRollsBL();
        // GET: UWInformation/RentRoll
        public ActionResult RentRolls(string Id = "0")
        {
            ViewBag.LoanId = Id;
            return View();
        }

        public ActionResult RentRollLists()
        {
            return View();
        }
        //[AcceptVerbs(HttpVerbs.Post)]
        //public ActionResult EditingCustom_Destroy([DataSourceRequest] DataSourceRequest request,
        //   [Bind(Prefix = "deleted")]IEnumerable<RentRoll> deletedRentRoll)
        //{
        //    foreach (var objRentRoll in deletedRentRoll)
        //    {
        //        Destroy(objRentRoll);
        //    }

        //    return Json(deletedRentRoll.ToDataSourceResult(request, ModelState));
        //}
        //public void Destroy(RentRoll rentRoll)
        //{
        //    using (var dbContext = new DataContext())
        //    {
        //        var objRentRoll = new RentRoll();
        //        objRentRoll.Id = rentRoll.Id;
        //        dbContext.RentRolls.Attach(objRentRoll);
        //        dbContext.RentRolls.Remove(objRentRoll);
        //        dbContext.SaveChanges();
        //    }
        //}
        public ActionResult RentRollsDelete(int Id = 0)
        {
            rentRollsBL.RentRollsDelete(Id);
          return View("RentRolls");
        }
        public ActionResult UpdateCreateDeleteRentRoll([Bind(Prefix = "updated")]List<RentRoll> updatedRentRoll, [Bind(Prefix = "new")]List<RentRoll> newRentRoll, [Bind(Prefix = "fileNo")]string fileNo, [Bind(Prefix = "isPublish")]string isPublish)
        {
            var userId = (UserInformation)Session["UserInformation"];
            bool isPublished = false;
            if (isPublish == "true")
                isPublished = true;

            if (updatedRentRoll != null && ModelState.IsValid)
            {
                foreach (var objRentRoll in updatedRentRoll)
                {
                    using (var dbContext = new DataContext())
                    {
                        var RentRoll = CreateRentRoll(objRentRoll.Id, isPublished, fileNo, objRentRoll.BlockId, objRentRoll.BlockHash, objRentRoll.TransactionHash, objRentRoll.TenantName, objRentRoll.Unit, objRentRoll.MLA, objRentRoll.TenantStatus, objRentRoll.TenantStartDate, objRentRoll.LeaseMaturity , objRentRoll.OrigTermYears , objRentRoll.TermBalYears , objRentRoll.NetRentableSF, objRentRoll.GrossAnnualeRent, objRentRoll.BaseRentpsf, objRentRoll.PerOfTotalSqFt , objRentRoll.PerOfTotalIncome , objRentRoll.AnnualExpenseRecovery, objRentRoll.RenewalOptions , objRentRoll.CreditRating, DateTime.Now, userId.UserId, DateTime.Now, userId.UserId);
                        dbContext.RentRolls.Attach(RentRoll);
                        dbContext.Entry(RentRoll).State = EntityState.Modified;
                        dbContext.SaveChanges();
                    }
                }
            }
            if (newRentRoll != null && ModelState.IsValid)
            {
                foreach (var objRentRoll in newRentRoll)
                {
                    using (var dbContext = new DataContext())
                    {
                        objRentRoll.FileNo = fileNo;
                        var RentRoll = CreateRentRoll(objRentRoll.Id, isPublished, fileNo, objRentRoll.BlockId, objRentRoll.BlockHash, objRentRoll.TransactionHash, objRentRoll.TenantName, objRentRoll.Unit, objRentRoll.MLA, objRentRoll.TenantStatus, objRentRoll.TenantStartDate, objRentRoll.LeaseMaturity, objRentRoll.OrigTermYears, objRentRoll.TermBalYears, objRentRoll.NetRentableSF, objRentRoll.GrossAnnualeRent, objRentRoll.BaseRentpsf, objRentRoll.PerOfTotalSqFt, objRentRoll.PerOfTotalIncome, objRentRoll.AnnualExpenseRecovery, objRentRoll.RenewalOptions, objRentRoll.CreditRating, DateTime.Now, userId.UserId, DateTime.Now, userId.UserId);
                        dbContext.RentRolls.Add(RentRoll);
                        dbContext.SaveChanges();
                        objRentRoll.Id = RentRoll.Id;
                    }
                }
            }
            if (isPublished)
            {
                using (var ctx = new DataContext())
                {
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
                    var lstRentRoll = rentRollsBL.getRentRoll().Where(x => x.FileNo == fileNo).ToList();
                    if (lstRentRoll.Count > 0)
                    {
                        var id = lstRentRoll.Select(x => x.Id).FirstOrDefault();
                        objBlockChainInsert.PublishRentRoll(lstRentRoll, multiChainSettings, id);
                        int noOfRowUpdated = ctx.Database.ExecuteSqlCommand("UPDATE RentRolls set IsBlockchainSaved = 1 where FileNo = '" + fileNo + "'");
                    }
                }
            }
            return Json("Success");
        }
        private RentRoll CreateRentRoll(int Id, bool? IsBlockchainSaved, string FileNo, int? BlockId, string BlockHash, string TransactionHash, string TenantName, decimal? Unit, decimal? MLA, string TenantStatus, DateTime TenantStartDate, DateTime? LeaseMaturity, decimal? OrigTermYears, decimal? TermBalYears, decimal? NetRentableSF, decimal? GrossAnnualeRent, decimal? BaseRentpsf, decimal? PerOfTotalSqFt, decimal? PerOfTotalIncome, decimal? AnnualExpenseRecovery, string RenewalOptions, string CreditRating, DateTime? CreatedAt, int? CreatedBy, DateTime? UpdatedAt, int? UpdatedBy)
        {
            var objRentRoll = new RentRoll();
            objRentRoll.Id = Id;
            objRentRoll.IsBlockchainSaved = IsBlockchainSaved;
            objRentRoll.FileNo = FileNo;
            objRentRoll.BlockId = BlockId;
            objRentRoll.BlockHash = BlockHash;
            objRentRoll.TransactionHash = TransactionHash;
            objRentRoll.TenantName = TenantName;
            objRentRoll.Unit = Unit;
            objRentRoll.MLA = MLA;
            objRentRoll.TenantStatus = TenantStatus;
            objRentRoll.TenantStartDate = TenantStartDate;
            objRentRoll.LeaseMaturity = LeaseMaturity;
            objRentRoll.OrigTermYears = OrigTermYears;
            objRentRoll.TermBalYears = TermBalYears;
            objRentRoll.NetRentableSF = NetRentableSF;
            objRentRoll.GrossAnnualeRent = GrossAnnualeRent;
            objRentRoll.BaseRentpsf = BaseRentpsf;
            objRentRoll.PerOfTotalSqFt = PerOfTotalSqFt;
            objRentRoll.PerOfTotalIncome = PerOfTotalIncome;
            objRentRoll.AnnualExpenseRecovery = AnnualExpenseRecovery;
            objRentRoll.RenewalOptions = RenewalOptions;
            objRentRoll.CreditRating = CreditRating;
            objRentRoll.CreatedAt = CreatedAt;
            objRentRoll.CreatedBy = CreatedBy;
            objRentRoll.UpdatedAt = UpdatedAt;
            objRentRoll.UpdatedBy = UpdatedBy;
            return objRentRoll;
        }
        public ActionResult getRentRoll([DataSourceRequest]DataSourceRequest request)
        {
            var lstRentRoll = rentRollsBL.getRentRoll();
            return Json(lstRentRoll.ToDataSourceResult(request));
        }
        //public string getIsPublish(string FileNo)
        //{
        //    var isPublish = "false";
        //    var lstRentRoll = getRentRoll().Where(x => x.FileNo == FileNo).ToList().Where(x => x.IsBlockchainSaved != null).Select(x => x.IsBlockchainSaved);
        //    foreach (var obj in lstRentRoll)
        //    {
        //        if (obj.Value == true)
        //        {
        //            isPublish = "true";
        //            return isPublish;
        //        }
        //    }
        //    return isPublish;
        //}

        //public ActionResult getFileTransaction([DataSourceRequest] DataSourceRequest request)
        //{
        //    var lstRentRoll = getRentRoll();

        //    var lstRentRolls = lstRentRoll.Select(x => new { x.FileNo, x.TransactionHash });
        //    var lstFileTransaction = new List<FileTransaction>();
        //    foreach (var objCommonE in lstRentRolls)
        //    {
        //        FileTransaction objTran = new FileTransaction();
        //        objTran.FileNo = objCommonE.FileNo;
        //        objTran.TransactionHash = objCommonE.TransactionHash;
        //        lstFileTransaction.Add(objTran);
        //    }
             
        //    var lstTransaction = lstFileTransaction.GroupBy(x => new { x.FileNo, x.TransactionHash }).ToList();
        //    List<FileTransaction> lstTran = new List<FileTransaction>();
        //    foreach (var objT in lstTransaction)
        //    {
        //        lstTran.Add(new FileTransaction { FileNo = objT.Key.FileNo, TransactionHash = objT.Key.TransactionHash });
        //    }
        //    return Json(lstTran.ToDataSourceResult(request));
        //}
    }
}