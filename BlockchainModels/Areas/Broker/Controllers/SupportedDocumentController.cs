using BlockchainModels.BusinessLayer;
using BlockchainModels.Common;
using BlockchainModels.Controllers;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using BlockchainModels.Repository;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Broker.Controllers
{
    public class SupportedDocumentController : Controller
    {
        // GET: Broker/SupportedDocument
        public ActionResult SupportedDocuments()
        {
         
            return View();
        }
        BorrowerInformationRepository objBorrowerInfoRep = new BorrowerInformationRepository();
        SupportedDocumentRepository objSuppDocument = new SupportedDocumentRepository();
        SupportedDocumentBL supportedDocumentBL = new SupportedDocumentBL();
        BlockchainInsertBL objBlockchainInsert = new BlockchainInsertBL();
        // GET: SupportedDocuments/SupportedDocument

        public ActionResult SupportedDocumentList()
        {
            ViewBag.IsBolockChainSaved = false;
            return View();
        }

        public ActionResult getSupportedDocumentList([Kendo.Mvc.UI.DataSourceRequest]DataSourceRequest request)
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
            string file = HostingEnvironment.MapPath("~/Content/Uploads/" + Id);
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
            int fileNo = 0;
            using (var dbContext = new DataContext())
            {
                try
                {
                    objSupportedDocument = dbContext.SupportedDocuments.Where(x => x.Id == Id).FirstOrDefault();
                    fileNo = objSupportedDocument.BorrowerId;
                    dbContext.SupportedDocuments.Remove(objSupportedDocument);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {

                }

                return RedirectToAction("SupportedDocuments", new { Id = fileNo });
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
        public ActionResult SupportedDocumentsAddNew(int id)
        {
            if (id != 0)
            {
                //id is fileno

                //add new records...
                using (var dbContext = new DataContext())
                {
                    SupportedDocument supportedDocument = new SupportedDocument();

                    supportedDocument = dbContext.SupportedDocuments.Where(x => x.BorrowerId == id).FirstOrDefault();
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
        public ActionResult SupportedDocuments(int id=0)
        {
            ViewBag.IsBolockChainSaved = false;
            if (id != null)
            {
                using (var dbContext = new DataContext())
                {
                    var model = dbContext.SupportedDocuments.Where(p => p.BorrowerId == id).OrderByDescending(x=>x.Id).FirstOrDefault();
                    TempData["addNewSupportedDocument"] = false;
                    if (model == null)
                    {
                        model = new SupportedDocument();
                        if (TempData["BorrowerId"] == null)
                        {
                            TempData["BorrowerId"] = 0;
                        }
                        else
                        {
                            if (id > 0)
                            {
                                TempData["BorrowerId"] = id;
                            }
                            TempData.Keep();
                        }
                        model.FileNo = id.ToString();
                        model.BorrowerId  = id;
                    }
                    else
                    {
                        TempData["BorrowerId"] = model.BorrowerId;
                        ViewBag.IsBolockChainSaved = model.IsBlockChainSaved;
                    }
                    model.DocumentName = "";
                    model.Comments = "";
                    return View(model);
                }
            }
            return View();
        }

        //public ActionResult SupportedDocuments()
        //{
        //    return View();
        //}
        public List<SupportedDocument> getSupportedDoc(int fileNo)
        {
            var lstSupportedDoc = new List<SupportedDocument>();
            using (var dbContext = new DataContext())
            {
                lstSupportedDoc = dbContext.SupportedDocuments.Where(x => x.BorrowerId == fileNo).ToList();
            }
            return lstSupportedDoc;
            ViewBag.IsBolockChainSaved = lstSupportedDoc.FirstOrDefault().IsBlockChainSaved;
        }

        public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
        {
            int bid=0;
            if (TempData["BorrowerId"] != null)
            {
                bid = Convert.ToInt32(TempData["BorrowerId"].ToString());
                TempData.Keep();
                using (var dbContext = new DataContext())
                {
                    var model = dbContext.SupportedDocuments.Where(p => p.BorrowerId == bid && p.BorrowerId > 0).FirstOrDefault();
                    if (model != null)
                    {
                        TryUpdateModel(model);
                    }
                }
            }
            return Json(getSupportedDoc(bid).ToDataSourceResult(request));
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
            if (Request.Form["btnUpdate"] != null)
            {
                SupportedDocument supportedDocument1 = new SupportedDocument();
            }
            
            SupportedDocument supportedDocument = new SupportedDocument();
            TryUpdateModel(supportedDocument);
            if (supportedDocument.IsBlockChainSaved == false)
            {
                string documentName = string.Empty;
                string comments = string.Empty;

                string fileNo = string.Empty;
                int bid = 0;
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

                if (fc["BorrowerId"] != string.Empty)
                {
                    bid = Convert.ToInt32(fc["BorrowerId"]);
                }
                else
                {
                    bid= Convert.ToInt32(Url.RequestContext.RouteData.Values["id"]);
                }
                if (bid == 0 && TempData["BorrowerId"]!= null)
                {
                    bid = Convert.ToInt32(TempData["BorrowerId"]);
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
                    //ViewBag.Message = "File uploaded successfully.";
                    TempData["Message"] = "File uploaded successfully.";
                    //filename = strSuffixFileName + fileUpload.FileName;
                    TempData["addNewSupportedDocument"] = true;
                    TempData["fileNo"] = fileNo;
                    TempData["BorrowerId"] = bid;
                }
                if (fileNo.Trim() != "" && documentName.Trim() != "")
                {
                    supportedDocumentBL.saveSupportedDocument(bid, fileNo, documentName, comments, filename);
                }
                return RedirectToAction("SupportedDocuments", new { id = bid });
            }

            else
            {
                int fileNo = 0;
                using (DataContext dbContext = new DataContext())
                {
                    if (TempData["BorrowerId"] != null)
                    {
                        fileNo = Convert.ToInt32(TempData["BorrowerId"].ToString());
                    }
                    var lst = dbContext.SupportedDocuments.Where(x => x.BorrowerId == fileNo).ToList();
                    foreach (var obj in lst)
                    {
                        obj.IsBlockChainSaved = true;
                        dbContext.SaveChanges();
                    }
                    var borrower = dbContext.BorrowerInfos.Where(x => x.Id == fileNo).FirstOrDefault();
                    borrower.IsBlockChainSaved = true;
                    dbContext.SaveChanges();
                }
                var brokerInfo = objBorrowerInfoRep.GetBorrowerInfoByFileNo(fileNo.ToString()).FirstOrDefault();
                var lstSupportedDocument = objSuppDocument.GetSupportedDocumentByFileNo(fileNo.ToString()).ToList();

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
                if (brokerInfo!=null)
                {
                    objBlockchainInsert.PublishBorrowerInfo(brokerInfo, multiChainSettings, brokerInfo.Id);
                }
                if(lstSupportedDocument!=null)
                {
                    objBlockchainInsert.PublishSupportedDocument(lstSupportedDocument, multiChainSettings, lstSupportedDocument.Select(x => x.Id).FirstOrDefault());
                }
                return RedirectToAction("SupportedDocuments", new { id = fileNo });
            }
        }









    }
}
