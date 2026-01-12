using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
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
    public class ManageLoanController : Controller
    {
        ManageLoanRepository objManageLoanRep = new ManageLoanRepository();
        // GET: Broker/ManageLoan
        public ActionResult ManageLoans()
        {
            return View();
        }
        public ActionResult getBorrowerList([DataSourceRequest]DataSourceRequest request)
        {
            var userInformation = new UserInformation();
            var userId = 0;
            if (Session["UserInformation"] != null)
            {
                userInformation = (UserInformation)Session["UserInformation"];
                userId = userInformation.UserId;
            }

            var lstManageLoan = objManageLoanRep.getBorrowerInfo().Where(x=>x.CreatedBy== userId).ToList();

            objManageLoanRep.SetStatus(lstManageLoan);

            return Json(lstManageLoan.ToDataSourceResult(request));
        }




        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Borrower_Destroy([DataSourceRequest] DataSourceRequest request, BorrowerInfoModel objBorrowerInfoModel)
        {            


                objManageLoanRep.DeleteBorrowerInfoModelById(objBorrowerInfoModel);

            return Json(new[] { objBorrowerInfoModel }.ToDataSourceResult(request, ModelState));
        }
    }
}