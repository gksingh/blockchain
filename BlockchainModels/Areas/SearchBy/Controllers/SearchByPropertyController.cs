using BlockchainModels.Interface;
using BlockchainModels.Repository;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using BlockchainModels.Controllers;

namespace BlockchainModels.Areas.SearchBy.Controllers
{
    public class SearchByPropertyController : BaseController
    {
        IPropertyInformationRepository objIPropertyInformationRepository = null;
        #region "Constructor"
        public SearchByPropertyController() : this(new PropertyInformationRepository())
        {
        }
        public SearchByPropertyController(IPropertyInformationRepository tmpIPropertyInformationRepository)
        {
            objIPropertyInformationRepository = tmpIPropertyInformationRepository;
        }
        #endregion "End Constructor"

        // GET: SearchBy/SearchByProperty
        public ActionResult SearchByPropertys()
        {
            return View();
        }

        public ActionResult SearchByBorrowers()
        {
            return View();
        }
        public ActionResult getProperty([DataSourceRequest]DataSourceRequest request, string propertyName, string address, string country, string state, string city, string yearBuiltFrom, string yearBuiltTo, string propertyType, string sizeFrom, string sizeTo, string addedInInvFrom, string addedInInvTo)
        {
            var lstCountry = objIPropertyInformationRepository.getCountry().ToList();
            var lstState = objIPropertyInformationRepository.getState().ToList();
            var lstCity = objIPropertyInformationRepository.getCity().ToList();
            int iCountry = 0, iState = 0, iCity = 0, iPropertyType = 0;

            bool result = Int32.TryParse(country, out iCountry);
            bool result1 = Int32.TryParse(state, out iState);
            bool result2 = Int32.TryParse(city, out iCity);
            List<BlockchainModels.Models.PropertyInformation> objList = objIPropertyInformationRepository.getPropertyInformation().ToList();
            List<BlockchainModels.Models.PropertyInformation> lstPropertyName = new List<Models.PropertyInformation>();
            if (objList != null)
            {
                var lstPropertyName1 = new List<Models.PropertyInformation>();
                var lstPriopertyAddress = new List<Models.PropertyInformation>();
                var lstPropertyCountry = new List<Models.PropertyInformation>();
                var lstPropertyYearBuilt = new List<Models.PropertyInformation>();
                var lstPropertyType = new List<Models.PropertyInformation>();
                var lstPropertySize = new List<Models.PropertyInformation>();
                var lstPropertyAddInvTo = new List<Models.PropertyInformation>();

                if (propertyName != null && propertyName != "")
                    lstPropertyName1 = objList.Where(x => x.PropertyName.ToLower().Contains(propertyName.ToLower())).ToList();
                if (address != null && address != "")
                {
                    lstPriopertyAddress = objList.Where(x => x.StreetAddress.ToLower().Contains(address.ToLower())).ToList();
                    lstPropertyName1.AddRange(lstPriopertyAddress);
                }

                if (country != null && country != "" && state != null && state != "" && city != null && city != "")
                {
                    lstPropertyCountry = objList.Where(x => x.CountryId == iCountry.ToString()).ToList();
                    lstPropertyName1.AddRange(lstPropertyCountry);
                }
                else if (country != null && country != "" && state != null && state != "")
                {
                    lstPropertyCountry = objList.Where(x => x.StateId == iState.ToString()).ToList();
                    lstPropertyName1.AddRange(lstPropertyCountry);
                }
                else if (country != null && country != "")
                {
                    lstPropertyCountry = objList.Where(x => x.CityId == iCity.ToString()).ToList();
                    lstPropertyName1.AddRange(lstPropertyCountry);
                }

                if (yearBuiltFrom != null && yearBuiltFrom != "" && yearBuiltTo != null && yearBuiltTo != "")
                {
                    lstPropertyYearBuilt = objList.Where(x => Convert.ToInt32(x.YearBuilt) >= Convert.ToInt32(yearBuiltFrom) && Convert.ToInt32(x.YearBuilt) <= Convert.ToInt32(yearBuiltFrom)).ToList();
                    lstPropertyName1.AddRange(lstPropertyYearBuilt);
                }
                if (propertyType != null && propertyType != "")
                {
                    lstPropertyType = objList.Where(x => x.PropertyTypeId == iPropertyType).ToList();
                    lstPropertyName1.AddRange(lstPropertyType);
                }
                if (sizeFrom != null && sizeFrom != "" && sizeTo != null && sizeTo != "")
                {
                    lstPropertySize = objList.ToList().Where(x => Convert.ToDecimal(x.LandArea) >= Convert.ToDecimal(sizeFrom) && Convert.ToDecimal(x.LandArea) <= Convert.ToDecimal(sizeTo)).ToList();
                    lstPropertyName1.AddRange(lstPropertySize);
                }
                if (addedInInvFrom != null && addedInInvFrom != "" && addedInInvTo != null && addedInInvTo != "")
                {
                    lstPropertyAddInvTo = objList.Where(x => Convert.ToDateTime(x.UpdatedAt) >= Convert.ToDateTime(addedInInvFrom) && Convert.ToDateTime(x.UpdatedAt) <= Convert.ToDateTime(addedInInvTo)).ToList();
                    lstPropertyName1.AddRange(lstPropertyAddInvTo);
                }
                return Json(lstPropertyName1.ToDataSourceResult(request));
            }
            else
            {
                return Json(lstPropertyName.ToDataSourceResult(request));
            }
            return Json(lstPropertyName.ToDataSourceResult(request));
        }
        public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(getBorrowerInfo().ToDataSourceResult(request));
        }
        public List<BorrowerInfo> getBorrowerInfo()
        {
            var lstBorrowerInfo = new List<BorrowerInfo>();
            using (var dbContext = new DataContext())
            {
                lstBorrowerInfo = dbContext.BorrowerInfos.ToList();
            }
            return lstBorrowerInfo;
        }
        #region "DroupDownList"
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
        #endregion
    }
}