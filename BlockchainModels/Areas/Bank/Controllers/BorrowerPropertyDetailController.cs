using BlockchainModels.Models;
using BlockchainModels.Repository;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Bank.Controllers
{
    public class BorrowerPropertyDetailController : Controller
    {
        // GET: Bank/BorrowerPropertyDetail
        [HttpGet]
        public ActionResult BorrowerPropertyDetails(string id="")
        {
            BrokerRepository brokerRepository = new BrokerRepository();
            ManageLoanModel model = new ManageLoanModel();
            var lstSupportedDoc = new List<SupportedDocument>();
            BorrowerInfo borrowerInfo = new BorrowerInfo();
            if (id != "" && id != null)
            {
                ViewBag.LoanId = id;
                borrowerInfo = brokerRepository.GetBorrowerInfoById(Convert.ToInt32(id));
                //lstSupportedDoc = brokerRepository.getSupportedDocumentByLoanNo(id).ToList();
                model.borrowerInfo = borrowerInfo;
                ViewBag.LoanRequestedAmount = borrowerInfo.LoanAmountRequested;
                //model.lstSupportedDocuments = lstSupportedDoc;
            }
            return View(model);
        }

        public ActionResult getSupportedDocument([DataSourceRequest]DataSourceRequest request, string LoanNo)
        {
            BrokerRepository brokerRepository = new BrokerRepository();
            var lstSupportedDoc = brokerRepository.getSupportedDocumentByLoanNo(LoanNo).ToList();
            int i = 1;
            foreach(var objSuppDoc in lstSupportedDoc)
            {
                objSuppDoc.Id = i;
                i = i + 1;
            }
            return Json(lstSupportedDoc.ToDataSourceResult(request));
        }
        public ActionResult Download(string Id)
        {
            string file = HostingEnvironment.MapPath("~/Content/Uploads/" + Id);
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(file, contentType, Path.GetFileName(file));
        }
    }
}