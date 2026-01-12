//using BlockchainModels.Common;
using BlockchainModels.Interface;
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
//using BlockchainModels.MultiChain;
//using BlockchainModels.MultiChain.Util;
//using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace BlockchainModels.Repository
{
    public class UWInformationRepository : IUWInformationRepository
    {



        public List<ExpenseReimbursementCalculation> getExpenseReimbursementCalculation(string fileNo)
        {
            var lstExpenseReimbursementCalculation = new List<ExpenseReimbursementCalculation>();
            using (var dbContext = new DataContext())
            {
                lstExpenseReimbursementCalculation = dbContext.ExpenseReimbursementCalculations.Where(x => x.FileNo == fileNo).ToList();
            }
            return lstExpenseReimbursementCalculation;
        }
        public List<RentRoll> getRentRoll(string fileNo)
        {
            var lstRentRoll = new List<RentRoll>();
            using (var dbContext = new DataContext())
            {
                lstRentRoll = dbContext.RentRolls.Where(x => x.FileNo == fileNo).ToList();
            }
            return lstRentRoll;
        }

        public List<UnderwritingIncome> getUnderwritingIncome(string fileNo)
        {
            var lstUnderwritingIncome = new List<UnderwritingIncome>();
            using (var dbContext = new DataContext())
            {
                lstUnderwritingIncome = dbContext.UnderwritingIncomes.Where(x => x.FileNo == fileNo).ToList();
            }
            return lstUnderwritingIncome;
        }

        public List<UWDealDetail> getUWDealDetailInformation(string fileNo)
        {
            var lstUWDealDetail = new List<UWDealDetail>();
            using (var dbContext = new DataContext())
            {
                lstUWDealDetail = dbContext.UWDealDetails.Where(x => x.FileNo == fileNo).ToList();
            }
            return lstUWDealDetail;
        }

        public List<UWUnderwriting> getUWUnderwritings(string fileNo)
        {
            var lstUWUnderwriting = new List<UWUnderwriting>();
            using (var dbContext = new DataContext())
            {
                lstUWUnderwriting = dbContext.UWUnderwritings.Where(x => x.FileNo == fileNo).ToList();
            }
            return lstUWUnderwriting;
        }

        public List<UWDealDetail> getUWDealDetailInformation()
        {
            var lstUWDealDetail = new List<UWDealDetail>();
            using (var dbContext = new DataContext())
            {
                lstUWDealDetail = dbContext.UWDealDetails.ToList();
            }
            return lstUWDealDetail;
        }

        //private MultiChainClient _Client = null;
        //public void SaveIntoBlockChain(UWDealDetail uwDealDetail, MultiChainSettings applicationSettings)
        //{
        //    Publish(uwDealDetail, applicationSettings);
        //}

        //public void Publish(UWDealDetail uwDealDetail, MultiChainSettings applicationSettings)
        //{
        //    MultiChainConnection multiChainConnection = new MultiChainConnection();
        //    multiChainConnection.Hostname = applicationSettings.Hostname;
        //    multiChainConnection.Port = Convert.ToInt32(applicationSettings.Port);
        //    multiChainConnection.Username = applicationSettings.Username;
        //    multiChainConnection.Password = applicationSettings.Password;
        //    multiChainConnection.ChainName = applicationSettings.ChainName;
        //    multiChainConnection.BurnAddress = applicationSettings.BurnAddress;
        //    multiChainConnection.RootNodeAddress = applicationSettings.RootNodeAddress;

        //    _Client = new MultiChainClient(multiChainConnection);

        //    //byte[] value = Encoding.UTF8.GetBytes("gaurav singh");
        //    JsonRpcResponse<string> response = null;


        //    var propertyInformationFieldNames = uwDealDetail.GetType().GetProperties();

        //    string streamName = uwDealDetail.GetType().Name;
        //    string fieldName = "";
        //    string fieldValue = "";
        //    try
        //    {
        //        response = _Client.Stream.CreateFrom(multiChainConnection.RootNodeAddress, streamName, false, new { data = "custom data" });
        //    }
        //    catch (Exception ex)
        //    {
        //        //do nothing
        //    }

        //    string streamPropInfo =  JsonConvert.SerializeObject(uwDealDetail);


        //    JsonRpcResponse<string> response1 = null;

        //    response1 = _Client.Stream.CreateFrom(multiChainConnection.RootNodeAddress, "TestStream1", false, new { data = streamPropInfo });
        //    byte[] bPropertyInfo = Encoding.UTF8.GetBytes(streamPropInfo);
        //    //response1 = _Client.Execute<string>("publishfrom", 0, address, streamName, key, Util.Utility.FormatHex(bPropertyInfo));

        //    //ResponseLogger<string>.Log(response);

        //    Task.Run(async () =>
        //    {


        //        // await _Client.Stream.PublishAsync("TestStream1", "Item", value);
        //        //await _Client.Stream.PublishAsync("TestStream1", "Item1", Encoding.UTF8.GetBytes("sanjay"));
        //        //await _Client.Stream.PublishAsync("TestStream1", "Item2", Encoding.UTF8.GetBytes("amit"));
        //        //await _Client.Stream.PublishAsync("TestStream1", "Item3", Encoding.UTF8.GetBytes("dilip"));
        //        //await _Client.Stream.PublishAsync("TestStream1", "Item4", Encoding.UTF8.GetBytes("arpit"));

        //        foreach (var prop in propertyInformationFieldNames)
        //        {
        //            fieldName = prop.Name;
        //            fieldValue = "";
        //            try
        //            {
        //                fieldValue = uwDealDetail.GetType().GetProperty(fieldName).GetValue(uwDealDetail).ToString();
        //            }
        //            catch (Exception ex)
        //            {
        //                fieldValue = "";
        //            }
        //            byte[] value = Encoding.UTF8.GetBytes(fieldValue);
        //            await _Client.Stream.PublishAsync(streamName, fieldName, value);
        //        }

        //        await _Client.Asset.SubscribeAsync(streamName, true);

        //    }).GetAwaiter().GetResult();

        //    //ResponseLogger<string>.Log(response);
        //}


        public int SaveUWDealDeatials(UWDealDetail model, int userId)

        {
            var dbContext = new DataContext();

            var tempModel = dbContext.UWDealDetails.Where(x => x.CreatedBy == userId && x.FileNo == model.FileNo).FirstOrDefault();

            if (model.Id > 0 && tempModel != null)
            {

                model.CreatedAt = DateTime.Now;
                model.CreatedBy = userId;
                model.UpdatedAt = DateTime.Now;
                model.UpdatedBy = userId;

                dbContext.Entry(model).State = System.Data.Entity.EntityState.Modified;

                dbContext.SaveChanges();
            }
            else
            {
                model.Id = 0;
                model.CreatedAt = DateTime.Now;
                model.CreatedBy = userId;
                model.UpdatedAt = DateTime.Now;
                model.UpdatedBy = userId;
                dbContext.UWDealDetails.Add(model);
                dbContext.SaveChanges();
            }

            return model.Id;
        }

        public int SaveUnderwritings(UWUnderwriting model, int userId)

        {
            var dbContext = new DataContext();

            var tempModel = dbContext.UWUnderwritings.Where(x => x.CreatedBy == userId && x.FileNo == model.FileNo).FirstOrDefault();


            if (model.Id > 0 && tempModel != null)
            {
                model.CreatedAt = DateTime.Now;
                model.CreatedBy = userId;
                model.UpdatedAt = DateTime.Now;
                model.UpdatedBy = userId;
                dbContext.Entry(model).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
            }
            else
            {
                model.Id = 0;
                model.CreatedAt = DateTime.Now;
                model.CreatedBy = userId;
                model.UpdatedAt = DateTime.Now;
                model.UpdatedBy = userId;
                dbContext.UWUnderwritings.Add(model);
                dbContext.SaveChanges();
            }

            return model.Id;
        }
        public List<UnderwritingIncome> GetUnderwritingIncome(string FileNo)
        {
            if (FileNo != null && FileNo != "")
            {

                using (var dbContext = new DataContext())
                {
                    return dbContext.UnderwritingIncomes.Where(p => p.FileNo == FileNo).ToList();

                }
            }
            return new List<UnderwritingIncome>();
        }
        public void SaveUnderwritingIncome(List<UnderwritingIncome> lstUnderwritingIncome)
        {
            foreach (var underwritingIncome in lstUnderwritingIncome)
            {
                using (var dbContext = new DataContext())
                {
                    if (underwritingIncome != null && underwritingIncome.Id > 0)
                    {

                        dbContext.Entry(underwritingIncome).State = System.Data.Entity.EntityState.Modified;
                        dbContext.SaveChanges();

                    }
                    else
                    {

                        dbContext.UnderwritingIncomes.Add(underwritingIncome);
                        dbContext.SaveChanges();

                    }
                }
            }
        }


    }
}
