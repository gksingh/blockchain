using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Logs.Controllers
{
    public class LogMsgController : Controller
    {
        // GET: Logs/LogMsg
        public ActionResult LogMsgs()
        {
            return View();
        }
    }
}