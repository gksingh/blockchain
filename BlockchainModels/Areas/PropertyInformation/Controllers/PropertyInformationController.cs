using BlockchainModels.Interface;
using BlockchainModels.Repository;
using BlockchainModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BlockchainModels.Controllers;
using BlockchainModels.BusinessLayer;
using BlockchainModels.Common;
using System.Web.Routing;
using BlockchainModels.Models.DAL;
using System.Data;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System.IO;
using System.Web;

namespace BlockchainModels.Areas.PropertyInformation.Controllers
{
    public class PropertyInformationController : BaseController
    {
        IPropertyInformationRepository objIPropertyInformationRepository = null;
        BlockchainInsertBL objBlockChainInsert = new BlockchainInsertBL();
        // GET: PropertyInformation/PropertyInformation
        #region "Constructor"
        public PropertyInformationController() : this(new PropertyInformationRepository())
        {
        }




        public ActionResult PropertyList()
        {
            return View();
        }

        public ActionResult getPropertyList([DataSourceRequest]DataSourceRequest request)
        {
            List<BlockchainModels.Models.PropertyInformation> lstPropertyInformation = new List<BlockchainModels.Models.PropertyInformation>();

            using (var dbContext = new DataContext())
            {
                lstPropertyInformation = dbContext.PropertyInformations.OrderBy(x => x.FileNo).ThenBy(x => x.PropertyName).ThenBy(x => x.StreetAddress).ToList();
            }
            return Json(lstPropertyInformation.ToDataSourceResult(request));
        }


