
using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Repository
{
    public class BorrowerInformationRepository
    {
        public BorrowerInfo GetBorrowerInfoById(int id)
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.BorrowerInfos.Where(x => x.Id==id).FirstOrDefault();
            }
        }

        public List<BorrowerInfo> GetBorrowerInfoByFileNo(string fileNo)
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.BorrowerInfos.Where(x => x.FileNo == fileNo).ToList();
            }
        }

        //public void SaveBondData(DataSet ds, UWDealDetail model)
        //{
        // UWDealDetail objuwDealDetail = SaveUWDealDeatials(model);
        //var dbContext = new DataContext();
        //List<UWDealDetail> lstDealdetails = dbContext.UWDealDetails.Where(d => d.Id == model.Id).ToList();
        // UWDealDetail dealdetails = new UWDealDetail();
        //    foreach (DataTable tables in ds.Tables)
        //    {
        //        if (!tables.TableName.Contains("Table"))
        //        {
        //                foreach (DataRow dr in tables.Rows)
        //                {
        //                     if (dr[0] != null && dr[0].ToString() != "")
        //                      {
        //                       dealdetails.Id = model.Id;
        //                       if (dr["Loan Request"].ToString() != "")
        //                        {
        //                        dealdetails.LoanRequest = Convert.ToDecimal(dr["Loan Request"]);
        //                        }

        //                    dealdetails.CreatedAt = DateTime.Now;
        //                    dealdetails.CreatedBy = 1;
        //                    dealdetails.UpdatedAt = DateTime.Now;
        //                    dealdetails.UpdatedBy = 1;
        //                    dbContext.UWDealDetails.Add(dealdetails);
        //                    dbContext.SaveChanges();
        //                }
        //            }
        //        }
        //    }
        //}

        


        public UWDealDetail SaveUWDealDeatials(UWDealDetail model)

        {
            var dbContext = new DataContext();
            UWDealDetail objuwDealDetail = dbContext.UWDealDetails.Where(a => a.Id == model.Id).FirstOrDefault();
            try
            {
                if (objuwDealDetail != null)
                {
                    objuwDealDetail.Id = objuwDealDetail.Id;
                    objuwDealDetail.IsBlockChainSaved = model.IsBlockChainSaved;
                    objuwDealDetail.FileNo = model.FileNo;
                    objuwDealDetail.BlockId = model.BlockId;
                    objuwDealDetail.BlockHash = model.BlockHash;
                    objuwDealDetail.TransactionHash = model.TransactionHash;
                    objuwDealDetail.LoanRequest = model.LoanRequest;
                    objuwDealDetail.LoanRequestSf = model.LoanRequestSf;
                    objuwDealDetail.PurposeId =0; //model.PurposeID;
                    objuwDealDetail.PurchasePrice = model.PurchasePrice;
                    objuwDealDetail.ExistingDebt = model.ExistingDebt;
                    objuwDealDetail.LoanTypeId =0 ;// model.LoanType;
                    objuwDealDetail.IndexTypeId = 0;// model.IndexType;
                    objuwDealDetail.Term = model.Term;
                    objuwDealDetail.Amortization = model.Amortization;
                    objuwDealDetail.IndexDate = model.IndexDate;
                    objuwDealDetail.BaseRate = model.BaseRate;
                    objuwDealDetail.QuotedSpread = model.QuotedSpread;
                    objuwDealDetail.TotalInterestRate = model.TotalInterestRate;
                    objuwDealDetail.DateReqToFund = model.DateReqToFund;
                    objuwDealDetail.PrepaymentPenaltyTypeId = 0;// model.PrepaymentPenaltyType;
                    objuwDealDetail.RecourseId = 0;// model.Recourse;
                    objuwDealDetail.LockBoxRequirementId = 0;// model.LockBoxRequirement;
                    objuwDealDetail.SplitLoanId = 0;// model.SplitLoan;
                    objuwDealDetail.LienPosition = model.LienPosition;
                    objuwDealDetail.NoOfPropertiesSecuringLoan = model.NoOfPropertiesSecuringLoan;
                    objuwDealDetail.DebtYeildId = 0;// model.DebtYeild;
                    objuwDealDetail.CrossColateralised = model.CrossColateralised;
                    objuwDealDetail.MaximumLTV = model.MaximumLTV;
                    objuwDealDetail.MinDSCRWithActualLoanConstant = model.MinDSCRWithActualLoanConstant;
                    objuwDealDetail.MinDSCRWithStressedConstant = model.MinDSCRWithStressedConstant;
                    objuwDealDetail.MaximumStressedLTV = model.MaximumStressedLTV;
                    objuwDealDetail.Originator = model.Originator;
                    objuwDealDetail.OriginatorOffice = model.OriginatorOffice;
                    objuwDealDetail.Broker = model.Broker;
                    objuwDealDetail.BrokerageCompany = model.BrokerageCompany;
                    objuwDealDetail.CityId = 0;// model.City;
                    objuwDealDetail.StateId = 0;// model.State;
                    objuwDealDetail.PhoneNumber = model.PhoneNumber;
                    objuwDealDetail.FaxNumber = model.FaxNumber;
                    objuwDealDetail.DealName = model.DealName;
                    objuwDealDetail.LeadUnderwriter = model.LeadUnderwriter;
                    objuwDealDetail.TrusteeLoanNumber = model.TrusteeLoanNumber;
                    objuwDealDetail.ProspectusLoanId = model.ProspectusLoanId;
                    objuwDealDetail.LoanMinDSCR = model.LoanMinDSCR;
                    objuwDealDetail.LoanStressedDSCR = model.LoanStressedDSCR;
                    objuwDealDetail.LoanMaxLTV = model.LoanMaxLTV;
                    objuwDealDetail.LoanStressedLTV = model.LoanStressedLTV;
                    objuwDealDetail.StressedConstant = model.StressedConstant;
                    objuwDealDetail.StressedLTV = model.StressedLTV;
                    objuwDealDetail.DebtServiceAtStressedConstant = model.DebtServiceAtStressedConstant;
                    objuwDealDetail.FinalLoanAmount = model.FinalLoanAmount;
                    objuwDealDetail.ActualLoanConstant = model.ActualLoanConstant;
                    objuwDealDetail.AnnualDebtService = model.AnnualDebtService;
                    objuwDealDetail.TransactionSummary = model.TransactionSummary;
                    objuwDealDetail.StrenghtAndWeakness = model.StrenghtAndWeakness;
                    objuwDealDetail.NCFAppraisal = model.NCFAppraisal;
                    objuwDealDetail.NCFUnderwritten = model.NCFUnderwritten;
                    objuwDealDetail.NCFRatingAgency = model.NCFRatingAgency;
                    objuwDealDetail.NOIAppraisal = model.NOIAppraisal;
                    objuwDealDetail.NOIUnderwritten = model.NOIUnderwritten;
                    objuwDealDetail.NOIratingAgency = model.NOIratingAgency;
                    objuwDealDetail.CapRateAppraisal = model.CapRateAppraisal;
                    objuwDealDetail.CapRateUnderwritten = model.CapRateUnderwritten;
                    objuwDealDetail.CapRateRatingAgency = model.CapRateRatingAgency;
                    objuwDealDetail.ValueAppraisal = model.ValueAppraisal;
                    objuwDealDetail.ValueUnderwritten = model.ValueUnderwritten;
                    objuwDealDetail.ValueRatingAgency = model.ValueRatingAgency;
                    objuwDealDetail.ValpsfAppraisal = model.ValpsfAppraisal;
                    objuwDealDetail.Valpsfunderwritten = model.Valpsfunderwritten;
                    objuwDealDetail.ValpsfRatingAgency = model.ValpsfRatingAgency;
                    objuwDealDetail.FinalConcludedValue = model.FinalConcludedValue;
                    objuwDealDetail.LTV = model.LTV;
                    objuwDealDetail.DSCRAtActualConstant = model.DSCRAtActualConstant;
                    objuwDealDetail.DSCRAtStressedConstant = model.DSCRAtStressedConstant;
                    objuwDealDetail.CreatedAt = DateTime.Now;
                    objuwDealDetail.CreatedBy = 1;
                    objuwDealDetail.UpdatedAt = DateTime.Now;
                    objuwDealDetail.UpdatedBy = 1;
                    dbContext.Entry(objuwDealDetail).State = System.Data.Entity.EntityState.Modified;
                    dbContext.SaveChanges();
                }
                else
                {
                    objuwDealDetail = new UWDealDetail();
                    objuwDealDetail.IsBlockChainSaved = model.IsBlockChainSaved;
                    objuwDealDetail.FileNo = model.FileNo;
                    objuwDealDetail.BlockId = model.BlockId;
                    objuwDealDetail.BlockHash = model.BlockHash;
                    objuwDealDetail.TransactionHash = model.TransactionHash;
                    objuwDealDetail.LoanRequest = model.LoanRequest;
                    objuwDealDetail.LoanRequestSf = model.LoanRequestSf;
                    objuwDealDetail.PurposeId = 0;// model.Purpose;
                    objuwDealDetail.PurchasePrice = model.PurchasePrice;
                    objuwDealDetail.ExistingDebt = model.ExistingDebt;
                    objuwDealDetail.LoanTypeId = 0;//model.LoanType;
                    objuwDealDetail.IndexTypeId = 0;// model.IndexType;
                    objuwDealDetail.Term = model.Term;
                    objuwDealDetail.Amortization = model.Amortization;
                    objuwDealDetail.IndexDate = model.IndexDate;
                    objuwDealDetail.BaseRate = model.BaseRate;
                    objuwDealDetail.QuotedSpread = model.QuotedSpread;
                    objuwDealDetail.TotalInterestRate = model.TotalInterestRate;
                    objuwDealDetail.DateReqToFund = model.DateReqToFund;
                    objuwDealDetail.PrepaymentPenaltyTypeId = 0;//model.PrepaymentPenaltyType;
                    objuwDealDetail.RecourseId = 0;// model.Recourse;
                    objuwDealDetail.LockBoxRequirementId = 0;// model.LockBoxRequirement;
                    objuwDealDetail.SplitLoanId = 0;//model.SplitLoan;
                    objuwDealDetail.LienPosition = model.LienPosition;
                    objuwDealDetail.NoOfPropertiesSecuringLoan = model.NoOfPropertiesSecuringLoan;
                    objuwDealDetail.DebtYeildId = 0;//model.DebtYeild;
                    objuwDealDetail.CrossColateralised = model.CrossColateralised;
                    objuwDealDetail.MaximumLTV = model.MaximumLTV;
                    objuwDealDetail.MinDSCRWithActualLoanConstant = model.MinDSCRWithActualLoanConstant;
                    objuwDealDetail.MinDSCRWithStressedConstant = model.MinDSCRWithStressedConstant;
                    objuwDealDetail.MaximumStressedLTV = model.MaximumStressedLTV;
                    objuwDealDetail.Originator = model.Originator;
                    objuwDealDetail.OriginatorOffice = model.OriginatorOffice;
                    objuwDealDetail.Broker = model.Broker;
                    objuwDealDetail.BrokerageCompany = model.BrokerageCompany;
                    objuwDealDetail.CityId = 0;//model.City;
                    objuwDealDetail.StateId = 0;//model.State;
                    objuwDealDetail.PhoneNumber = model.PhoneNumber;
                    objuwDealDetail.FaxNumber = model.FaxNumber;
                    objuwDealDetail.DealName = model.DealName;
                    objuwDealDetail.LeadUnderwriter = model.LeadUnderwriter;
                    objuwDealDetail.TrusteeLoanNumber = model.TrusteeLoanNumber;
                    objuwDealDetail.ProspectusLoanId = model.ProspectusLoanId;
                    objuwDealDetail.LoanMinDSCR = model.LoanMinDSCR;
                    objuwDealDetail.LoanStressedDSCR = model.LoanStressedDSCR;
                    objuwDealDetail.LoanMaxLTV = model.LoanMaxLTV;
                    objuwDealDetail.LoanStressedLTV = model.LoanStressedLTV;
                    objuwDealDetail.StressedConstant = model.StressedConstant;
                    objuwDealDetail.StressedLTV = model.StressedLTV;
                    objuwDealDetail.DebtServiceAtStressedConstant = model.DebtServiceAtStressedConstant;
                    objuwDealDetail.FinalLoanAmount = model.FinalLoanAmount;
                    objuwDealDetail.ActualLoanConstant = model.ActualLoanConstant;
                    objuwDealDetail.AnnualDebtService = model.AnnualDebtService;
                    objuwDealDetail.TransactionSummary = model.TransactionSummary;
                    objuwDealDetail.StrenghtAndWeakness = model.StrenghtAndWeakness;
                    objuwDealDetail.NCFAppraisal = model.NCFAppraisal;
                    objuwDealDetail.NCFUnderwritten = model.NCFUnderwritten;
                    objuwDealDetail.NCFRatingAgency = model.NCFRatingAgency;
                    objuwDealDetail.NOIAppraisal = model.NOIAppraisal;
                    objuwDealDetail.NOIUnderwritten = model.NOIUnderwritten;
                    objuwDealDetail.NOIratingAgency = model.NOIratingAgency;
                    objuwDealDetail.CapRateAppraisal = model.CapRateAppraisal;
                    objuwDealDetail.CapRateUnderwritten = model.CapRateUnderwritten;
                    objuwDealDetail.CapRateRatingAgency = model.CapRateRatingAgency;
                    objuwDealDetail.ValueAppraisal = model.ValueAppraisal;
                    objuwDealDetail.ValueUnderwritten = model.ValueUnderwritten;
                    objuwDealDetail.ValueRatingAgency = model.ValueRatingAgency;
                    objuwDealDetail.ValpsfAppraisal = model.ValpsfAppraisal;
                    objuwDealDetail.Valpsfunderwritten = model.Valpsfunderwritten;
                    objuwDealDetail.ValpsfRatingAgency = model.ValpsfRatingAgency;
                    objuwDealDetail.FinalConcludedValue = model.FinalConcludedValue;
                    objuwDealDetail.LTV = model.LTV;
                    objuwDealDetail.DSCRAtActualConstant = model.DSCRAtActualConstant;
                    objuwDealDetail.DSCRAtStressedConstant = model.DSCRAtStressedConstant;
                    objuwDealDetail.CreatedAt = DateTime.Now;
                    objuwDealDetail.CreatedBy = 1;
                    objuwDealDetail.UpdatedAt = DateTime.Now;
                    objuwDealDetail.UpdatedBy = 1;
                    dbContext.UWDealDetails.Add(objuwDealDetail);
                    dbContext.SaveChanges();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return objuwDealDetail;
        }


    }
}
