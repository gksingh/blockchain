
using BlockchainModels.BusinessLayer;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;

using BlockchainModels.Controllers;


using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Hosting;
using BlockchainModels.Common;
using BlockchainModels.Repository;

namespace BlockchainModels.Areas.SupportedDocuments.Controllers
{
    public class SupportedDocument1Controller : BaseController
    {
        BlockchainInsertBL objBlockchainInsert = new BlockchainInsertBL();
        SupportedDocumentBL supportedDocumentBL = new SupportedDocumentBL();
        // GET: SupportedDocuments/SupportedDocument

        public ActionResult SupportedDocumentList()
        {
            ViewBag.IsBolockChainSaved = false;
            return View();
        }

        public ActionResult getSupportedDocumentList([DataSourceRequest]DataSourceRequest request)
        {
            List<SupportedDocument> lstSupportedDocumentInfo = new List<SupportedDocument>();

            using (var dbContext = new DataContext())
            {
                lstSupportedDocumentInfo = dbContext.SupportedDocuments.GroupBy(x => x.FileNo).Select(x => x.FirstOrDefault()).OrderBy(x => x.FileNo).ThenByDescending(x => x.CreatedAt).ThenBy(x => x.DocumentName).ToList();
                lstSupportedDocumentInfo.ForEach(x => x.CreatedAtString = x.CreatedAt.ToShortDateString());
            }
            return Json(lstSupportedDocumentInfo.ToDataSourceResult(request));
        }



        public ActionResult Download(string Id)
        {
            string file = HostingEnvironment.MapPath("~/Content/Uploads/"+ Id);
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(file, contentType, Path.GetFileName(file));
        }


