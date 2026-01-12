using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System.Data.Entity;

using System.IO;
using BlockchainModels.Common;
using System.Data;
using BlockchainModels.Repository;

using BlockchainModels.Controllers;
using BlockchainModels.BusinessLayer;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;

namespace BlockchainModels.Areas.BorrowerInformation.Controllers
{
    public class BorrowerInformationController : BaseController
    {
        UWDealDetail dealDetailsModel = new UWDealDetail();
        BorrowerInformationRepository borrowerInformationRep = null;
        BlockchainInsertBL objBlockChainInsert = new BlockchainInsertBL();
        ExcelUtility excelUtility = new ExcelUtility();


        public ActionResult BorrowerList()
        {
            return View();
        }


        public ActionResult getBorrowerList([DataSourceRequest]DataSourceRequest request)
        {
            List<BorrowerInfo> lstBorrowerInfo = new List<BorrowerInfo>();

            using (var dbContext = new DataContext())
            {
                lstBorrowerInfo = dbContext.BorrowerInfos.OrderBy(x=>x.FileNo).ThenBy(x=>x.BorrowerName).ThenBy(x=>x.BorrowerType).ToList();
            }
            return Json(lstBorrowerInfo.ToDataSourceResult(request));
        }


        public ActionResult BorrowerInformationsDelete(int Id = 0)
        {
            BorrowerInfo objBorrowerInfo = new BorrowerInfo();

            using (var dbContext = new DataContext())
            {
                try
                {
                    objBorrowerInfo = dbContext.BorrowerInfos.Where(x => x.Id == Id).FirstOrDefault();
                    dbContext.BorrowerInfos.Remove(objBorrowerInfo);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {

                }

                return View("BorrowerList");
            }
        }

        
        // GET: BorrowerInformation/BorrowerInformation
        [HttpGet]
        public ActionResult BorrowerInformationsAddNew(int? id)
        {
            if (id != null)
            {
                using (var dbContext = new DataContext())
                {
                    BorrowerInfo borrowerInfo = new BorrowerInfo();
                    BorrowerInfo model = dbContext.BorrowerInfos.Where(p => p.Id == id).FirstOrDefault();
                    borrowerInfo.FileNo = model.FileNo;
                    TempData["addNewBorrower"] = true;
                    return View("BorrowerInformations", borrowerInfo);
                }
            }
            return View();
        }


        // GET: BorrowerInformation/BorrowerInformation
        [HttpGet]
        public ActionResult BorrowerInformations(int? id)
        {
            if (id != null)
            {
                using (var dbContext = new DataContext())
                {
                    var model = dbContext.BorrowerInfos.Where(p => p.Id == id).FirstOrDefault();                    
                    return View(model);
                } 
            }
            return View();
        }
        

        [HttpPost]
        public ActionResult Save(BorrowerInfo model, HttpPostedFileBase fileUpload)
        {
            BorrowerInfo objborrowerInformation = null;
            using (var dbContext = new DataContext())
            {
                string filename = string.Empty;
                bool isAddBorrower = false;
                if (TempData["addNewBorrower"] != null)
                {
                    isAddBorrower = Convert.ToBoolean(TempData["addNewBorrower"]);
                    TempData["addNewBorrower"] = null;
                }


                if (fileUpload != null && isAddBorrower == false)
                {
                    string path = Server.MapPath("~/Content/Uploads/BorrowerInformation");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string strSuffixFileName = DateTime.Now.ToString("yyyyMMdd_hhmmss");
                    string FilePath = path + strSuffixFileName + Path.GetFileName(fileUpload.FileName);
                    fileUpload.SaveAs(FilePath);
                    ViewBag.Message = "File uploaded successfully.";
                    filename = strSuffixFileName + fileUpload.FileName;
                }

                if (isAddBorrower == false)
                {
                    objborrowerInformation = dbContext.BorrowerInfos.Where(p => p.Id == model.Id).FirstOrDefault();
                }

                if (objborrowerInformation != null)
                {
                    objborrowerInformation.Id = objborrowerInformation.Id;
                    objborrowerInformation.FileNo = objborrowerInformation.FileNo;
                    objborrowerInformation.IsBlockChainSaved = false;
                    objborrowerInformation.BlockId = 1;
                    objborrowerInformation.BlockHash = "";
                    objborrowerInformation.TransactionHash = "";
                    objborrowerInformation.BorrowerName = model.BorrowerName;
                    objborrowerInformation.TinSecurityNo = model.TinSecurityNo;
                    objborrowerInformation.BorrowerType = model.BorrowerType;
                    objborrowerInformation.BorrowersAddress = model.BorrowersAddress;
                    objborrowerInformation.FilePath = filename;
                    objborrowerInformation.CreatedAt = DateTime.Now;
                    objborrowerInformation.CreatedBy = 1;
                    objborrowerInformation.UpdatedAt = DateTime.Now;
                    objborrowerInformation.UpdatedBy = 1;
                    dbContext.BorrowerInfos.Attach(objborrowerInformation);
                    dbContext.Entry(objborrowerInformation).State = EntityState.Modified;
                    dbContext.SaveChanges();
                    TempData["Message"] = "Successfully saved.";
                }
                else
                {
                    objborrowerInformation = new BorrowerInfo();
                    objborrowerInformation.IsBlockChainSaved = false;
                    objborrowerInformation.FileNo = model.FileNo;
                    objborrowerInformation.BlockId = 1;
                    objborrowerInformation.BlockHash = "";
                    objborrowerInformation.TransactionHash = "";
                    objborrowerInformation.BorrowerName = model.BorrowerName;
                    objborrowerInformation.TinSecurityNo = model.TinSecurityNo;
                    objborrowerInformation.BorrowerType = model.BorrowerType;
                    objborrowerInformation.BorrowersAddress = model.BorrowersAddress;
                    objborrowerInformation.FilePath = filename;
                    objborrowerInformation.CreatedAt = DateTime.Now;
                    objborrowerInformation.CreatedBy = 1;
                    objborrowerInformation.UpdatedAt = DateTime.Now;
                    objborrowerInformation.UpdatedBy = 1;
                    dbContext.BorrowerInfos.Add(objborrowerInformation);
                    dbContext.SaveChanges();
                    if (isAddBorrower == true)
                    {                        
                        TempData["Message"] = "New user added on same file number.";
                    }
                    else
                    {
                        objborrowerInformation.FileNo = objborrowerInformation.Id + 1000 + "";
                        dbContext.SaveChanges();
                        TempData["Message"] = "File Number Generated";
                    }
                }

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

                //objBlockChainInsert.PublishBorrowerInfo(objborrowerInformation, multiChainSettings, objborrowerInformation.Id);


                if (model.IsBlockChainSaved)
                {
                    objBlockChainInsert.PublishBorrowerInfo(objborrowerInformation, multiChainSettings, objborrowerInformation.Id);
                }
                string extension = "";
                if (fileUpload != null)
                {
                    extension = System.IO.Path.GetExtension(fileUpload.FileName);
                    string sPath = string.Format("{0}/{1}", Server.MapPath("~/Content/Uploads/BorrowerInformation"), filename);
                    var objFile = Request.Files["fileUpload"];
                    string dPath = Server.MapPath("~/Content/Uploads/BorrowerInformation");
                    string excelConnectionString = "";
                    string tableName = null;
                    string ErrorMsg = null;
                    DataSet dataSet = new DataSet();
                    excelConnectionString = excelUtility.getConnectionString(extension, Constant.validFileTypes, sPath, ref ErrorMsg, dPath, fileUpload);
                        if (extension == ".csv")
                        {
                            dataSet = excelUtility.convCSVtoDataTable(sPath);
                        }
                        else if (extension.Trim() == ".xls")
                        {
                            dataSet = excelUtility.convExceltoDataTable(tableName, excelConnectionString);
                        }
                        else if (extension.Trim() == ".xlsx")
                        {
                            dataSet = excelUtility.convExceltoDataTable(tableName, excelConnectionString);
                        }
                    if (ErrorMsg != null)
                    {
                        ViewBag.Error = ErrorMsg;
                    }
                    else
                    {
                        try
                        {
                            //ViewBag.data = dataSet;
                            var userId = (UserInformation)Session["UserInformation"];
                            UnderwritingBL underwritingBL = new UnderwritingBL();
                            //underwritingBL.SaveUploadData(userId.UserId, dataSet, model);
                           // ViewBag.result = "Record Uploaded Successfully!";
                           // TempData["result"] = "Record Uploaded Successfully!";
                        }
                        catch (Exception ex)
                        {
                            ViewBag.result = "Record Uploaded Fails!";
                            TempData["result"] = "Record Uploaded Fails!";
                        }
                    }
                }
            }
            return RedirectToAction("BorrowerInformations", "BorrowerInformation", new { id = objborrowerInformation.Id });
        }

    }
}