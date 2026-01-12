using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BlockchainModels.Models;
using BlockchainModels.Repository;

namespace BlockchainModels.Areas.Broker.Controllers
{
    public class NewLoanApplicationController : Controller
    {
        BrokerRepository brokerRepository = new BrokerRepository();

        // GET: Broker/NewLoanApplication
        [HttpGet]
        public ActionResult NewLoanApplications(int id=0)
        {
            ManageLoanModel model = new ManageLoanModel();
            BorrowerInfo borrowerInfo = new BorrowerInfo();
            if (id > 0)
            {
               
                borrowerInfo = brokerRepository.GetBorrowerInfoById(id);
                model.borrowerInfo = borrowerInfo;
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult NewLoanApplications(ManageLoanModel model)
        {
            UserInformation userInformation = new UserInformation();
            if (Session["UserInformation"] != null)
            {
                userInformation = (UserInformation)Session["UserInformation"];
            }

            int brokerId=brokerRepository.SaveBrokerInfo(model, userInformation.UserId);
            
            return RedirectToAction("SupportedDocuments", "SupportedDocument",new {id= brokerId });

        }

    }
}