        public ActionResult PropertyInformationsDelete(int Id = 0)
        {
            BlockchainModels.Models.PropertyInformation objPropertyInfo = new BlockchainModels.Models.PropertyInformation();

            using (var dbContext = new DataContext())
            {
                try
                {
                    objPropertyInfo = dbContext.PropertyInformations.Where(x => x.Id == Id).FirstOrDefault();
                    dbContext.PropertyInformations.Remove(objPropertyInfo);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {

                }

                return View("PropertyList");
            }
        }

        // GET: BorrowerInformation/BorrowerInformation
        [HttpGet]
        public ActionResult PropertyInformationsAddNew(int? id)
        {
            if (id != null)
            {
                using (var dbContext = new DataContext())
                {
                    BlockchainModels.Models.PropertyInformation propertyInfo = new BlockchainModels.Models.PropertyInformation();
                    BlockchainModels.Models.PropertyInformation model = dbContext.PropertyInformations.Where(p => p.Id == id).FirstOrDefault();
                    propertyInfo.FileNo = model.FileNo;
                    TempData["addNewBorrower"] = true;
                    return View("PropertyInformations", propertyInfo);
                }
            }
            return View();
        }


        public PropertyInformationController(IPropertyInformationRepository tmpIPropertyInformationRepository)
        {
            objIPropertyInformationRepository = tmpIPropertyInformationRepository;
        }
        #endregion "End Constructor"
        //public ActionResult PropertyInformations()
        //{
        //    if (TempData["result"] != null && TempData["result"].ToString() == "Record Saved Successfully!")
        //    {
        //        ViewBag.result = "Record Saved Successfully!";
        //    }
        //    return View();
        //}

        [HttpGet]
        public ActionResult PropertyInformations(string id)
        {
            if (TempData["result"] != null && TempData["result"].ToString() == "Record Saved Successfully!")
            {
                ViewBag.result = "Record Saved Successfully!";
            }
            else if (TempData["result"] != null && TempData["result"].ToString() == "Record Saving Fails!")
            {
                ViewBag.result = "Record Saving Fails!";
            }

            if (id != null && id != string.Empty)
            {
                ViewBag.LoanId = id;
                using (var dbContext = new DataContext())
                {
                    var userInformation= (UserInformation)Session["UserInformation"];

                    var model = dbContext.PropertyInformations.Where(p => p.FileNo == id && p.CreatedBy== userInformation.UserId).FirstOrDefault();
                    if (model == null)
                    {
                        model = new Models.PropertyInformation();
                    }
                    return View(model);
                }
            }
            return View();
        }
        public FileResult DownloadUWTemplate()
        {
            string path = "";
            path = "/Content/DownLoad/UWmodel.xlsx";
            return File(path, "application/vnd.ms-excel", "UWmodel.xlsx");
        }
        public JsonResult GetCountryList()
        {
            var lstCountry = new List<Country>();
            try
            {
                lstCountry = objIPropertyInformationRepository.getCountry();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstCountry.Select(c => new { Id = c.Id, Name = c.Name }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetStateList(int? ddlCountry)
        {
            var lstState = objIPropertyInformationRepository.getState().AsQueryable();

            if (ddlCountry != null)
            {
                lstState = lstState.Where(p => p.CountryId == ddlCountry);
            }

            return Json(lstState.Select(p => new { Id = p.Id, Name = p.Name }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCityList(int? ddlState)
        {
            var lstCity = objIPropertyInformationRepository.getCity().AsQueryable();

            if (ddlState != null)
            {
                lstCity = lstCity.Where(o => o.StateId == ddlState);
            }

            return Json(lstCity.Select(o => new { Id = o.Id, Name = o.Name }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPropertyTypeList()
        {
            var lstPropertyType = objIPropertyInformationRepository.getOption().Where(p => p.TableType == "PropertyType").ToList();
            return Json(lstPropertyType.Select(c => new { Id = c.Id, OptionName = c.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTenancyTypeList()
        {
            var lstTenancyType = objIPropertyInformationRepository.getOption().Where(p => p.TableType == "TenancyType").ToList();
            return Json(lstTenancyType.Select(c => new { Id = c.Id, OptionName = c.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetConstructionTypeList()
        {
            var lstConstructionType = objIPropertyInformationRepository.getOption().Where(p => p.TableType == "ConstructionType").ToList();
            return Json(lstConstructionType.Select(c => new { Id = c.Id, OptionName = c.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetOwnershipInterestList()
        {
            var lstOwnershipInterest = objIPropertyInformationRepository.getOption().Where(p => p.TableType == "OwnershipInterestType").ToList();
            return Json(lstOwnershipInterest.Select(c => new { Id = c.Id, OptionName = c.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPurchasedDevelopedList()
        {
            var lstPurchasedDeveloped = objIPropertyInformationRepository.getOption().Where(p => p.TableType == "PurchasedDevelopedType").ToList();
            return Json(lstPurchasedDeveloped.Select(c => new { Id = c.Id, OptionName = c.OptionName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRailServedList()
        {
            var lstRailServed = objIPropertyInformationRepository.getOption().Where(p => p.TableType == "IsRailServed").ToList();
            return Json(lstRailServed.Select(c => new { Id = c.Id, OptionName = c.OptionName }), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PropertyInformations(FormCollection fc, HttpPostedFileBase fileUpload)
        {
            //string fileNo = string.Empty;
            string propertyname = string.Empty;
            int propertyType = 0;
            string propertySubType = string.Empty;
            int tenancyType = 0;
            string streetAddress = string.Empty;
            string country = null;
            string state = null;
            string city = null;
            string zipCode = string.Empty;
            int yearBuilt = 0;
            string lastYearRenovated = string.Empty;
            string netRentableArea = string.Empty;
            decimal landArea = 0m;
            int numberofbuildings = 0;
            int numberofStories = 0;
            int numberofElevators = 0;
            int actualTotalParkingSpaces = 0;
            string propertyManagement = string.Empty;
            decimal? currentCashEquity = null;
            int constructionType = 0;
            int ownershipInterest = 0;
            int purchasedDeveloped = 0;
            DateTime? purchaseDate = null;
            decimal? purchasePrice = null;
            DateTime? landPurchaseDate = null;
            decimal? landPurchasePrice = null;
            DateTime? propertyDevelopmentDate = null;
            decimal? propertyDevelopmentCost = null;
            decimal? constructionRenovationCosts = null;
            int railServed = 0;
            int noofloadingdockhigh = 0;
            int noofloadingdockgreadlevel = 0;
            string clearHeight = string.Empty;
            string marketIdentification = string.Empty;
            string subMarketIdentification = string.Empty;
            string source = string.Empty;
            string mSA = string.Empty;
            decimal? subMarketVacancy = null;
            decimal? subjetVacancy = null;
            decimal? underwrittenVacancy = null;
            decimal? appraisalVacancy = null;
            decimal? subMarketRentalRate = null;
            decimal? subjectRentalRate = null;
            decimal? underwrittenRentalRate = null;
            decimal? appraisalRentalRate = null;
            string marketDescription = string.Empty;
            string brokerCommentary = string.Empty;
            string FileNo = string.Empty;


            propertyname = fc["txtPropertyname"];
            try
            {
                if (fc["ddlPropertyType"] != string.Empty)
                {
                    propertyType = Convert.ToInt32(fc["ddlPropertyType"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            propertySubType = fc["txtPropertySubType"];

            try
            {
                if (fc["ddlTenancyType"] != string.Empty)
                {
                    tenancyType = Convert.ToInt32(fc["ddlTenancyType"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            streetAddress = fc["txtStreetAddress"];
            country = fc["txtCounty"];
            state = fc["txtState"];
            city = fc["txtCity"];
            zipCode = fc["txtZipCode"];

            try
            {
                if (fc["txtYearBuilt"] != "" && fc["txtYearBuilt"] != null)
                    yearBuilt = Convert.ToInt32(fc["txtYearBuilt"]);

            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            lastYearRenovated = fc["txtLastYearRenovated"];
            netRentableArea = fc["txtNetRentableArea"];

            try
            {
                if (fc["txtLandArea"] != "" && fc["txtLandArea"] != null)
                    landArea = Convert.ToDecimal(fc["txtLandArea"]);
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtNumberofbuildings"] != string.Empty)
                {
                    numberofbuildings = Convert.ToInt32(fc["txtNumberofbuildings"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            try
            {
                if (fc["txtNumberofStories"] != string.Empty)
                {
                    numberofStories = Convert.ToInt32(fc["txtNumberofStories"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtNumberofElevators"] != string.Empty)
                {
                    numberofElevators = Convert.ToInt32(fc["txtNumberofElevators"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            try
            {
                if (fc["txtActualTotalParkingSpaces"] != string.Empty)
                {
                    actualTotalParkingSpaces = Convert.ToInt32(fc["txtActualTotalParkingSpaces"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }



            propertyManagement = fc["txtPropertyManagement"];


            try
            {
                if (fc["txtCurrentCashEquity"] != string.Empty)
                {
                    currentCashEquity = Convert.ToDecimal(fc["txtCurrentCashEquity"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            try
            {
                if (fc["ddlConstructionType"] != string.Empty)
                {
                    constructionType = Convert.ToInt32(fc["ddlConstructionType"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            try
            {
                if (fc["ddlOwnershipInterest"] != string.Empty)
                {
                    ownershipInterest = Convert.ToInt32(fc["ddlOwnershipInterest"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }



            try
            {
                if (fc["ddlPurchasedDeveloped"] != string.Empty)
                {
                    purchasedDeveloped = Convert.ToInt32(fc["ddlPurchasedDeveloped"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["dtPurchaseDate"] != string.Empty)
                {
                    purchaseDate = Convert.ToDateTime(fc["dtPurchaseDate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtPurchasePrice"] != string.Empty)
                {
                    purchasePrice = Convert.ToDecimal(fc["txtPurchasePrice"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["dtLandPurchaseDate"] != string.Empty)
                {
                    landPurchaseDate = Convert.ToDateTime(fc["dtLandPurchaseDate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtLandPurchasePrice"] != string.Empty)
                {
                    landPurchasePrice = Convert.ToDecimal(fc["txtLandPurchasePrice"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }



            try
            {
                if (fc["dtPropertyDevelopmentDate"] != string.Empty)
                {
                    propertyDevelopmentDate = Convert.ToDateTime(fc["dtPropertyDevelopmentDate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtPropertyDevelopmentCost"] != string.Empty)
                {
                    propertyDevelopmentCost = Convert.ToDecimal(fc["txtPropertyDevelopmentCost"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtConstructionRenovationCosts"] != string.Empty)
                {
                    constructionRenovationCosts = Convert.ToDecimal(fc["txtConstructionRenovationCosts"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["ddlRailServed"] != string.Empty)
                {
                    railServed = Convert.ToInt32(fc["ddlRailServed"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtNoofloadingdockhigh"] != string.Empty)
                {
                    noofloadingdockhigh = Convert.ToInt32(fc["txtNoofloadingdockhigh"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtNoofloadingdockgreadlevel"] != string.Empty)
                {
                    noofloadingdockgreadlevel = Convert.ToInt32(fc["txtNoofloadingdockgreadlevel"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            clearHeight = fc["txtClearHeight"];
            marketIdentification = fc["txtMarketIdentification"];
            subMarketIdentification = fc["txtSubMarketIdentification"];
            source = fc["txtSource"];
            mSA = fc["txtMSA"];

            try
            {
                if (fc["txtSubMarketVacancy"] != string.Empty)
                {
                    subMarketVacancy = Convert.ToDecimal(fc["txtSubMarketVacancy"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtSubjetVacancy"] != string.Empty)
                {
                    subjetVacancy = Convert.ToDecimal(fc["txtSubjetVacancy"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtUnderwrittenVacancy"] != string.Empty)
                {
                    underwrittenVacancy = Convert.ToDecimal(fc["txtUnderwrittenVacancy"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            try
            {
                if (fc["txtAppraisalVacancy"] != string.Empty)
                {
                    appraisalVacancy = Convert.ToDecimal(fc["txtAppraisalVacancy"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtSubMarketRentalRate"] != string.Empty)
                {
                    subMarketRentalRate = Convert.ToDecimal(fc["txtSubMarketRentalRate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtSubjectRentalRate"] != string.Empty)
                {
                    subjectRentalRate = Convert.ToDecimal(fc["txtSubjectRentalRate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtUnderwrittenRentalRate"] != string.Empty)
                {
                    underwrittenRentalRate = Convert.ToDecimal(fc["txtUnderwrittenRentalRate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }

            try
            {
                if (fc["txtAppraisalRentalRate"] != string.Empty)
                {
                    appraisalRentalRate = Convert.ToDecimal(fc["txtAppraisalRentalRate"]);
                }
            }
            catch (Exception ex) { ViewBag.result = "Record Saving Fails!"; }


            marketDescription = fc["txtMarketDescription"];
            brokerCommentary = fc["txtBrokerCommentary"];
            // FileNo = fc["txtFileNo"];
            string url = Request.Url.ToString();
            FileNo = url.Split('/').Last();
            bool isInBlockChain = false;
            if (fc["chkPublish"].IndexOf("true") > -1)
            {
                isInBlockChain = true;
            }

            var userId = (UserInformation)Session["UserInformation"];
            int PropertyId = 0;
            var objPropertyInformation = new BlockchainModels.Models.PropertyInformation();
            try
            {
                objPropertyInformation = objIPropertyInformationRepository.SavePropertyInformation(propertyname, propertyType, propertySubType, tenancyType, streetAddress, country, state,
                                                                              city, zipCode, yearBuilt, lastYearRenovated, netRentableArea, landArea, numberofbuildings, numberofStories,
                                                                              numberofElevators, actualTotalParkingSpaces, propertyManagement, currentCashEquity, constructionType, ownershipInterest,
                                                                              purchasedDeveloped, purchaseDate, purchasePrice, landPurchaseDate, landPurchasePrice, propertyDevelopmentDate,
                                                                              propertyDevelopmentCost, constructionRenovationCosts, railServed, noofloadingdockhigh, noofloadingdockgreadlevel, clearHeight,
                                                                              marketIdentification, subMarketIdentification, source, mSA, subMarketVacancy, subjetVacancy, underwrittenVacancy,
                                                                              appraisalVacancy, subMarketRentalRate, subjectRentalRate, underwrittenRentalRate, appraisalRentalRate, marketDescription,
                                                                              brokerCommentary, FileNo, isInBlockChain, userId.UserId);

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

                //if (isInBlockChain)
                //{
                //    objBlockChainInsert.PublishProperty(objPropertyInformation, multiChainSettings, objPropertyInformation.Id);
                //}
                ViewBag.result = "Record Saved Successfully!" ;
                TempData["result"] = "Record Saved Successfully!";

                if (fileUpload != null)
                {
                    
                    ViewBag.result = SaveFile(FileNo,fileUpload);
                }
            }
            catch (Exception ex)
            {
                ViewBag.result = "Record Saving Fails!";
            }
            

            return RedirectToAction("PropertyInformations", new RouteValueDictionary(new { controller = "PropertyInformation", action = "PropertyInformations", Id = objPropertyInformation.FileNo }));
        }

        [HttpPost]
        public JsonResult GetPropertyInformationDetails(string id)
        {
            var userInformation = (UserInformation)Session["UserInformation"];
            //var model = dbContext.PropertyInformations.Where(p => p.FileNo == id && p.CreatedBy == userInformation.UserId).FirstOrDefault();
            var lstPropertyInformation = objIPropertyInformationRepository.getPropertyInformation().Where(x => x.FileNo == id && x.CreatedBy== userInformation.UserId).FirstOrDefault();
            return Json(lstPropertyInformation, JsonRequestBehavior.AllowGet);
        }
        
        public string SaveFile(string FileNo,HttpPostedFileBase fileUpload)
        {
            ExcelUtility excelUtility = new ExcelUtility();
            string filename = string.Empty;
            if (fileUpload != null)
                {
                    string path = Server.MapPath("~/Content/Uploads/UWFile");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string strSuffixFileName = DateTime.Now.ToString("yyyyMMdd_hhmmss");
                    string FilePath = path + "\\" + strSuffixFileName + Path.GetFileName(fileUpload.FileName);
                    fileUpload.SaveAs(FilePath);
                    ViewBag.Message = "File uploaded successfully.";
                filename = strSuffixFileName + Path.GetFileName(fileUpload.FileName);
                }
                if (fileUpload != null)
                {
                    string extension = System.IO.Path.GetExtension(fileUpload.FileName);
                    string sPath = string.Format("{0}{1}", Server.MapPath("~/Content/Uploads/UWFile/"), filename);
                    var objFile = Request.Files["fileUpload"];
                    string dPath = Server.MapPath("~/Content/Uploads/UWFile");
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

                            var userId = (UserInformation)Session["UserInformation"];
                            UnderwritingBL underwritingBL = new UnderwritingBL();
                            underwritingBL.SaveUploadData(userId.UserId, FileNo, dataSet);
                            ViewBag.result = "Record Uploaded Successfully!";
                            
                        }
                        catch (Exception ex)
                        {
                            ViewBag.result = "Record Uploaded Fails!";
                            
                        }
                    }
                }

            return ViewBag.result;
        }

        //private BlockchainModels.Models.PropertyInformation setPropertyInformation(string propertyname, int propertyType, string propertySubType, int tenancyType, string streetAddress, int country, int state,
        //                 int city, string zipCode, string yearBuilt, string lastYearRenovated, string netRentableArea, string landArea, int numberofbuildings, int numberofStories,
        //                 int numberofElevators, int actualTotalParkingSpaces, string propertyManagement, decimal? currentCashEquity, int constructionType, int ownershipInterest,
        //                 int purchasedDeveloped, DateTime? purchaseDate, decimal? purchasePrice, DateTime? landPurchaseDate, decimal? landPurchasePrice, DateTime? propertyDevelopmentDate,
        //                 decimal? propertyDevelopmentCost, decimal? constructionRenovationCosts, int railServed, int noofloadingdockhigh, int noofloadingdockgreadlevel, string clearHeight,
        //                 string marketIdentification, string subMarketIdentification, string source, string mSA, decimal? subMarketVacancy, decimal? subjetVacancy, decimal? underwrittenVacancy,
        //                 decimal? appraisalVacancy, decimal? subMarketRentalRate, decimal? subjectRentalRate, decimal? underwrittenRentalRate, decimal? appraisalRentalRate, string marketDescription,
        //                 string brokerCommentary)
        //{
        //    var objPropInfo = new BlockchainModels.Models.PropertyInformation();
        //    //objPropInfo.Id = objPropertyInformation.Id;
        //    objPropInfo.PropertyName = propertyname;
        //    objPropInfo.PropertyTypeId = propertyType;
        //    objPropInfo.PropertySubType = propertySubType;
        //    objPropInfo.TenancyType = tenancyType;
        //    objPropInfo.StreetAddress = streetAddress;
        //    objPropInfo.CountryId = country;
        //    objPropInfo.StateId = state;
        //    objPropInfo.CityId = city;
        //    objPropInfo.ZipCode = zipCode;
        //    objPropInfo.YearBuilt = yearBuilt;
        //    objPropInfo.YearLastRenovated = lastYearRenovated;
        //    objPropInfo.NetRentableArea = netRentableArea;
        //    objPropInfo.LandArea = landArea;
        //    objPropInfo.NumberOfBuildings = numberofbuildings;
        //    objPropInfo.NumberOfStories = numberofStories;
        //    objPropInfo.NumberOfElevators = numberofElevators;
        //    objPropInfo.ActualTotalParkingSpaces = actualTotalParkingSpaces;
        //    objPropInfo.PropertyManagement = propertyManagement;
        //    objPropInfo.CurrentCashEquity = currentCashEquity;
        //    objPropInfo.ConstructionTypeId = constructionType;
        //    objPropInfo.OwnershipInterestId = ownershipInterest;
        //    objPropInfo.PurchasedDevelopedId = purchasedDeveloped;
        //    objPropInfo.PurchaseDate = purchaseDate;
        //    objPropInfo.PurchasePrice = purchasePrice;
        //    objPropInfo.LandPurchaseDate = landPurchaseDate;
        //    objPropInfo.LandPurchasePrice = landPurchasePrice;
        //    objPropInfo.PropertyDevelopmentDate = propertyDevelopmentDate;
        //    objPropInfo.PropertyDevelopmentCost = propertyDevelopmentCost;
        //    objPropInfo.ConstructionRenovationCosts = constructionRenovationCosts;
        //    objPropInfo.RailServedId = railServed;
        //    objPropInfo.NumberOfLoadingDockHigh = noofloadingdockhigh;
        //    objPropInfo.NumberOfLoadingDockGradeLevel = noofloadingdockgreadlevel;
        //    objPropInfo.ClearHeight = clearHeight;
        //    objPropInfo.MarketIdentification = marketIdentification;
        //    objPropInfo.SubmarketIdentification = subMarketIdentification;
        //    objPropInfo.Source = source;
        //    objPropInfo.MSA = mSA;
        //    objPropInfo.SubMarketVacancy = subMarketVacancy;
        //    objPropInfo.SubjectVacancy = subjetVacancy;
        //    objPropInfo.UnderwrittenVacancy = underwrittenVacancy;
        //    objPropInfo.AppraisalVacancy = appraisalVacancy;
        //    objPropInfo.SubmarketRentalRate = subMarketRentalRate;
        //    objPropInfo.SubjectRentalRate = subjectRentalRate;
        //    objPropInfo.UnderwrittenRentalRate = underwrittenRentalRate;
        //    objPropInfo.AppraisalRentalRate = appraisalRentalRate;
        //    objPropInfo.MarketDescription = marketDescription;
        //    objPropInfo.BrokerCommentary = brokerCommentary;
        //    objPropInfo.CreatedAt = DateTime.Now;
        //    objPropInfo.CreatedBy = 1;
        //    objPropInfo.UpdatedAt = DateTime.Now;
        //    objPropInfo.UpdatedBy = 1;
        //    return objPropInfo;
        //}
    }
}