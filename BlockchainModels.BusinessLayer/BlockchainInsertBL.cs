using System.Text;
using System.Threading.Tasks;
using BlockchainModels.Repository;
using BlockchainModels.Models;
using BlockchainModels.MultiChain;
using BlockchainModels.Common;
using BlockchainModels.MultiChain.Util;

using BlockchainModels.Models.DAL;
using Newtonsoft.Json;
using System;
using System.Threading;
using BlockchainModels.MultiChain.Response;
using System.Collections.Generic;
using System.Linq;

namespace BlockchainModels.BusinessLayer
{
    public class BlockchainInsertBL
    {
        private MultiChainClient _Client = null;
        //Blocks _blocks = new Blocks();
    
       // Address _address = new Address();
        public void PublishProperty(PropertyInformation propertyInformation, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "PropertyInfo_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(propertyInformation);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);

            using (DataContext objDataContext = new DataContext())
            {
                propertyInformation.TransactionHash = TransactionHash;
                propertyInformation.BlockHash = BlockHash;
                objDataContext.PropertyInformations.Attach(propertyInformation);
                objDataContext.SaveChanges();
                objDataContext.Entry(propertyInformation).State = System.Data.Entity.EntityState.Modified;
                objDataContext.SaveChanges();
            }
        }

        public void PublishDealDetails(UWDealDetail uwDealDetails, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "DealInfo_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(uwDealDetails);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);

            using (DataContext objDataContext = new DataContext())
            {
                uwDealDetails.TransactionHash = TransactionHash;
                uwDealDetails.BlockHash = BlockHash;
                objDataContext.UWDealDetails.Attach(uwDealDetails);
                objDataContext.SaveChanges();
                objDataContext.Entry(uwDealDetails).State = System.Data.Entity.EntityState.Modified;
                objDataContext.SaveChanges();
            }
        }

        public void PublishUWUnderwriting(UWUnderwriting uwUnderwriting, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "Underwritings_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(uwUnderwriting);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);

            using (DataContext objDataContext = new DataContext())
            {
                uwUnderwriting.TransactionHash = TransactionHash;
                uwUnderwriting.BlockHash = BlockHash;
                objDataContext.UWUnderwritings.Attach(uwUnderwriting);
                objDataContext.SaveChanges();
                objDataContext.Entry(uwUnderwriting).State = System.Data.Entity.EntityState.Modified;
                objDataContext.SaveChanges();
            }
        }

