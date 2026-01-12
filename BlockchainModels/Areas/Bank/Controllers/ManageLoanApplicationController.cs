using BlockchainModels.Models;
using BlockchainModels.Repository;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Bank.Controllers
{
    public class ManageLoanApplicationController : Controller
    {
        ManageLoanRepository objManageLoanRep = new ManageLoanRepository();
        // GET: Bank/ManageLoanApplication
        public ActionResult ManageLoanApplications()
        {
            ViewBag.Message = "";
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
                TempData["Message"] = null;
            }
            return View();
        }

        public ActionResult UpdateRejects(string id)
        {
            ViewBag.Message = "";
            objManageLoanRep.UpdateProperty(id);
            //Reject loanid/borrowerid in PropertyInformation Page
            var userInformation = (UserInformation)Session["UserInformation"];
            objManageLoanRep.RejectPropertyStatusById(id, userInformation.UserId);
            return View("ManageLoanApplications");
        }


        public ActionResult UpdateAccepts(string id)
        {
            //Reject loanid/borrowerid in PropertyInformation Page
            ViewBag.Message = "";

            var userInformation = (UserInformation)Session["UserInformation"];

            bool isInBlockChain= objManageLoanRep.IsDealDetailsAreInBlockChain(id, userInformation.UserId);

            if (!isInBlockChain)
            {
                TempData["Message"] = "Please save data in block chain to make offer.";
                ViewBag.Message = "Please save data in block chain to make offer.";
            }
            else
            {
                objManageLoanRep.AcceptPropertyStatusById(id, userInformation.UserId);
            }
            return View("ManageLoanApplications");
        }


        public ActionResult getBorrowerList([DataSourceRequest]DataSourceRequest request)
        {
            ViewBag.Message = "";
            int UserId = ((UserInformation)Session["UserInformation"]).UserId;
            var lstManageLoan = objManageLoanRep.getBorrowerInfoAndBrokerEmailByUserId(UserId);
            return Json(lstManageLoan.ToDataSourceResult(request));
        }
    } 
}