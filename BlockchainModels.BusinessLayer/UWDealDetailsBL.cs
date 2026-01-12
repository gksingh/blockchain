using BlockchainModels.Models;
using System.Data;
using BlockchainModels.Repository;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using BlockchainModels.Common;

namespace BlockchainModels.BusinessLayer
{
   public class UWDealDetailsBL
    {
        PropertyInformationRepository propertyInformationRepository = new PropertyInformationRepository();
        UWInformationRepository uWInformationRepository = new UWInformationRepository();
        public List<Option> GetPrepaymentPenaltyTypeList()
        {
            var lstPPTypeList = propertyInformationRepository.getOption().Where(p => p.TableType == "PrepaymentPenaltyType").ToList();
            return lstPPTypeList;
        }
        public List<Option> GetPurposeList()
        {
            var lstPurpose = propertyInformationRepository.getOption().Where(p => p.TableType == "Purpose").ToList();
            return lstPurpose;
        }
        public List<Option> GetRecourseList()
        {
            var lstRecourse = propertyInformationRepository.getOption().Where(p => p.TableType == "RecourseType").ToList();
            return lstRecourse;
        }
        public List<Option> GetLockBoxRequirementList()
        {
            var lstLockBoxRequirement = propertyInformationRepository.getOption().Where(p => p.TableType == "StatusType").ToList();
            return lstLockBoxRequirement;
        }
        public List<Option> GetSplitLoanList()
        {
            var lstSplitLoan = propertyInformationRepository.getOption().Where(p => p.TableType == "StatusType").ToList();
            return lstSplitLoan;
        }
        public List<Option> GetLoanTypeList()
        {
            var lstLoanType = propertyInformationRepository.getOption().Where(p => p.TableType == "LoanType").ToList();
            return lstLoanType;
        }
        public List<Option> GetIndexTypeList()
        {
            var lstIndexType = propertyInformationRepository.getOption().Where(p => p.TableType == "IndexType").ToList();
            return lstIndexType;
        }
        public List<Option> GetDebtYeildList()
        {
            var lstDebtYeild = propertyInformationRepository.getOption().Where(p => p.TableType == "DebtYieldType").ToList();
            return lstDebtYeild;
        }
        public List<Option> GetPropertyTypeList()
        {
            var lstPropertyType = propertyInformationRepository.getOption().Where(p => p.TableType == "PropertyType").ToList();
            return lstPropertyType;
        }
        public List<Option> GetTenancyTypeList()
        {
            var lstTenancyType = propertyInformationRepository.getOption().Where(p => p.TableType == "TenancyType").ToList();
            return lstTenancyType;
        }
        public List<Option> GetLoanPurposeList()
        {
            var lstLoanPurpose = propertyInformationRepository.getOption().Where(p => p.TableType == "Purpose").ToList();
            return lstLoanPurpose;
        }
        public List<State> GetStateList()
        {
            var lstState = propertyInformationRepository.getState().ToList();
            return lstState;
        }
        public List<City> GetCityList(int? StateId)
        {
            var lstCity = propertyInformationRepository.getCity().AsQueryable();
            if (StateId != null)
            {
                lstCity = lstCity.Where(s => s.StateId == StateId);
            }
            return lstCity.ToList();
        }
        public int SaveUWDealDeatials(UWDealDetail model,int userId)
        {
            uWInformationRepository.SaveUWDealDeatials(model,userId);
            return model.Id;
        }
        public int SaveUnderwritings(UWUnderwriting model, int userId)
        {
            uWInformationRepository.SaveUnderwritings(model, userId);
            return model.Id;
        }
    }
}