        public void PublishExpenseReimbursementCalculation(List<ExpenseReimbursementCalculation> lstExpReimCalc, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "ExpenseReimCalc_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(lstExpReimCalc);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);
            foreach (var objExpRembCalc in lstExpReimCalc)
            {
                using (DataContext objDataContext = new DataContext())
                {
                    objExpRembCalc.TransactionHash = TransactionHash;
                    objExpRembCalc.BlockHash = BlockHash;
                    objDataContext.ExpenseReimbursementCalculations.Attach(objExpRembCalc);
                    objDataContext.SaveChanges();
                    objDataContext.Entry(objExpRembCalc).State = System.Data.Entity.EntityState.Modified;
                    objDataContext.SaveChanges();
                }
            }
        }
        public void PublishRentRoll(List<RentRoll> lstRentRoll, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "ExpenseReimCalc_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(lstRentRoll);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);
            foreach (var objRentRoll in lstRentRoll)
            {
                using (DataContext objDataContext = new DataContext())
                {
                    objRentRoll.TransactionHash = TransactionHash;
                    objRentRoll.BlockHash = BlockHash;
                    objDataContext.RentRolls.Attach(objRentRoll);
                    objDataContext.SaveChanges();
                    objDataContext.Entry(objRentRoll).State = System.Data.Entity.EntityState.Modified;
                    objDataContext.SaveChanges();
                }
            }
        }
        public void PublishPercentageRentCalculation(List<PercentageRentCalculation> lstPerRentCalc, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "PerRentCalc_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(lstPerRentCalc);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);
            foreach (var objPerRentCalc in lstPerRentCalc)
            {
                using (DataContext objDataContext = new DataContext())
                {
                    objPerRentCalc.TransactionHash = TransactionHash;
                    objPerRentCalc.BlockHash = BlockHash;
                    objDataContext.PercentageRentCalculations.Attach(objPerRentCalc);
                    objDataContext.SaveChanges();
                    objDataContext.Entry(objPerRentCalc).State = System.Data.Entity.EntityState.Modified;
                    objDataContext.SaveChanges();
                }
            }
        }
        public void PublishRentRoll(RentRoll objRentRoll, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "RentRoll_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(objRentRoll);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);

            using (DataContext objDataContext = new DataContext())
            {
                objRentRoll.TransactionHash = TransactionHash;
                objRentRoll.BlockHash = BlockHash;
                objDataContext.RentRolls.Attach(objRentRoll);
                objDataContext.SaveChanges();
                objDataContext.Entry(objRentRoll).State = System.Data.Entity.EntityState.Modified;
                objDataContext.SaveChanges();
            }
        }
        public void PublishBorrowerInfo(BorrowerInfo objBorrowerInfo, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "BorrowerInfo_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(objBorrowerInfo);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);

            using (DataContext objDataContext = new DataContext())
            {
                objBorrowerInfo.TransactionHash = TransactionHash;
                objBorrowerInfo.BlockHash = BlockHash;
                objDataContext.BorrowerInfos.Attach(objBorrowerInfo);
                objDataContext.SaveChanges();
                objDataContext.Entry(objBorrowerInfo).State = System.Data.Entity.EntityState.Modified;
                objDataContext.SaveChanges();
            }
        }
        public void PublishSupportedDocument(List<SupportedDocument> lstSupportedDocument, MultiChainSettings applicationSettings, int id)
        {
            string TransactionHash = "";
            string BlockHash = "";
            string streamName = "SupportedDocument_" + id.ToString();
            string streamPropInfo = JsonConvert.SerializeObject(lstSupportedDocument);
            BlockchainConnection(streamPropInfo, applicationSettings, out TransactionHash, out BlockHash, streamName);
            foreach (var objSupportedDocument in lstSupportedDocument)
            {
                using (DataContext objDataContext = new DataContext())
                {
                    objSupportedDocument.TransactionHash = TransactionHash;
                    objSupportedDocument.BlockHash = BlockHash;
                    objDataContext.SupportedDocuments.Attach(objSupportedDocument);
                    objDataContext.SaveChanges();
                    objDataContext.Entry(objSupportedDocument).State = System.Data.Entity.EntityState.Modified;
                    objDataContext.SaveChanges();
                }
            }
        }
        
        public int getTotalBlock(MultiChainSettings applicationSettings)
        {
           
            MultiChainConnection multiChainConnection = new MultiChainConnection();
            multiChainConnection.Hostname = applicationSettings.Hostname;
            multiChainConnection.Port = Convert.ToInt32(applicationSettings.Port);
            multiChainConnection.Username = applicationSettings.Username;
            multiChainConnection.Password = applicationSettings.Password;
            multiChainConnection.ChainName = applicationSettings.ChainName;
            multiChainConnection.BurnAddress = applicationSettings.BurnAddress;
            multiChainConnection.RootNodeAddress = applicationSettings.RootNodeAddress;

            _Client = new MultiChainClient(multiChainConnection);
            JsonRpcResponse<int> response = null;
            //Task.Run(async () =>
            //{
            //    response = await _Client.Block.GetBlockCountAsync();
            //}).GetAwaiter().GetResult();
            return  0;// response.Result;
        }

