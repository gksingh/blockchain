using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Broker.Controllers
{
    public class BrokerLogController : Controller
    {
        // GET: Broker/BrokerLoan
        public ActionResult BrokerLogs()
        {
            return View();
        }
    }
}