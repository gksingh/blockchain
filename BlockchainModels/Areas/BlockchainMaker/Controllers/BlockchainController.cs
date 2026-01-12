using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BlockchainModels.Repository;
using Kendo.Mvc.Extensions;
using BlockchainModels.Controllers;
using BlockchainModels.Interface;
using BlockchainModels.BusinessLayer;
using BlockchainModels.Models;

namespace BlockchainModels.Areas.BlockchainMaker.Controllers
{
    public class BlockchainController : BaseController
    {
        IPropertyInformationRepository objIPropertyInformationRepository = null;

        #region "Constructor"
        public BlockchainController() : this(new PropertyInformationRepository())
        {
        }
        public BlockchainController(IPropertyInformationRepository tmpIPropertyInformationRepository)
        {
            objIPropertyInformationRepository = tmpIPropertyInformationRepository;
        }
        #endregion "End Constructor"

        // GET: BlockchainMaker/Blockchain
        public ActionResult Blockchains()
        {
            return View();
        }

        #region "Fill Droupdown List"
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
        #endregion
    }
}