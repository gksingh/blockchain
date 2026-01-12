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
    public class ExpenseReimbController : BaseController
    {
        // GET: UWInformation/ExpenseReimb
        BlockchainInsertBL objBlockChainInsert = new BlockchainInsertBL();
        public ActionResult ExpenseReimbs(string Id = "0")
        {
            ViewBag.LoanId = Id;
            return View();
        }
        public ActionResult ExpenseReimbsLists()
        {
            return View();
        }
        public ActionResult UpdateCreateDelete([Bind(Prefix = "updated")]List<ExpenseReimbursementCalculation> updatedExpRebCalc, [Bind(Prefix = "new")]List<ExpenseReimbursementCalculation> newExpRebCalc, [Bind(Prefix = "fileNo")]string fileNo, [Bind(Prefix = "isPublish")]string isPublish)
        {
            bool isPublished = false;
            if (isPublish == "true")
                isPublished = true;

            if (updatedExpRebCalc != null && ModelState.IsValid)
            {
                foreach (var objExpRemb in updatedExpRebCalc)
                {
                    using (var dbContext = new DataContext())
                    {
                        objExpRemb.FileNo = fileNo;
                        var objExpRembCalc = CreateExpenseReimbCalc(objExpRemb.Id, isPublished, objExpRemb.FileNo, objExpRemb.BlockId, objExpRemb.BlockHash, objExpRemb.TransactionHash, objExpRemb.Tenant, objExpRemb.SF, objExpRemb.Prorata, objExpRemb.CAM, objExpRemb.RET, objExpRemb.Insurance, objExpRemb.AdminFee, DateTime.Now, 1, DateTime.Now, 1);
                        dbContext.ExpenseReimbursementCalculations.Attach(objExpRembCalc);
                        dbContext.Entry(objExpRembCalc).State = EntityState.Modified;
                        dbContext.SaveChanges();
                    }
                }
            }
            if (newExpRebCalc != null && ModelState.IsValid)
            {
                foreach (var objExpRemb in newExpRebCalc)
                {
                    using (var dbContext = new DataContext())
                    {
                        objExpRemb.FileNo = fileNo;
                        var objExpRembCalc = CreateExpenseReimbCalc(objExpRemb.Id, isPublished, objExpRemb.FileNo, objExpRemb.BlockId, objExpRemb.BlockHash, objExpRemb.TransactionHash, objExpRemb.Tenant, objExpRemb.SF, objExpRemb.Prorata, objExpRemb.CAM, objExpRemb.RET, objExpRemb.Insurance, objExpRemb.AdminFee, DateTime.Now, 1, DateTime.Now, 1);
                        dbContext.ExpenseReimbursementCalculations.Add(objExpRembCalc);
                        dbContext.SaveChanges();
                        objExpRemb.Id = objExpRembCalc.Id;
                    }
                }
            }
            //if (deletedExpRebCalc != null && ModelState.IsValid)
            //{
            //    foreach (var objExpRemb in deletedExpRebCalc)
            //    {
            //        using (var dbContext = new DataContext())
            //        {
            //            objExpRemb.FileNo = fileNo;
            //            var objExpRembCalc = CreateExpenseReimbCalc(objExpRemb.Id, isPublished, objExpRemb.FileNo, objExpRemb.BlockId, objExpRemb.BlockHash, objExpRemb.TransactionHash, objExpRemb.Tenant, objExpRemb.SF, objExpRemb.Prorata, objExpRemb.CAM, objExpRemb.RET, objExpRemb.Insurance, objExpRemb.AdminFee, DateTime.Now, 1, DateTime.Now, 1);
            //            dbContext.ExpenseReimbursementCalculations.Attach(objExpRembCalc);
            //            dbContext.ExpenseReimbursementCalculations.Remove(objExpRembCalc);
            //            dbContext.SaveChanges();
            //        }
            //    }
            //}
            if(isPublished)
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
                    var lstExpReimCalc = getExpReim().Where(x => x.FileNo == fileNo).ToList();
                    if (lstExpReimCalc.Count > 0)
                    {
                        var id = lstExpReimCalc.Select(x => x.Id).FirstOrDefault(); 
                        objBlockChainInsert.PublishExpenseReimbursementCalculation(lstExpReimCalc, multiChainSettings, id);
                        int noOfRowUpdated = ctx.Database.ExecuteSqlCommand("UPDATE ExpenseReimbursementCalculation set IsBlockchainSaved = 1 where FileNo = '" + fileNo + "'");
                    }
                }
            }
            return Json("Success");
        }
        public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request, string fileNo)
        {
            return Json(getExpReim().Where(x => x.FileNo == fileNo).ToDataSourceResult(request));
        }
        public ActionResult UpdateCreateDeletePerRentCalc([Bind(Prefix = "updated")]List<PercentageRentCalculation> updatedPerRentCalc, [Bind(Prefix = "new")]List<PercentageRentCalculation> newPerRentCalc, [Bind(Prefix = "fileNo")]string fileNo, [Bind(Prefix = "isPublish")]string isPublish)
        {
            bool isPublished = false;
            if (isPublish == "true")
                isPublished = true;
            if (updatedPerRentCalc != null && ModelState.IsValid)
            {
                foreach (var objPerRentCalc in updatedPerRentCalc)
                {
                    using (var dbContext = new DataContext())
                    {
                        objPerRentCalc.FileNo = fileNo;
                        var PerRentCalc = CreatePerRentCalc(objPerRentCalc.Id, isPublished, objPerRentCalc.FileNo, objPerRentCalc.BlockId, objPerRentCalc.BlockHash, objPerRentCalc.TransactionHash, objPerRentCalc.Tenant, objPerRentCalc.PerRentApplicable, objPerRentCalc.ActualSale, objPerRentCalc.BreakEven, objPerRentCalc.PerRent, objPerRentCalc.ActualPerRent, System.DateTime.Now, 1, System.DateTime.Now, 1);
                        dbContext.PercentageRentCalculations.Attach(PerRentCalc);
                        dbContext.Entry(PerRentCalc).State = EntityState.Modified;
                        dbContext.SaveChanges();
                    }
                }
            }
            if (newPerRentCalc != null && ModelState.IsValid)
            {
                foreach (var objPerRentCalc in newPerRentCalc)
                {
                    using (var dbContext = new DataContext())
                    {
                        objPerRentCalc.FileNo = fileNo;
                        var PerRentCalc = CreatePerRentCalc(objPerRentCalc.Id, isPublished, objPerRentCalc.FileNo, objPerRentCalc.BlockId, objPerRentCalc.BlockHash, objPerRentCalc.TransactionHash, objPerRentCalc.Tenant, objPerRentCalc.PerRentApplicable, objPerRentCalc.ActualSale, objPerRentCalc.BreakEven, objPerRentCalc.PerRent, objPerRentCalc.ActualPerRent, System.DateTime.Now, 1, System.DateTime.Now, 1);
                        dbContext.PercentageRentCalculations.Add(PerRentCalc);
                        dbContext.SaveChanges();
                        objPerRentCalc.Id = PerRentCalc.Id;
                    }
                }
            }
            //if (deletedPerRentCalc != null && ModelState.IsValid)
            //{
            //    foreach (var objPerRentCalc in deletedPerRentCalc)
            //    {
            //        using (DataContext dbContext = new DataContext())
            //        {
            //            objPerRentCalc.FileNo = fileNo;
            //            var PerRentCalc = CreatePerRentCalc(objPerRentCalc.Id, isPublished, objPerRentCalc.FileNo, objPerRentCalc.BlockId, objPerRentCalc.BlockHash, objPerRentCalc.TransactionHash, objPerRentCalc.Tenant, objPerRentCalc.PerRentApplicable, objPerRentCalc.ActualSale, objPerRentCalc.BreakEven, objPerRentCalc.PerRent, objPerRentCalc.ActualPerRent, System.DateTime.Now, 1, System.DateTime.Now, 1);
            //            dbContext.PercentageRentCalculations.Attach(PerRentCalc);
            //            dbContext.PercentageRentCalculations.Remove(PerRentCalc);
            //            dbContext.SaveChanges();
            //        }
            //    }
            //}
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
                    var lstPerRentCalc = getPerRent().Where(x => x.FileNo == fileNo).ToList();
                    if (lstPerRentCalc.Count > 0)
                    {
                        var id = lstPerRentCalc.Select(x => x.Id).FirstOrDefault();
                        objBlockChainInsert.PublishPercentageRentCalculation(lstPerRentCalc, multiChainSettings, id);
                        int noOfRowUpdated = ctx.Database.ExecuteSqlCommand("UPDATE PercentageRentCalculation set IsBlockchainSaved = 1 where FileNo = '" + fileNo + "'");
                    }
                }
            }
            return Json("Success");
        }
        public string getIsPublish(string FileNo)
        {
            var isPublish = "false";
            var lstPerRent = getPerRent().Where(x=>x.FileNo == FileNo).ToList().Where(x => x.IsBlockchainSaved != null).Select(x=>x.IsBlockchainSaved);
            var lstExpRem = getExpReim().Where(x => x.FileNo == FileNo).ToList().Where(x => x.IsBlockchainSaved != null).Select(x => x.IsBlockchainSaved);
            foreach(var obj in lstPerRent)
            {
                if (obj.Value == true)
                {
                    isPublish = "true";
                    return isPublish;
                }
            }
            foreach (var obj in lstExpRem)
            {
                if (obj.Value == true)
                {
                    isPublish = "true";
                    return isPublish;
                }
            }
            return isPublish;
        }
        public ActionResult PercentageRentDelete(int Id = 0)
        {
            PercentageRentsDelete(Id);
            return View("ExpenseReimbs");
        }
        public ActionResult ExpenseReimbDelete(int Id = 0)
        {
            ExpenseReimDelete(Id);
            return View("ExpenseReimbs");
        }
        public ExpenseReimbursementCalculation ExpenseReimDelete(int Id)
        {
            ExpenseReimbursementCalculation objExpenseReimbursementCalculation = new ExpenseReimbursementCalculation();

            using (var dbContext = new DataContext())
            {
                try
                {
                    objExpenseReimbursementCalculation = dbContext.ExpenseReimbursementCalculations.Where(x => x.Id == Id).FirstOrDefault();
                    dbContext.ExpenseReimbursementCalculations.Remove(objExpenseReimbursementCalculation);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                return objExpenseReimbursementCalculation;
            }
        }
        public PercentageRentCalculation PercentageRentsDelete(int Id)
        {
            PercentageRentCalculation objPercentageRentCalculation = new PercentageRentCalculation();

            using (var dbContext = new DataContext())
            {
                try
                {
                    objPercentageRentCalculation = dbContext.PercentageRentCalculations.Where(x => x.Id == Id).FirstOrDefault();
                    dbContext.PercentageRentCalculations.Remove(objPercentageRentCalculation);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                return objPercentageRentCalculation;
            }
        }

        public ActionResult EditingPopup_ReadPer([DataSourceRequest] DataSourceRequest request, string fileNo)
        {
            return Json(getPerRent().Where(x=>x.FileNo == fileNo).ToDataSourceResult(request));
        }
        public ActionResult getFileTransaction([DataSourceRequest] DataSourceRequest request)
        {
            var lstExpRemb = getExpReim();
            var lsPerRent = getPerRent();

            var lstCommonE = lstExpRemb.Select(x => new { x.FileNo, x.TransactionHash });
            var lstCommonP = lsPerRent.Select(x => new { x.FileNo, x.TransactionHash });
            var lstFileTransaction = new List<FileTransaction>();
            foreach(var objCommonE in lstCommonE)
            {
                FileTransaction objTran = new FileTransaction();
                objTran.FileNo = objCommonE.FileNo;
                objTran.TransactionHash  = objCommonE.TransactionHash;
                lstFileTransaction.Add(objTran);
            }
            foreach (var objCommonP in lstCommonP)
            {
                FileTransaction objTran = new FileTransaction();
                objTran.FileNo = objCommonP.FileNo;
                objTran.TransactionHash = objCommonP.TransactionHash;
                lstFileTransaction.Add(objTran);
            }
            var lstTransaction = lstFileTransaction.GroupBy(x=> new { x.FileNo, x.TransactionHash }).ToList();
            List<FileTransaction> lstTran = new List<FileTransaction>();
            foreach(var objT in lstTransaction)
            {
                lstTran.Add(new FileTransaction { FileNo = objT.Key.FileNo, TransactionHash = objT.Key.TransactionHash });
            }
            return Json(lstTran.ToDataSourceResult(request));
        }

        #region "Private Section"
        private List<PercentageRentCalculation> getPerRent()
        {
            var lstPerRent = new List<PercentageRentCalculation>();
            using (var dbContext = new DataContext())
            {
                lstPerRent = dbContext.PercentageRentCalculations.ToList();
            }
            return lstPerRent;
        }
        private List<ExpenseReimbursementCalculation> getExpReim()
        {
            var lstExpReim = new List<ExpenseReimbursementCalculation>();
            using (var dbContext = new DataContext())
            {
                lstExpReim = dbContext.ExpenseReimbursementCalculations.ToList();
            }
            return lstExpReim;
        }

        private PercentageRentCalculation CreatePerRentCalc( int Id, bool? IsBlockchainSaved, string FileNo, int? BlockId, string BlockHash, string TransactionHash,  string Tenant, decimal? PerRentApplicable, decimal? ActualSale, decimal? BreakEven, decimal? PerRent,  decimal? ActualPerRent, DateTime? CreatedAt, int? CreatedBy, DateTime? UpdatedAt,  int? UpdatedBy)
        {
            var objPerRentCalc = new PercentageRentCalculation();
            objPerRentCalc.Id = Id;
            objPerRentCalc.IsBlockchainSaved = IsBlockchainSaved;
            objPerRentCalc.FileNo = FileNo;
            objPerRentCalc.BlockId = BlockId;
            objPerRentCalc.BlockHash = BlockHash;
            objPerRentCalc.TransactionHash = TransactionHash;
            objPerRentCalc.Tenant = Tenant;
            objPerRentCalc.PerRentApplicable = PerRentApplicable;
            objPerRentCalc.ActualSale = ActualSale;
            objPerRentCalc.BreakEven = BreakEven;
            objPerRentCalc.PerRent = PerRent;
            objPerRentCalc.ActualPerRent = ActualPerRent;
            objPerRentCalc.CreatedAt = CreatedAt;
            objPerRentCalc.CreatedBy = CreatedBy;
            objPerRentCalc.UpdatedAt = UpdatedAt;
            objPerRentCalc.UpdatedBy = UpdatedBy;
            return objPerRentCalc;
        }
        private ExpenseReimbursementCalculation CreateExpenseReimbCalc(int Id, bool? IsBlockchainSaved, string FileNo, int? BlockId, string BlockHash, string TransactionHash, string Tenant, decimal? SF, decimal? Prorata, decimal? CAM, decimal? RET, decimal? Insurance, decimal? AdminFee, DateTime? CreatedAt, int? CreatedBy, DateTime? UpdatedAt, int? UpdatedBy)
        {
            var objExpRembCalc = new ExpenseReimbursementCalculation();
            objExpRembCalc.Id = Id;
            objExpRembCalc.IsBlockchainSaved = IsBlockchainSaved;
            objExpRembCalc.FileNo = FileNo;
            objExpRembCalc.BlockId = BlockId;
            objExpRembCalc.BlockHash = BlockHash;
            objExpRembCalc.TransactionHash = TransactionHash;
            objExpRembCalc.Tenant = Tenant;
            objExpRembCalc.SF = SF;
            objExpRembCalc.Prorata = Prorata;
            objExpRembCalc.CAM = CAM;
            objExpRembCalc.RET = RET;
            objExpRembCalc.Insurance = Insurance;
            objExpRembCalc.AdminFee = AdminFee;
            objExpRembCalc.CreatedAt = CreatedAt;
            objExpRembCalc.CreatedBy = CreatedBy;
            objExpRembCalc.UpdatedAt = UpdatedAt;
            objExpRembCalc.UpdatedBy = UpdatedBy;
            return objExpRembCalc;
        }
        #endregion
    }
}