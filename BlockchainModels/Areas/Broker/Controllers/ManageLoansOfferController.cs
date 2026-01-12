using BlockchainModels.Areas.Broker.Models;
using BlockchainModels.BusinessLayer;
using BlockchainModels.Models;
using BlockchainModels.Repository;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Broker.Controllers
{
    public class ManageLoansOfferController : Controller
    {
        // GET: Broker/ManageLoansOffer
        public ActionResult ManageLoansOffers()
        {          
            return View();
        }
        
        public ActionResult GetManageLoansOffers([DataSourceRequest]DataSourceRequest request,string LoanNo)
        {
            BrokerBL brokerBL = new BrokerBL();
            var model = brokerBL.GetAllBorrowerStatus().Where(x=>x.FileNo==LoanNo).ToList();
            return Json(model.ToDataSourceResult(request));
        }
       
        public ActionResult DetailedOffer(string loanId,int bankId)
        {
            
            BrokerBL brokerBL = new BrokerBL();
            DetailedOfferModel model = new DetailedOfferModel();
            PropertyInformationRepository propertyInformationRepository = new PropertyInformationRepository();
            model = brokerBL.GetDetailedOffer(loanId, bankId).FirstOrDefault();
            if (model == null)
            {
                model = new DetailedOfferModel();
                return View(model);
            }

            // var country = propertyInformationRepository.getCountry().Where(x => x.Id == model.CountryId).FirstOrDefault();
            //if (country != null)
            //{
            //    ViewBag.Country = country.Name;
            //}
            ViewBag.Country = model.CountryId;
            ViewBag.state = model.PropStateId;
            ViewBag.state = model.PropCityId;
            //var state = propertyInformationRepository.getState().Where(x => x.Id == model.PropStateId).FirstOrDefault();
            // if (state != null)
            // {
            //     ViewBag.state = state.Name;
            // }
            //var city = propertyInformationRepository.getCity().Where(x => x.Id == model.PropCityId).FirstOrDefault();
            //if (city != null)
            //{
            //    ViewBag.city = city.Name;
            //}

            var purposeType = propertyInformationRepository.getOption().Where(p => p.TableType == "Purpose").Where(x=>x.Id==model.PurposeId).FirstOrDefault();
            if (purposeType != null)
            {
                ViewBag.purposeType = purposeType.OptionName;
            }

            var LoanType = propertyInformationRepository.getOption().Where(p => p.TableType == "LoanType").Where(x => x.Id == model.LoanTypeId).FirstOrDefault();
            if (LoanType != null)
            {
                ViewBag.LoanType = LoanType.OptionName;
            }
            
            var indexType = propertyInformationRepository.getOption().Where(p => p.TableType == "IndexType").Where(x => x.Id == model.IndexTypeId).FirstOrDefault();
            if (indexType != null)
            {
                ViewBag.indexType = indexType.OptionName;
            }

            var prepaymentPenaltyType = propertyInformationRepository.getOption().Where(p => p.TableType == "PrepaymentPenaltyType").Where(x => x.Id == model.PrepaymentPenaltyTypeId).FirstOrDefault();
            if (prepaymentPenaltyType != null)
            {
                ViewBag.prepaymentPenaltyType = prepaymentPenaltyType.OptionName;
            }
            var recourseType = propertyInformationRepository.getOption().Where(p => p.TableType == "RecourseType").Where(x => x.Id == model.RecourseId).FirstOrDefault();
            if (prepaymentPenaltyType != null)
            {
                ViewBag.recourseType = recourseType.OptionName;
            }
           var lockBoxRequirementId = propertyInformationRepository.getOption().Where(p => p.TableType == "StatusType").Where(x => x.Id == model.LockBoxRequirementId).FirstOrDefault();
            if (lockBoxRequirementId != null)
            {
                ViewBag.lockBoxRequirementId = lockBoxRequirementId.OptionName;
            }
           var split = propertyInformationRepository.getOption().Where(p => p.TableType == "StatusType").Where(x => x.Id == model.SplitLoanId).FirstOrDefault();
            if (split != null)
            {
                ViewBag.split = split.OptionName;
            }
            var propertyType = propertyInformationRepository.getOption().Where(p => p.TableType == "PropertyType").Where(x => x.Id == model.PropertyTypeId).FirstOrDefault();
            if (propertyType != null)
            {
                ViewBag.propertyType = propertyType.OptionName;
            }
            var tenancyType = propertyInformationRepository.getOption().Where(p => p.TableType == "TenancyType").Where(x => x.Id == model.TenancyType).FirstOrDefault();
            if (tenancyType != null)
            {
                ViewBag.tenancyType = tenancyType.OptionName;
            }
            var constructionType = propertyInformationRepository.getOption().Where(p => p.TableType == "ConstructionType").Where(x => x.Id == model.ConstructionTypeId).FirstOrDefault();
            if (constructionType != null)
            {
                ViewBag.constructionType = constructionType.OptionName;
            }
            var ownershipInterest = propertyInformationRepository.getOption().Where(p => p.TableType == "OwnershipInterestType").Where(x => x.Id == model.OwnershipInterestId).FirstOrDefault();
            if (ownershipInterest != null)
            {
                ViewBag.ownershipInterest = ownershipInterest.OptionName;
            }
           var purchasedDeveloped = propertyInformationRepository.getOption().Where(p => p.TableType == "PurchasedDevelopedType").Where(x => x.Id == model.PurchasedDevelopedId).FirstOrDefault();
            if (purchasedDeveloped != null)
            {
                ViewBag.purchasedDeveloped = purchasedDeveloped.OptionName;
            }

            var railServed = propertyInformationRepository.getOption().Where(p => p.TableType == "IsRailServed").Where(x => x.Id == model.RailServedId).FirstOrDefault();
            if (railServed != null)
            {
                ViewBag.railServed = railServed.OptionName;
            }
            var debtYieldType = propertyInformationRepository.getOption().Where(p => p.TableType == "DebtYieldType").Where(x => x.Id == model.DebtYeildId).FirstOrDefault();
            if (debtYieldType != null)
            {
                ViewBag.debtYieldType = debtYieldType.OptionName;
            }

            return View(model);
        }


    }
}