using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Repository
{
    public class ManageLoanRepository
    {

        public void RejectPropertyStatusById(string FileNo,int createdId)
        {
            var propertyInfo = new PropertyInformation();
            using (var objContext = new DataContext())
            {
                propertyInfo = objContext.PropertyInformations.Where(x => x.FileNo == FileNo && x.CreatedBy == createdId).FirstOrDefault();
                if (propertyInfo != null)
                {
                    propertyInfo.Status = "Rejected";
                    objContext.SaveChanges();
                }
            }
            
        }

        public void AcceptPropertyStatusById(string FileNo, int createdId)
        {
            var propertyInfo = new PropertyInformation();
            using (var objContext = new DataContext())
            {
                propertyInfo = objContext.PropertyInformations.Where(x => x.FileNo == FileNo && x.CreatedBy == createdId).FirstOrDefault();
                if (propertyInfo != null)
                {
                    propertyInfo.Status = "Make Offer";
                    objContext.SaveChanges();
                }
            }

        }

        public bool IsDealDetailsAreInBlockChain(string FileNo, int createdId)
        {
            var uWDealDetail = new UWDealDetail();
            using (var objContext = new DataContext())
            {
                uWDealDetail = objContext.UWDealDetails.Where(x => x.FileNo == FileNo && x.CreatedBy == createdId).FirstOrDefault();
                if (uWDealDetail != null)
                    return uWDealDetail.IsBlockChainSaved;
                else
                    return false;
            }

        }

        public List<BorrowerInfoModel> getBorrowerInfo()
        {
            var lstBorrowerInfo = new List<BorrowerInfo>();
            using (var objContext = new DataContext())
            {
                 lstBorrowerInfo = objContext.BorrowerInfos.ToList();
            }
            var lstBorrowerInfoModel= CreateBorrowerInfoModel(lstBorrowerInfo);
            var lstUWDealInfo = getUWDealInfo();
            foreach(var objBorrowerInfoModel in lstBorrowerInfoModel)
            {
                objBorrowerInfoModel.LoanAmountOffered = LoanAmtOffered(lstUWDealInfo, objBorrowerInfoModel.Id.ToString());
            }
            return lstBorrowerInfoModel;
        }

        public void SetStatus(List<BorrowerInfoModel> lstManageLoan)
        {
            foreach (var loan in lstManageLoan)
            {
                using (var objContext = new DataContext())
                {
                    var propertyInfo = objContext.PropertyInformations.Where(x=>x.FileNo==loan.FileNo).ToList();

                }

                loan.Status = "";
            }
        }

        public List<BorrowerInfoModel> getBorrowerInfoByUserId(int UserId)
        {
            var lstBorrowerInfo = new List<BorrowerInfo>();
            using (var objContext = new DataContext())
            {
                lstBorrowerInfo = objContext.BorrowerInfos.ToList();
            }
            var lstBorrowerInfoModel = CreateBorrowerInfoModel(lstBorrowerInfo);

            var lstUWDealInfo = getUWDealInfo().Where(x=>x.CreatedBy == UserId).ToList();
            var lstPropertyInfo = getPropertyInfo().Where(x => x.CreatedBy == UserId).ToList();

            foreach (var objBorrowerInfoModel in lstBorrowerInfoModel)
            {
                objBorrowerInfoModel.LoanAmountOffered = LoanAmtOffered(lstUWDealInfo, objBorrowerInfoModel.Id.ToString());
                objBorrowerInfoModel.Status = SetStatus(lstPropertyInfo, objBorrowerInfoModel.Id.ToString());

            }

            return lstBorrowerInfoModel;
        }


        public List<BorrowerInfoAndBrokerEmail> getBorrowerInfoAndBrokerEmailByUserId(int UserId)
        {
            var lstBorrowerInfoAndBrokerEmail = new List<BorrowerInfoAndBrokerEmail>();
            using (var objContext = new DataContext())
            {
                lstBorrowerInfoAndBrokerEmail = objContext.BorrowerInfoAndBrokerEmails.Where(x=>x.IsBlockChainSaved==true).ToList();
            }
            var lstUWDealInfo = getUWDealInfo().Where(x => x.CreatedBy == UserId).ToList();
            var lstPropertyInfo = getPropertyInfo().Where(x => x.CreatedBy == UserId).ToList();
            foreach (var objBorrowerInfoModel in lstBorrowerInfoAndBrokerEmail)
            {
                objBorrowerInfoModel.LoanAmountOffered = LoanAmtOffered(lstUWDealInfo, objBorrowerInfoModel.Id.ToString());
                objBorrowerInfoModel.Status = SetStatus(lstPropertyInfo, objBorrowerInfoModel.Id.ToString());
            }
            return lstBorrowerInfoAndBrokerEmail;
        }

        private string SetStatus(List<PropertyInformation> lstPropertyInfo, string LoanNo)
        {
            var res = lstPropertyInfo.Where(x => x.FileNo == LoanNo).Select(x => x.Status).FirstOrDefault();
            if (res == null)
                return "Not Initiated";
            return res;
        }

        public List<PropertyInformation> getPropertyInfo()
        {
            var lstPropertyInfo = new List<PropertyInformation>();
            using (var objContext = new DataContext())
            {
                lstPropertyInfo = objContext.PropertyInformations.ToList();
            }
            return lstPropertyInfo;
        }
        public void DeleteBorrowerInfoModelById(BorrowerInfoModel objBorrowerInfoModel)
        {
            using (DataContext dbContext = new DataContext())
            {
                var borrowerInfo = dbContext.BorrowerInfos.Where(x => x.Id == objBorrowerInfoModel.Id).FirstOrDefault();
                if (borrowerInfo != null)
                {
                    dbContext.BorrowerInfos.Attach(borrowerInfo);
                    dbContext.BorrowerInfos.Remove(borrowerInfo);
                    dbContext.SaveChanges();
                }
            }
        }

        public void UpdateProperty(string LoanNo)
        {
            using (DataContext dbContext = new DataContext())
            {
                var propertyInfo = dbContext.PropertyInformations.Where(x => x.FileNo == LoanNo).FirstOrDefault();

                if (propertyInfo != null)
                {
                    if (propertyInfo.Status != null)
                        propertyInfo.Status = "Rejected";
                    dbContext.Entry(propertyInfo).State = System.Data.Entity.EntityState.Modified;
                    dbContext.SaveChanges();
                }
            }
        }

        public List<BorrowerInfoModel> GetBorrowerInfoById(int Id)
        {
            var lstBorrowerInfo = new List<BorrowerInfo>(); 
            using (var objContext = new DataContext())
            {
                lstBorrowerInfo = objContext.BorrowerInfos.Where(x=>x.Id == Id).ToList();
            }
            var lstBorrowerInfoModel = CreateBorrowerInfoModel(lstBorrowerInfo);
            var lstUWDealInfo = getUWDealInfo();
            foreach (var objBorrowerInfoModel in lstBorrowerInfoModel)
            {
                objBorrowerInfoModel.LoanAmountOffered = LoanAmtOffered(lstUWDealInfo, objBorrowerInfoModel.Id.ToString());
            }
            return lstBorrowerInfoModel;
        }

        private decimal?  LoanAmtOffered(List<UWDealDetail> lstUWDealInfo, string LoanNo)
        {
            var res = lstUWDealInfo.Where(x => x.FileNo  == LoanNo).Select(x => x.FinalLoanAmount).FirstOrDefault();
            if (res == null)
                return null;
            return res;
        }
        private List<UWDealDetail> getUWDealInfo()
        {
            var lstUWDealDetail = new List<UWDealDetail>();
            using (var objContext = new DataContext())
            {
                lstUWDealDetail = objContext.UWDealDetails.ToList();
            }
            return lstUWDealDetail;
        }

        private List<UWDealDetail> updateProperty()
        {
            var lstUWDealDetail = new List<UWDealDetail>();
            using (var objContext = new DataContext())
            {
                lstUWDealDetail = objContext.UWDealDetails.ToList();
            }
            return lstUWDealDetail;
        }

        private List<BorrowerInfoModel> CreateBorrowerInfoModel(List<BorrowerInfo> lstBorrowerInfo)
        {
            var lstBorrowerInfoModel = new List<BorrowerInfoModel>();
            foreach(var objBorrowerInfo in lstBorrowerInfo)
            {
                var objManageLoanModel = new BorrowerInfoModel();
                objManageLoanModel.Id = objBorrowerInfo.Id;
                objManageLoanModel.IsBlockChainSaved = objBorrowerInfo.IsBlockChainSaved;
                objManageLoanModel.BlockId = objBorrowerInfo.BlockId;
                objManageLoanModel.BlockHash = objBorrowerInfo.BlockHash;
                objManageLoanModel.TransactionHash = objBorrowerInfo.TransactionHash;
                objManageLoanModel.BorrowerName= objBorrowerInfo.BorrowerName;
                objManageLoanModel.TinSecurityNo = objBorrowerInfo.TinSecurityNo;
                objManageLoanModel.BorrowerType= objBorrowerInfo.BorrowerType;
                objManageLoanModel.BorrowersAddress= objBorrowerInfo.BorrowersAddress;
                objManageLoanModel.LoanAmountRequested= objBorrowerInfo.LoanAmountRequested;
                objManageLoanModel.PropertyName= objBorrowerInfo.PropertyName;
                objManageLoanModel.PropertyType= objBorrowerInfo.PropertyType;
                objManageLoanModel.StreetAddress = objBorrowerInfo.StreetAddress;
                objManageLoanModel.City= objBorrowerInfo.City;
                objManageLoanModel.State = objBorrowerInfo.State;
                objManageLoanModel.ZipCode = objBorrowerInfo.ZipCode;
                objManageLoanModel.YearBuilt = objBorrowerInfo.YearBuilt;
                objManageLoanModel.LandArea= objBorrowerInfo.LandArea;
                objManageLoanModel.CreatedAt = objBorrowerInfo.CreatedAt;
                objManageLoanModel.CreatedBy = objBorrowerInfo.CreatedBy;
                objManageLoanModel.UpdatedAt = objBorrowerInfo.UpdatedAt;
                objManageLoanModel.UpdatedBy = objBorrowerInfo.UpdatedBy;
                objManageLoanModel.FileNo= objBorrowerInfo.FileNo;
                objManageLoanModel.FilePath= objBorrowerInfo.FilePath;
                objManageLoanModel.Status = objBorrowerInfo.Status;
                objManageLoanModel.BorrowerEmail = objBorrowerInfo.BorrowerEmail;
                lstBorrowerInfoModel.Add(objManageLoanModel);
            }
            return lstBorrowerInfoModel;
        }
    }
}
