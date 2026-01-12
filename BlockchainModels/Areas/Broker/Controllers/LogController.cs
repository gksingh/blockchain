using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Broker.Controllers
{
    public class LogController : Controller
    {
        // GET: Broker/Log
        public ActionResult Logs()
        {
            return View();
        }
    }
}