        public BlockResponse getBlockResponse(MultiChainSettings applicationSettings, string txid)
        {
            BlockResponse objBlockResponse = new BlockResponse();
            MultiChainConnection multiChainConnection = new MultiChainConnection();
            multiChainConnection.Hostname = applicationSettings.Hostname;
            multiChainConnection.Port = Convert.ToInt32(applicationSettings.Port);
            multiChainConnection.Username = applicationSettings.Username;
            multiChainConnection.Password = applicationSettings.Password;
            multiChainConnection.ChainName = applicationSettings.ChainName;
            multiChainConnection.BurnAddress = applicationSettings.BurnAddress;
            multiChainConnection.RootNodeAddress = applicationSettings.RootNodeAddress;

            _Client = new MultiChainClient(multiChainConnection);
            
            string BlockHash = null;
            Task.Run(async () =>
            {
                JsonRpcResponse<RawTransactionResponse> response;
                response = _Client.Transaction.GetRawTransactionVerbose(txid);
                BlockHash = response.Result.BlockHash;
            }).GetAwaiter().GetResult();

            _Client = new MultiChainClient(multiChainConnection);
            JsonRpcResponse<BlockResponse> response1;
            Task.Run(async () =>
            {
                response1 = _Client.Block.GetBlock(BlockHash, true);
                if (response1 != null && response1.Result != null)
                {
                    objBlockResponse.Hash = response1.Result.Hash;
                    objBlockResponse.Miner = response1.Result.Miner;
                    objBlockResponse.Confirmations = response1.Result.Confirmations;
                    objBlockResponse.Size = response1.Result.Size;
                    objBlockResponse.Height = response1.Result.Height;
                    objBlockResponse.Version = response1.Result.Version;
                    objBlockResponse.MerkleRoot = response1.Result.MerkleRoot;
                    objBlockResponse.Tx = response1.Result.Tx;
                    objBlockResponse.TxCount = response1.Result.TxCount;
                    objBlockResponse.Time = response1.Result.Time;
                    objBlockResponse.Nonce = response1.Result.Nonce;
                    objBlockResponse.Bits = response1.Result.Bits;
                    objBlockResponse.Difficulty = response1.Result.Difficulty;
                    objBlockResponse.Chainwork = response1.Result.Chainwork;
                    objBlockResponse.PreviousBlockHash = response1.Result.PreviousBlockHash;
                    objBlockResponse.NextBlockHash = response1.Result.NextBlockHash;
                }
            }).GetAwaiter().GetResult();
            return objBlockResponse;
        }
        public BlockResponse getBlockResponseInfo(MultiChainSettings applicationSettings, string hash)
        {
            BlockResponse objBlockResponse = new BlockResponse();
            MultiChainConnection multiChainConnection = new MultiChainConnection();
            multiChainConnection.Hostname = applicationSettings.Hostname;
            multiChainConnection.Port = Convert.ToInt32(applicationSettings.Port);
            multiChainConnection.Username = applicationSettings.Username;
            multiChainConnection.Password = applicationSettings.Password;
            multiChainConnection.ChainName = applicationSettings.ChainName;
            multiChainConnection.BurnAddress = applicationSettings.BurnAddress;
            multiChainConnection.RootNodeAddress = applicationSettings.RootNodeAddress;

            
            _Client = new MultiChainClient(multiChainConnection);
            JsonRpcResponse<BlockResponse> response1;
            try
            {
                Task.Run(async () =>
                {
                    response1 = _Client.Block.GetBlock(hash, true);
                    if (response1 != null && response1.Result != null)
                    {
                        objBlockResponse.Hash = response1.Result.Hash;
                        objBlockResponse.Miner = response1.Result.Miner;
                        objBlockResponse.Confirmations = response1.Result.Confirmations;
                        objBlockResponse.Size = response1.Result.Size;
                        objBlockResponse.Height = response1.Result.Height;
                        objBlockResponse.Version = response1.Result.Version;
                        objBlockResponse.MerkleRoot = response1.Result.MerkleRoot;
                        objBlockResponse.Tx = response1.Result.Tx;
                        objBlockResponse.TxCount = response1.Result.TxCount;
                        if (objBlockResponse.TxCount >= 1)
                            objBlockResponse.FirstTxId = response1.Result.Tx[response1.Result.TxCount - 1];
                        objBlockResponse.Time = response1.Result.Time;
                        objBlockResponse.Nonce = response1.Result.Nonce;
                        objBlockResponse.Bits = response1.Result.Bits;
                        objBlockResponse.Difficulty = response1.Result.Difficulty;
                        objBlockResponse.Chainwork = response1.Result.Chainwork;
                        objBlockResponse.PreviousBlockHash = response1.Result.PreviousBlockHash;
                        objBlockResponse.NextBlockHash = response1.Result.NextBlockHash;
                    }
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {

            }
            if(objBlockResponse.FirstTxId!=null)
                getBlockchainData(applicationSettings, objBlockResponse.FirstTxId, objBlockResponse);
            return objBlockResponse;
        }

        public BlockResponse getBlockchainData(MultiChainSettings applicationSettings, string txId, BlockResponse objBlockResponse)
        {
            MultiChainConnection multiChainConnection = new MultiChainConnection();
            multiChainConnection.Hostname = applicationSettings.Hostname;
            multiChainConnection.Port = Convert.ToInt32(applicationSettings.Port);
            multiChainConnection.Username = applicationSettings.Username;
            multiChainConnection.Password = applicationSettings.Password;
            multiChainConnection.ChainName = applicationSettings.ChainName;
            multiChainConnection.BurnAddress = applicationSettings.BurnAddress;
            multiChainConnection.RootNodeAddress = applicationSettings.RootNodeAddress;


            _Client = new MultiChainClient(multiChainConnection);
            JsonRpcResponse<string> response;
            Task.Run(async () =>
            {
                response = _Client.Transaction.GetRawTransactionId(txId);
                try
                {
                    if (response != null && response.Result != null)
                    {
                        var hexData = HextoString(response.Result.ToString());
                        var str = hexData.Substring(hexData.IndexOf("[{"));
                        objBlockResponse.ActualData = str.Substring(0, str.IndexOf("}]"));
                    }
                }
                catch(Exception ie)
                {

                }
                
            }).GetAwaiter().GetResult();
            return objBlockResponse;
        }

        public  string HextoString(string hex)
        {

            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            string s = Encoding.ASCII.GetString(raw);
            return s;
        }


        private void BlockchainConnection(string streamPropInfo, MultiChainSettings applicationSettings, out string TransactionHash, out string BlockHash, string streamName)
        {
            JsonRpcResponse<string> response;
            MultiChainConnection multiChainConnection = new MultiChainConnection();
            multiChainConnection.Hostname = applicationSettings.Hostname;
            multiChainConnection.Port = Convert.ToInt32(applicationSettings.Port);
            multiChainConnection.Username = applicationSettings.Username;
            multiChainConnection.Password = applicationSettings.Password;
            multiChainConnection.ChainName = applicationSettings.ChainName;
            multiChainConnection.BurnAddress = applicationSettings.BurnAddress;
            multiChainConnection.RootNodeAddress = applicationSettings.RootNodeAddress;


            _Client = new MultiChainClient(multiChainConnection);
            response = null;
            try
            {
                Task.Run(async () =>
                {
                    response = _Client.Stream.CreateFrom(multiChainConnection.RootNodeAddress, streamName, false, new { data = streamPropInfo });
                    await _Client.Asset.SubscribeAsync(streamName, true);

                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) { }

            if (response != null)
            {
                TransactionHash = response.Result;
            }
            else
            {
                TransactionHash = "";
            }
            //Thread.Sleep(20000);
            //JsonRpcResponse<RawTransactionResponse> blockHash = _Client.Transaction.GetRawTransactionVerbose(response.Result);
            BlockHash = null;// blockHash.Result.BlockHash;
        }
    }
}
