using BlockchainModels.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BlockchainModels.Models;
using BlockchainModels.Repository;
using BlockchainModels.BusinessLayer;
using BlockchainModels.Common;
using BlockchainModels.MultiChain.Response;

namespace BlockchainModels.Areas.Logs.Controllers
{
    public class LogController : BaseController
    {
        BorrowerInformationRepository borrowerInformationRepository = new BorrowerInformationRepository();
        PropertyInformationRepository propertyInformationRepository = new PropertyInformationRepository();
        SupportedDocumentRepository supportedDocumentRepository = new SupportedDocumentRepository();
        UWInformationRepository uWInformationRepository = new UWInformationRepository();
        BlockchainInsertBL blockchainInsertBL = new BlockchainInsertBL();


        // GET: Logs/log
        public ActionResult Logs(string id = "")
        {
            BlockchainInsertBL objBlockchainInsert = new BlockchainInsertBL();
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

            BlockResponse b = objBlockchainInsert.getBlockResponseInfo(multiChainSettings, "00a59f3260c8a414ddad19351de3827450082fce60be81f66d01b40faefa969f");
            if (b == null)
            {
                //ExplorerError error = new ExplorerError();
                //error.Errors.Add("Block not found. Try again or contact us for assistance");
                //TempData["Errors"] = error;
                return RedirectToAction("Index");
            }
            b.DateAndTime = UnixTimeStampToDateTime(b.Time);
            if(b.Tx.Count >=1)
                b.FirstTxId = b.Tx[0];
            return View(b);
        }

        public ActionResult Block(string id = "")
        {
            BlockchainInsertBL objBlockchainInsert = new BlockchainInsertBL();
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

            BlockResponse b = objBlockchainInsert.getBlockResponseInfo(multiChainSettings, id);
            if (b == null)
            {
                //ExplorerError error = new ExplorerError();
                //error.Errors.Add("Block not found. Try again or contact us for assistance");

                //TempData["Errors"] = error;
                return RedirectToAction("Index");
            }
            b.DateAndTime = UnixTimeStampToDateTime(b.Time);
            return View("Logs",b);
        }

        public ActionResult BlockInfo(string id = "")
        {
            //block hash,block timing, txid
            string fileNo = GetFileNo(id);

            int usedId = 0;
            string txid = "";
            BorrowerInfo borrowerInfo;
            BlockChainInfo blockChainInfo = new BlockChainInfo();
            BlockchainModels.Models.PropertyInformation propertyInformation;
            if (id.Substring(0, 1) == "b")//property id
            {
                usedId = Convert.ToInt32(id.Substring(1));
                borrowerInfo = borrowerInformationRepository.GetBorrowerInfoById(usedId);
                blockChainInfo.heading = "borrower "+ borrowerInfo.BorrowerName;
                txid = borrowerInfo.TransactionHash;
            }
            else
            {                
                usedId = Convert.ToInt32(id.Substring(1));
                propertyInformation = propertyInformationRepository.GetPropertyInformationById(usedId);
                blockChainInfo.heading = "property " + propertyInformation.PropertyName;
                txid = propertyInformation.TransactionHash;
            }
            
            blockChainInfo.fileNo = fileNo;
            blockChainInfo.txid = txid;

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

            BlockResponse blockResponse = new BlockResponse();

            if (txid != null && txid != "")
            {
                blockResponse = blockchainInsertBL.getBlockResponse(multiChainSettings, txid);
            }

            blockChainInfo.blockResponse = blockResponse;
            blockChainInfo.blockResponse.DateAndTime = UnixTimeStampToDateTime(blockResponse.Time);
            return View(blockChainInfo);
        }
 
        private string UnixTimeStampToDateTime(double unixTimeStamp)
        {
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime.ToString();
        }
     
        private string GetFileNo(string id)
        {
            string fileNo = "";
            if (id != "")
            {
                int usedId = 0;
                if (id.Substring(0, 1) == "p")//property id
                {  //get fileno from property table
                    usedId = Convert.ToInt32(id.Substring(1));
                    var propInfo = propertyInformationRepository.GetPropertyInformationById(usedId);
                    if (propInfo != null)
                    {
                        fileNo = propInfo.FileNo;
                    }
                }
                else if (id.Substring(0, 1) == "b")//borrower id
                {
                    //get fileno from borrower table
                    usedId = Convert.ToInt32(id.Substring(1));
                    var borrowerInfo = borrowerInformationRepository.GetBorrowerInfoById(usedId);
                    if (borrowerInfo != null)
                    {
                        fileNo = borrowerInfo.FileNo;
                    }
                }
            }
            return fileNo;
        }
    }
}