        public ActionResult SupportedDocumentsBulkDelete(int Id = 0)
        {
            SupportedDocument objSupportedDocument = new SupportedDocument();

            using (var dbContext = new DataContext())
            {
                try
                {
                    objSupportedDocument = dbContext.SupportedDocuments.Where(x => x.Id == Id).FirstOrDefault();
                    List<SupportedDocument> lstDoc = new List<SupportedDocument>();
                    lstDoc = dbContext.SupportedDocuments.Where(x => x.FileNo == objSupportedDocument.FileNo).ToList();
                    foreach (var doc in lstDoc)
                    {
                        dbContext.SupportedDocuments.Remove(doc);
                        dbContext.SaveChanges();
                    }
                }
                catch (Exception ex)
                {

                }

                return View("SupportedDocumentList");
            }
        }
        public ActionResult SupportedDocumentsDelete(int Id = 0)
        {
            SupportedDocument objSupportedDocument = new SupportedDocument();
            string fileNo = "";
            using (var dbContext = new DataContext())
            {
                try
                {
                    objSupportedDocument = dbContext.SupportedDocuments.Where(x => x.Id == Id).FirstOrDefault();
                    fileNo = objSupportedDocument.FileNo;
                    dbContext.SupportedDocuments.Remove(objSupportedDocument);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {

                }

                return RedirectToAction("SupportedDocumentsShowNew",new { Id=fileNo});
            }
        }

        

        // GET: BorrowerInformation/BorrowerInformation
        [HttpGet]
        public ActionResult SupportedDocumentsShowNew(string id)
        {
            if (id != null && id != "")
            {

                using (var dbContext = new DataContext())
                {
                    SupportedDocument SupportedDocumentInfo = new SupportedDocument();
                    SupportedDocument model = dbContext.SupportedDocuments.Where(p => p.FileNo == id).FirstOrDefault();

                    if (model != null)
                    {
                        ViewBag.IsBolockChainSaved = model.IsBlockChainSaved;
                        SupportedDocumentInfo.FileNo = model.FileNo;
                        TempData["addNewSupportedDocument"] = true;
                        TempData["fileNo"] = model.FileNo;
                        return View("SupportedDocuments", SupportedDocumentInfo);
                    }
                    else
                    {
                        return RedirectToAction("SupportedDocumentList");
                    }
                }
                
            }

            return View();
        }


        // GET: BorrowerInformation/BorrowerInformation
        [HttpGet]
        public ActionResult SupportedDocumentsAddNew(string id)
        {
            if (id != null && id!= "")
            {
                //id is fileno

                    //add new records...
                    using (var dbContext = new DataContext())
                    {
                        SupportedDocument supportedDocument = new SupportedDocument();

                    supportedDocument = dbContext.SupportedDocuments.Where(x => x.FileNo == id).FirstOrDefault();
                        TryUpdateModel(supportedDocument);
                        
                        TempData["addNewSupportedDocument"] = true;
                    if (TempData["fileNo"] == null)
                    {
                        TempData["fileNo"] = supportedDocument.FileNo;
                    }
                    else
                    {
                        supportedDocument.FileNo = TempData["fileNo"].ToString();
                    }

                        TempData.Keep();
                    
                        return View("SupportedDocuments", supportedDocument);
                    }              
               
            }
            
            return View();
        }

        [HttpGet]
        public ActionResult SupportedDocuments(int? id)
        {
            ViewBag.IsBolockChainSaved = false;
            if (id != null)
            {
                using (var dbContext = new DataContext())
                {
                    var model = dbContext.SupportedDocuments.Where(p => p.Id == id).FirstOrDefault();
                    TempData["addNewSupportedDocument"] = false;
                    return View(model);
                }
            }
            return View();
        }

        //public ActionResult SupportedDocuments()
        //{
        //    return View();
        //}
        public List<SupportedDocument> getSupportedDoc(string fileNo)
        {
            var lstSupportedDoc = new List<SupportedDocument>();
            using (var dbContext = new DataContext())
            {
                lstSupportedDoc = dbContext.SupportedDocuments.Where(x => x.FileNo == fileNo).ToList();
            }
            return lstSupportedDoc;
            ViewBag.IsBolockChainSaved = lstSupportedDoc.FirstOrDefault().IsBlockChainSaved;
        }

        public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
        {
            string fileNo = "";
            if (TempData["fileNo"] != null && TempData["addNewSupportedDocument"] != null && Convert.ToBoolean(TempData["addNewSupportedDocument"]) == true)
            {
                fileNo = TempData["fileNo"].ToString();
                TempData.Keep();
                using (var dbContext = new DataContext())
                {
                    var model = dbContext.SupportedDocuments.Where(p => p.FileNo == fileNo).FirstOrDefault();
                    TryUpdateModel(model);
                }

            }
            return Json(getSupportedDoc(fileNo).ToDataSourceResult(request));
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Editing_Create([DataSourceRequest] DataSourceRequest request, SupportedDocument objSupportedDoc)
        {
            if (ModelState.IsValid)
            {
                using (var dbContext = new DataContext())
                {
                    var lstSupportedDoc = new SupportedDocument
                    {
                        DocumentName = objSupportedDoc.DocumentName,
                        Comments = objSupportedDoc.Comments,
                        UploadedBy = objSupportedDoc.UploadedBy,
                        DocumentFile = objSupportedDoc.DocumentFile,
                        UploadedDate = objSupportedDoc.UploadedDate,

                        IsBlockChainSaved = objSupportedDoc.IsBlockChainSaved,
                        BlockHash = objSupportedDoc.BlockHash,
                        TransactionHash = objSupportedDoc.TransactionHash,
                        BlockId = objSupportedDoc.BlockId,
                        FileNo = objSupportedDoc.FileNo,

                        CreatedAt = DateTime.Now,
                        CreatedBy = 1,
                    };
                    dbContext.SupportedDocuments.Add(lstSupportedDoc);
                    dbContext.SaveChanges();
                    objSupportedDoc.Id = lstSupportedDoc.Id;
                }
            }
            return Json(new[] { objSupportedDoc }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Editing_Update([DataSourceRequest] DataSourceRequest request, SupportedDocument objSupportedDoc)
        {
            if (ModelState.IsValid)
            {
                using (DataContext dbContext = new DataContext())
                {
                    SupportedDocument lstSupportedDoc = new SupportedDocument
                    {
                        Id = objSupportedDoc.Id,
                        DocumentName = objSupportedDoc.DocumentName,
                        Comments = objSupportedDoc.Comments,
                        UploadedBy = objSupportedDoc.UploadedBy,
                        DocumentFile = objSupportedDoc.DocumentFile,
                        UploadedDate = objSupportedDoc.UploadedDate,
                        IsBlockChainSaved = objSupportedDoc.IsBlockChainSaved,
                        FileNo = objSupportedDoc.FileNo,
                        BlockId = objSupportedDoc.BlockId,
                        BlockHash = objSupportedDoc.BlockHash,
                        TransactionHash = objSupportedDoc.TransactionHash,

                        CreatedAt = DateTime.Now,
                        CreatedBy = 1,
                    };
                    dbContext.SupportedDocuments.Attach(lstSupportedDoc);
                    dbContext.Entry(lstSupportedDoc).State = EntityState.Modified;
                    dbContext.SaveChanges();
                }
            }
            return Json(new[] { objSupportedDoc }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Editing_Destroy([DataSourceRequest] DataSourceRequest request, SupportedDocument objSupportedDocument)
        {
            if (ModelState.IsValid)
            {
                using (DataContext dbContext = new DataContext())
                {
                    SupportedDocument lstSupportedDoc = new SupportedDocument
                    {
                        //Id = objRentRoll.Id,
                        //IsBlockchainSaved = objRentRoll.IsBlockchainSaved,
                        //FileNo = objRentRoll.FileNo,
                        //BlockId = objRentRoll.BlockId,
                        //BlockHash = objRentRoll.BlockHash,
                        //TransactionHash = objRentRoll.TransactionHash,
                        //TenantName = objRentRoll.TenantName,
                        //Unit = objRentRoll.Unit,
                        //MLA = objRentRoll.MLA,
                        //TenantStatus = objRentRoll.TenantStatus,
                        //TenantStartDate = objRentRoll.TenantStartDate,
                        //LeaseMaturity = objRentRoll.LeaseMaturity,
                        //OrigTermYears = objRentRoll.OrigTermYears,
                        //TermBalYears = objRentRoll.TermBalYears,
                        //NetRentableSF = objRentRoll.NetRentableSF,
                        //GrossAnnualeRent = objRentRoll.GrossAnnualeRent,
                        //BaseRentpsf = objRentRoll.BaseRentpsf,
                        //PerOfTotalSqFt = objRentRoll.PerOfTotalSqFt,
                        //PerOfTotalIncome = objRentRoll.PerOfTotalIncome,
                        //AnnualExpenseRecovery = objRentRoll.AnnualExpenseRecovery,
                        //RenewalOptions = objRentRoll.RenewalOptions,
                        //CreditRating = objRentRoll.CreditRating,
                        //CreatedAt = DateTime.Now,
                        //CreatedBy = 1,
                        //UpdatedAt = DateTime.Now,
                        //UpdatedBy = 1
                    };
                    dbContext.SupportedDocuments.Attach(lstSupportedDoc);
                    dbContext.SupportedDocuments.Remove(lstSupportedDoc);
                    dbContext.SaveChanges();
                }
            }
            return Json(new[] { objSupportedDocument }.ToDataSourceResult(request, ModelState));
        }


        [HttpPost]
        public ActionResult SupportedDocuments(FormCollection fc, HttpPostedFileBase fileUpload)
        {
            SupportedDocument supportedDocument = new SupportedDocument();
            TryUpdateModel(supportedDocument);
            if (supportedDocument.IsBlockChainSaved ==false)
            {
                string documentName = string.Empty;
                string comments = string.Empty;
                string fileNo = string.Empty;
                DateTime? uploadedDate = null;
                string filename = string.Empty;
                if (fc["DocumentName"] != string.Empty)
                {
                    documentName = fc["DocumentName"];
                }
                if (fc["Comments"] != string.Empty)
                {
                    comments = fc["Comments"];
                }

                if (fc["FileNo"] != string.Empty)
                {
                    fileNo = fc["FileNo"];
                }

                if (fileUpload != null)
                {
                    string path = Server.MapPath("~/Content/Uploads/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string strSuffixFileName = DateTime.Now.ToString("yyyyMMdd_hhmmss");
                    //  string FilePath = HttpContext.Server.MapPath("../Uploads") + "\\ " + strSuffixFileName + "_" + Path.GetFileName(fileUpload.FileName);
                    filename = Path.GetFileName(fileUpload.FileName.Substring(0, fileUpload.FileName.LastIndexOf(".")) + "_" + strSuffixFileName + Path.GetFileName(fileUpload.FileName.Substring(fileUpload.FileName.LastIndexOf("."))));
                    string FilePath = path + filename;
                    fileUpload.SaveAs(FilePath);
                    ViewBag.Message = "File uploaded successfully.";
                    //filename = strSuffixFileName + fileUpload.FileName;
                    TempData["addNewSupportedDocument"] = true;
                    TempData["fileNo"] = fileNo;
                }
               // supportedDocumentBL.saveSupportedDocument(bid,fileNo, documentName, comments, filename);
                return RedirectToAction("SupportedDocumentsAddNew", new { id = fileNo });
            }

            else
            {
                string fileNo = "";
                using (DataContext dbContext = new DataContext())
                {
                    fileNo = TempData["fileNo"].ToString();
                    var lst = dbContext.SupportedDocuments.Where(x => x.FileNo == fileNo).ToList();
                    foreach (var obj in lst)
                    {
                        obj.IsBlockChainSaved = true;
                        dbContext.SaveChanges();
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
                BorrowerInformationRepository objBorrowerInforRep = new BorrowerInformationRepository();
                SupportedDocumentRepository objSupportDocRep = new SupportedDocumentRepository();

                var objBorrowerInfo = objBorrowerInforRep.GetBorrowerInfoByFileNo(fileNo).FirstOrDefault();
                var lstSupportedDocument = objSupportDocRep.GetSupportedDocumentByFileNo(fileNo).ToList();

                if (objBorrowerInfo != null)
                {
                    objBlockchainInsert.PublishBorrowerInfo(objBorrowerInfo, multiChainSettings, objBorrowerInfo.Id);
                }
                if(lstSupportedDocument !=null)
                {
                    objBlockchainInsert.PublishSupportedDocument(lstSupportedDocument, multiChainSettings, lstSupportedDocument.Select(x => x.Id).FirstOrDefault());
                }
                return RedirectToAction("SupportedDocumentsAddNew", new { id = fileNo });
            }
        }
    }
}