using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Repository
{
    public class BrokerRepository
    {

        public BorrowerInfo GetBorrowerInfoById(int id)
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.BorrowerInfos.Where(x => x.Id == id).FirstOrDefault();
            }
        }
        public int SaveBrokerInfo(ManageLoanModel model, int userId)
        {
            int brokerId = 0;

            model.borrowerInfo.CreatedAt = DateTime.Now;
            model.borrowerInfo.UpdatedAt = DateTime.Now;

            model.borrowerInfo.CreatedBy = userId;
            model.borrowerInfo.UpdatedBy = userId;

            using (var dbContext = new DataContext())
            {
                if (model.borrowerInfo.Id != 0)
                {
                    if (model.borrowerInfo.BorrowerName != null && model.borrowerInfo.BorrowerName.Trim() != "" && model.borrowerInfo.TinSecurityNo!= null && model.borrowerInfo.TinSecurityNo.Trim() != "")
                    {
                        dbContext.Entry(model.borrowerInfo).State = System.Data.Entity.EntityState.Modified;
                        dbContext.SaveChanges();
                    }
                    brokerId = model.borrowerInfo.Id;
                }
                else
                {
                    dbContext.BorrowerInfos.Add(model.borrowerInfo);
                    dbContext.SaveChanges();
                    brokerId = model.borrowerInfo.Id;
                }
            }

            return brokerId;

        }

        public List<EntityLoanApplicationsOffers> GetLoanApplicationsOffers()
        {
            using (var dbContext = new DataContext())
            {                
                return  dbContext.Database.SqlQuery<EntityLoanApplicationsOffers>("usp_GetLoanApplicationsOffers").ToList();
            }

            
        }
        public List<DetailedOfferModel> GetDetailedOffer(string loanId, int bankId)
        {
            using (var dbContext = new DataContext())
            {

                return dbContext.Database.SqlQuery<DetailedOfferModel>("usp_GetDetailedOffer @param1, @param2",
                    new SqlParameter("param1", bankId),
                    new SqlParameter("param2", loanId)).ToList();
            }
        }

        public List<BorrowerStatus> GetLoanBorrowerStatus()
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.BorrowerStatus.ToList();
            }
        } 
        public List<SupportedDocument> getSupportedDocumentByLoanNo(string LoanNo)
        {
            var lstSuppotedDoc = new List<SupportedDocument>();
            using (var objContext = new DataContext())
            {
                lstSuppotedDoc = objContext.SupportedDocuments.Where(x => x.FileNo == LoanNo).ToList();
            }
            return lstSuppotedDoc;
        }

    }
}
