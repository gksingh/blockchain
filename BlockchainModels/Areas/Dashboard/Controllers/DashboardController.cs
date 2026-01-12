using BlockchainModels.BusinessLayer;
using BlockchainModels.Common;
using BlockchainModels.Controllers;
using BlockchainModels.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlockchainModels.Areas.Dashboard.Controllers
{
    public class DashboardController : BaseController
    {
        DashboardRepository objDashRepo = new DashboardRepository();
        BlockchainInsertBL objBlockchainInsert = new BlockchainInsertBL();
        // GET: Dashboard/Dashboard
        public ActionResult Dashboards()
        {
            var objDashboard = objDashRepo.getDashboard();

            ViewBag.BlockBorrowers = objDashboard.BlockBorrowers;
            ViewBag.StaticBorrowers = objDashboard.StaticBorrowers;
            ViewBag.TotalBorrowers = objDashboard.TotalBorrowers;

            ViewBag.BlockProperty = objDashboard.BlockProperty;
            ViewBag.StaticProperty = objDashboard.StaticProperty;
            ViewBag.TotalProperty = objDashboard.TotalProperty;

            MultiChainSettings multiChainSettings = new MultiChainSettings();

            multiChainSettings.FromAddress = AppSettings.FromAddress;
            multiChainSettings.ToAddress = AppSettings.ToAddress;
            multiChainSettings.Hostname = AppSettings.Hostname;
            multiChainSettings.Port = AppSettings.Port;
            multiChainSettings.Username = AppSettings.Username;
            multiChainSettings.Password = AppSettings.Password;
            multiChainSettings.ChainName = AppSettings.ChainName;
            multiChainSettings.BurnAddress = AppSettings.BurnAddress;
            multiChainSettings.RootNodeAddress = AppSettings.RootNodeAddress;
            ViewBag.TotalBlock = objBlockchainInsert.getTotalBlock(multiChainSettings);

            return View();
        }
    }
}